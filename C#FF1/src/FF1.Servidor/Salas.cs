// T14.2 — Salas em memória: criar, entrar pelo código, parear, repassar entradas, conferir hashes, encerrar.
// Fase 18 — cada sala pertence a uma campanha (o código da sala é o da campanha). A sala começa com o save escolhido
// por quem a abriu, que vai para os dois no Pareado; o save que o jogo grava na partida volta para a campanha quando
// os dois jogadores mandam o mesmo hash. As salas continuam em memória; as campanhas, em ArmazemCampanhas.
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
    /// <summary>Fase 18: campanha aberta nesta conexão (AbrirCampanha), antes de criar a sala.</summary>
    public string? Campanha { get; set; }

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

public sealed class Sala(string codigo, ModoSala modo, Identidade identidade, Conexao criador, byte[]? cartao, InfoSave? saveInicial = null)
{
    /// <summary>T18.8 (painel): identidade de quem entrou, hora do pareamento, último quadro conferido e saves gravados.</summary>
    public Identidade? Identidade2 { get; set; }
    public DateTime? PareadaEm { get; set; }
    public long UltimoQuadro { get; set; }
    public int SavesGravados { get; set; }
    public InfoSave? SaveInicial { get; } = saveInicial;
    public string Codigo { get; } = codigo;
    public ModoSala Modo { get; } = modo;
    public Identidade Identidade { get; } = identidade;
    public Conexao Jogador1 { get; } = criador;
    public Conexao? Jogador2 { get; set; }
    /// <summary>O save com que a partida começa (null: cartão vazio).</summary>
    public byte[]? Cartao { get; } = cartao;
    public DateTime CriadaEm { get; } = DateTime.UtcNow;
    public ConferenciaHash Hashes { get; } = new();
    public bool Encerrada { get; set; }
    /// <summary>O save que o jogo gravou, esperando o hash do outro jogador: [jogador - 1] = (hash, dados).</summary>
    public (string Hash, byte[]? Dados)?[] SavePendente { get; } = new (string, byte[]?)?[2];
    public Conexao? Outro(Conexao c) => ReferenceEquals(c, Jogador1) ? Jogador2 : Jogador1;
}

public sealed class GerenciadorSalas(ConfiguracaoServidor configuracao, ArmazemCampanhas campanhas, RegistroPartidas partidas, ILogger<GerenciadorSalas> log)
{
    /// <summary>T18.8: as salas de agora, para o painel.</summary>
    public IReadOnlyList<Sala> Abertas => _salas.Values.Where(s => !s.Encerrada).OrderBy(s => s.CriadaEm).ToList();

    private readonly ConcurrentDictionary<string, Sala> _salas = new();
    private readonly object _trava = new();
    private readonly LimitePorIp _codigosErrados = new(configuracao.TentativasErradasPorIp, configuracao.JanelaTentativas);
    private readonly LimitePorIp _campanhasNovas = new(configuracao.CampanhasNovasPorIpPorDia, TimeSpan.FromDays(1));

    /// <summary>Relógio (os testes avançam o tempo).</summary>
    public Func<DateTime> Agora { get; set; } = () => DateTime.UtcNow;

    public int Salas => _salas.Count;
    public int SalasEmJogo => _salas.Values.Count(s => s.Jogador2 != null);

    private static string? ProtocoloDiferente(Identidade identidade) => identidade.Protocolo == Protocolo.Versao ? null
        : $"Versão de protocolo {identidade.Protocolo}; o servidor usa {Protocolo.Versao}. Atualize o programa.";

    private Erro? CodigoInvalido(Conexao conexao, string codigo, DateTime agora)
    {
        if (CodigoSala.Valido(codigo) && campanhas.Existe(codigo)) return null;
        _codigosErrados.Registrar(conexao.Ip, agora);
        return new Erro(CodigoErro.SalaNaoExiste, $"A sala {CodigoSala.Formatar(codigo)} não existe (confira o código).");
    }

    private Erro? TentativasEsgotadas(Conexao conexao, DateTime agora) => _codigosErrados.Estourou(conexao.Ip, agora)
        ? new Erro(CodigoErro.Limite, "Muitos códigos errados a partir desta conexão. Espere alguns minutos e confira o código.")
        : null;

    /// <summary>Abre (ou cria, com Codigo null) a campanha; devolve Campanha ou Erro.</summary>
    public Mensagem AbrirCampanha(Conexao conexao, AbrirCampanha pedido)
    {
        if (ProtocoloDiferente(pedido.Identidade) is string diferente) return new Erro(CodigoErro.Incompativel, diferente);
        DateTime agora = Agora();
        RegistroCampanha r;
        bool nova = pedido.Codigo is null;
        if (nova)
        {
            if (_campanhasNovas.Estourou(conexao.Ip, agora))
                return new Erro(CodigoErro.Limite, "Muitas salas novas a partir desta conexão hoje. Use uma das que já criou.");
            _campanhasNovas.Registrar(conexao.Ip, agora);
            r = campanhas.Criar(agora);
            log.LogInformation("Campanha {Codigo} criada", r.Codigo);
        }
        else
        {
            if (TentativasEsgotadas(conexao, agora) is Erro limite) return limite;
            string codigo = CodigoSala.Normalizar(pedido.Codigo);
            if (CodigoInvalido(conexao, codigo, agora) is Erro erro) return erro;
            r = campanhas.Ler(codigo)!;
        }
        conexao.Campanha = r.Codigo;
        return Resposta(r, nova);
    }

    private Campanha Resposta(RegistroCampanha r, bool nova = false) =>
        new(r.Codigo, r.Saves.ToArray(), campanhas.ExpiraEm(r), nova,
            _salas.TryGetValue(r.Codigo, out Sala? s) && !s.Encerrada && s.Jogador2 == null, r.Expirou);

    /// <summary>Guarda na campanha aberta um save mandado do PC.</summary>
    public Mensagem EnviarSave(Conexao conexao, EnviarSave pedido)
    {
        byte[]? dados = ArquivoSave.DeBase64(pedido.Dados, out string? problema);
        if (dados == null) return new Erro(CodigoErro.SaveInvalido, problema!);
        campanhas.Guardar(conexao.Campanha!, dados, "enviado", Agora());
        log.LogInformation("Campanha {Codigo}: save enviado do PC", conexao.Campanha);
        return Resposta(campanhas.Ler(conexao.Campanha!)!);
    }

    public Mensagem BaixarSave(Conexao conexao, BaixarSave pedido)
    {
        RegistroCampanha r = campanhas.Ler(conexao.Campanha!)!;
        InfoSave? info = r.Saves.FirstOrDefault(s => s.Id == pedido.Save);
        byte[]? dados = info == null ? null : campanhas.LerSave(r.Codigo, info.Id);
        return dados == null || info == null
            ? new Erro(CodigoErro.SaveInvalido, "Esse save não existe mais na campanha.")
            : new SaveBaixado(info, Convert.ToBase64String(dados));
    }

    /// <summary>Abre a sala da campanha aberta nesta conexão; devolve a mensagem de resposta (SalaCriada ou Erro).</summary>
    public Mensagem Criar(Conexao conexao, CriarSala pedido)
    {
        if (ProtocoloDiferente(pedido.Identidade) is string diferente) return new Erro(CodigoErro.Incompativel, diferente);
        string codigo = CodigoSala.Normalizar(pedido.Codigo);
        if (conexao.Campanha is null || conexao.Campanha != codigo)
            return new Erro(CodigoErro.Protocolo, "Abra a campanha (código da sala) antes de criar a sala.");
        // Fase 18: só salas clássicas nesta versão; o campo continua no protocolo para o modo modificado voltar.
        if (pedido.Modo != ModoSala.Classico)
            return new Erro(CodigoErro.Incompativel, "A sala modificada está desligada nesta versão do servidor.");
        byte[]? cartao = null;
        if (pedido.Save != null && (cartao = campanhas.LerSave(codigo, pedido.Save)) == null)
            return new Erro(CodigoErro.SaveInvalido, "Esse save não existe mais na campanha.");
        InfoSave? saveInicial = pedido.Save == null ? null : campanhas.Ler(codigo)?.Saves.FirstOrDefault(s => s.Id == pedido.Save);
        lock (_trava)
        {
            if (_salas.TryGetValue(codigo, out Sala? aberta) && !aberta.Encerrada)
                return new Erro(CodigoErro.SalaOcupada, aberta.Jogador2 == null
                    ? $"A sala {CodigoSala.Formatar(codigo)} já está aberta esperando. Use CONECTAR para entrar nela."
                    : $"A sala {CodigoSala.Formatar(codigo)} já está em jogo.");
            if (_salas.Count >= configuracao.MaxSalas)
                return new Erro(CodigoErro.ServidorCheio, "O servidor está cheio agora. Tente de novo em alguns minutos.");
            if (_salas.Values.Count(s => s.Jogador1.Ip == conexao.Ip || s.Jogador2?.Ip == conexao.Ip) >= configuracao.MaxSalasPorIp)
                return new Erro(CodigoErro.Limite, "Muitas salas abertas a partir desta conexão.");
            var sala = new Sala(codigo, pedido.Modo, pedido.Identidade, conexao, cartao, saveInicial);
            _salas[codigo] = sala;
            conexao.Sala = sala;
            conexao.Jogador = 1;
            log.LogInformation("Sala {Codigo} aberta ({Modo}, {Inicio})", codigo, pedido.Modo, pedido.Save ?? "do início");
            return new SalaCriada(codigo, pedido.Modo, (int)configuracao.ExpiracaoSalaSemPar.TotalSeconds);
        }
    }

    /// <summary>Entra na sala; se der certo, manda Pareado aos dois e devolve null; senão devolve o Erro.</summary>
    public async Task<Mensagem?> Entrar(Conexao conexao, EntrarSala pedido)
    {
        DateTime agora = Agora();
        if (TentativasEsgotadas(conexao, agora) is Erro limite) return limite;
        string codigo = CodigoSala.Normalizar(pedido.Codigo);
        if (ProtocoloDiferente(pedido.Identidade) is string diferente) return new Erro(CodigoErro.Incompativel, diferente);
        Sala? sala;
        lock (_trava)
        {
            if (!_salas.TryGetValue(codigo, out sala) || sala.Encerrada)
                return CodigoInvalido(conexao, codigo, agora)
                    ?? new Erro(CodigoErro.SalaNaoExiste, $"A sala {CodigoSala.Formatar(codigo)} ainda não foi aberta. Peça ao outro jogador para abrir a sala e escolher o save.");
            if (sala.Jogador2 != null)
                return new Erro(CodigoErro.SalaCheia, $"A sala {CodigoSala.Formatar(codigo)} já tem dois jogadores.");
            string? diferenca = sala.Identidade.Incompatibilidade(pedido.Identidade);
            if (diferenca != null)
                return new Erro(CodigoErro.Incompativel, diferenca);
            sala.Jogador2 = conexao;
            sala.Identidade2 = pedido.Identidade;
            sala.PareadaEm = DateTime.UtcNow;
            conexao.Sala = sala;
            conexao.Jogador = 2;
        }
        campanhas.MarcarPartida(codigo, agora);
        log.LogInformation("Sala {Codigo} pareada", codigo);
        int atraso = configuracao.AtrasoEntrada;
        string? cartao = sala.Cartao == null ? null : Convert.ToBase64String(sala.Cartao);
        await sala.Jogador1.Enviar(new Pareado(1, atraso, sala.Modo, cartao)).ConfigureAwait(false);
        await conexao.Enviar(new Pareado(2, atraso, sala.Modo, cartao)).ConfigureAwait(false);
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
                if (h.Quadro > sala.UltimoQuadro) sala.UltimoQuadro = h.Quadro;
                if (divergencia is long quadro)
                {
                    log.LogWarning("Sala {Codigo}: dessincronia no quadro {Quadro}", sala.Codigo, quadro);
                    await Encerrar(sala, new Erro(CodigoErro.Dessincronia,
                        $"Os dois jogos se desencontraram no quadro {quadro}. A partida foi encerrada.")).ConfigureAwait(false);
                }
                break;
            case SaveFeito feito:
                await ReceberSave(sala, conexao, feito).ConfigureAwait(false);
                break;
        }
    }

    /// <summary>Os dois mandam o hash do cartão gravado; o jogador 1 manda também o arquivo. Só guarda se baterem.</summary>
    private async Task ReceberSave(Sala sala, Conexao conexao, SaveFeito feito)
    {
        byte[]? dados = null;
        if (conexao.Jogador == 1)
        {
            dados = ArquivoSave.DeBase64(feito.Dados, out string? problema);
            if (dados == null || !string.Equals(ArquivoSave.Hash(dados), feito.Hash, StringComparison.OrdinalIgnoreCase))
            {
                log.LogWarning("Sala {Codigo}: save do jogador 1 recusado ({Problema})", sala.Codigo, problema ?? "hash não confere");
                return;
            }
        }
        (string Hash, byte[]? Dados) p1, p2;
        lock (sala.SavePendente)
        {
            sala.SavePendente[conexao.Jogador - 1] = (feito.Hash, dados);
            if (sala.SavePendente[0] is not { } a || sala.SavePendente[1] is not { } b) return;
            (p1, p2) = (a, b);
            sala.SavePendente[0] = sala.SavePendente[1] = null;
        }
        if (!string.Equals(p1.Hash, p2.Hash, StringComparison.OrdinalIgnoreCase))
        {
            log.LogWarning("Sala {Codigo}: os dois jogadores gravaram saves diferentes; nada foi guardado", sala.Codigo);
            return;
        }
        InfoSave info = campanhas.Guardar(sala.Codigo, p1.Dados!, "partida", Agora());
        sala.SavesGravados++;
        log.LogInformation("Sala {Codigo}: save da partida guardado ({Id})", sala.Codigo, info.Id);
        await sala.Jogador1.Enviar(new SaveGuardado(info)).ConfigureAwait(false);
        if (sala.Jogador2 != null) await sala.Jogador2.Enviar(new SaveGuardado(info)).ConfigureAwait(false);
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
            await Encerrar(sala, new Erro(CodigoErro.Expirada, $"A sala {CodigoSala.Formatar(sala.Codigo)} expirou sem o segundo jogador.")).ConfigureAwait(false);
            await sala.Jogador1.Fechar("sala expirada").ConfigureAwait(false);
        }
    }

    private void Remover(Sala sala, string motivo)
    {
        lock (_trava)
        {
            if (sala.Encerrada) return;
            sala.Encerrada = true;
            _salas.TryRemove(new KeyValuePair<string, Sala>(sala.Codigo, sala));
        }
        log.LogInformation("Sala {Codigo} encerrada: {Motivo}", sala.Codigo, motivo);
        if (sala.PareadaEm is DateTime inicio)
            partidas.Registrar(new Partida(sala.Codigo, inicio, DateTime.UtcNow, Identidade.NomeExibido(sala.Identidade.Nome),
                Identidade.NomeExibido(sala.Identidade2?.Nome), sala.Identidade.Programa, sala.UltimoQuadro,
                sala.SaveInicial?.Fase, sala.SavesGravados, motivo));
    }
}
