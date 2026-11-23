// T14.2 — Salas em memória: criar, entrar pelo código, parear, repassar entradas, conferir hashes, encerrar.
// Nada é gravado em disco; o servidor só vê códigos, botões, hashes de 32 bits e a identidade da versão.
using System.Collections.Concurrent;
using System.Net.WebSockets;
using FF1.Rede;

namespace FF1.Servidor;

/// <summary>Um jogador conectado (WebSocket). Envia com trava: mensagens de duas origens não se misturam.</summary>
public sealed class Conexao(WebSocket socket, string ip)
{
    private readonly SemaphoreSlim _envio = new(1, 1);
    public WebSocket Socket { get; } = socket;
    public string Ip { get; } = ip;
    public Sala? Sala { get; set; }
    public int Jogador { get; set; }

    public async Task Enviar(Mensagem mensagem, CancellationToken ct = default)
    {
        byte[] dados = CodecMensagens.Codificar(mensagem);
        await _envio.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            if (Socket.State == WebSocketState.Open)
                await Socket.SendAsync(dados, WebSocketMessageType.Text, true, ct).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is WebSocketException or OperationCanceledException or ObjectDisposedException) { }
        finally { _envio.Release(); }
    }

    public async Task Fechar(string motivo)
    {
        try
        {
            if (Socket.State is WebSocketState.Open or WebSocketState.CloseReceived)
                await Socket.CloseAsync(WebSocketCloseStatus.NormalClosure, motivo, CancellationToken.None).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is WebSocketException or ObjectDisposedException or OperationCanceledException) { }
    }
}

public sealed class Sala(string codigo, ModoSala modo, Identidade identidade, Conexao criador)
{
    public string Codigo { get; } = codigo;
    public ModoSala Modo { get; } = modo;
    public Identidade Identidade { get; } = identidade;
    public Conexao Jogador1 { get; } = criador;
    public Conexao? Jogador2 { get; set; }
    public DateTime CriadaEm { get; } = DateTime.UtcNow;
    public ConferenciaHash Hashes { get; } = new();
    public bool Encerrada { get; set; }
    public Conexao? Outro(Conexao c) => ReferenceEquals(c, Jogador1) ? Jogador2 : Jogador1;
}

public sealed class GerenciadorSalas(ConfiguracaoServidor configuracao, ILogger<GerenciadorSalas> log)
{
    private readonly ConcurrentDictionary<string, Sala> _salas = new();
    private readonly object _trava = new();

    public int Salas => _salas.Count;
    public int SalasEmJogo => _salas.Values.Count(s => s.Jogador2 != null);

    /// <summary>Cria a sala; devolve a mensagem de resposta (SalaCriada ou Erro).</summary>
    public Mensagem Criar(Conexao conexao, CriarSala pedido)
    {
        if (pedido.Identidade.Protocolo != Protocolo.Versao)
            return new Erro(CodigoErro.Incompativel, $"Versão de protocolo {pedido.Identidade.Protocolo}; o servidor usa {Protocolo.Versao}. Atualize o programa.");
        lock (_trava)
        {
            if (_salas.Count >= configuracao.MaxSalas)
                return new Erro(CodigoErro.ServidorCheio, "O servidor está cheio agora. Tente de novo em alguns minutos.");
            if (_salas.Values.Count(s => s.Jogador1.Ip == conexao.Ip || s.Jogador2?.Ip == conexao.Ip) >= configuracao.MaxSalasPorIp)
                return new Erro(CodigoErro.Limite, "Muitas salas abertas a partir desta conexão.");
            string codigo;
            do codigo = CodigoSala.Gerar(); while (_salas.ContainsKey(codigo));
            var sala = new Sala(codigo, pedido.Modo, pedido.Identidade, conexao);
            _salas[codigo] = sala;
            conexao.Sala = sala;
            conexao.Jogador = 1;
            log.LogInformation("Sala {Codigo} criada ({Modo}) por {Ip}", codigo, pedido.Modo, conexao.Ip);
            return new SalaCriada(codigo, pedido.Modo, (int)configuracao.ExpiracaoSalaSemPar.TotalSeconds);
        }
    }

    /// <summary>Entra na sala; se der certo, manda Pareado aos dois e devolve null; senão devolve o Erro.</summary>
    public async Task<Mensagem?> Entrar(Conexao conexao, EntrarSala pedido)
    {
        string codigo = CodigoSala.Normalizar(pedido.Codigo);
        Sala? sala;
        lock (_trava)
        {
            if (!_salas.TryGetValue(codigo, out sala) || sala.Encerrada)
                return new Erro(CodigoErro.SalaNaoExiste, $"A sala {codigo} não existe (confira o código ou peça um novo).");
            if (sala.Jogador2 != null)
                return new Erro(CodigoErro.SalaCheia, $"A sala {codigo} já tem dois jogadores.");
            string? diferenca = sala.Identidade.Incompatibilidade(pedido.Identidade);
            if (diferenca != null)
                return new Erro(CodigoErro.Incompativel, diferenca);
            sala.Jogador2 = conexao;
            conexao.Sala = sala;
            conexao.Jogador = 2;
        }
        log.LogInformation("Sala {Codigo} pareada ({Ip1} e {Ip2})", codigo, sala.Jogador1.Ip, conexao.Ip);
        int atraso = configuracao.AtrasoEntrada;
        await sala.Jogador1.Enviar(new Pareado(1, atraso, sala.Modo)).ConfigureAwait(false);
        await conexao.Enviar(new Pareado(2, atraso, sala.Modo)).ConfigureAwait(false);
        return null;
    }

    /// <summary>Repasse e conferência durante o jogo.</summary>
    public async Task Repassar(Conexao conexao, Mensagem mensagem)
    {
        Sala? sala = conexao.Sala;
        Conexao? outro = sala?.Outro(conexao);
        if (sala is null || outro is null || sala.Encerrada) return;
        switch (mensagem)
        {
            case Entradas:
                await outro.Enviar(mensagem).ConfigureAwait(false);
                break;
            case HashQuadro h:
                long? divergencia;
                lock (sala.Hashes) divergencia = sala.Hashes.Receber(conexao.Jogador, h.Quadro, h.Valor);
                if (divergencia is long quadro)
                {
                    log.LogWarning("Sala {Codigo}: dessincronia no quadro {Quadro}", sala.Codigo, quadro);
                    await Encerrar(sala, new Erro(CodigoErro.Dessincronia,
                        $"Os dois jogos se desencontraram no quadro {quadro}. A partida foi encerrada.")).ConfigureAwait(false);
                }
                break;
        }
    }

    /// <summary>Encerra a sala avisando quem ficou (mensagem para os dois, ou só para o outro quando alguém sai).</summary>
    public async Task Sair(Conexao conexao, string motivo)
    {
        Sala? sala = conexao.Sala;
        if (sala is null || sala.Encerrada) return;
        Conexao? outro = sala.Outro(conexao);
        Remover(sala, motivo);
        if (outro != null)
            await outro.Enviar(new Erro(CodigoErro.OutroSaiu, "O outro jogador saiu da partida.")).ConfigureAwait(false);
    }

    public async Task Encerrar(Sala sala, Erro erro)
    {
        if (sala.Encerrada) return;
        Remover(sala, erro.Codigo.ToString());
        await sala.Jogador1.Enviar(erro).ConfigureAwait(false);
        if (sala.Jogador2 != null) await sala.Jogador2.Enviar(erro).ConfigureAwait(false);
    }

    /// <summary>Fecha salas sem o segundo jogador há mais tempo que o limite.</summary>
    public async Task ExpirarSalasSemPar()
    {
        DateTime limite = DateTime.UtcNow - configuracao.ExpiracaoSalaSemPar;
        foreach (Sala sala in _salas.Values.Where(s => s.Jogador2 == null && s.CriadaEm < limite).ToList())
        {
            await Encerrar(sala, new Erro(CodigoErro.Expirada, $"A sala {sala.Codigo} expirou sem o segundo jogador.")).ConfigureAwait(false);
            await sala.Jogador1.Fechar("sala expirada").ConfigureAwait(false);
        }
    }

    private void Remover(Sala sala, string motivo)
    {
        lock (_trava)
        {
            if (sala.Encerrada) return;
            sala.Encerrada = true;
            _salas.TryRemove(sala.Codigo, out _);
        }
        log.LogInformation("Sala {Codigo} encerrada: {Motivo}", sala.Codigo, motivo);
    }
}
