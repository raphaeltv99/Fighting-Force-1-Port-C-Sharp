#nullable enable
// T14.4 — Sessão online no jogo.
//
// PreparacaoOnline conecta ao servidor, cria ou entra na sala e espera o Pareado (no launcher ou na linha de
// comando). Daí sai uma SessaoOnline, que o Boot liga à janela do jogo: a cada VBlank ela agenda os botões deste
// PC no lockstep, envia o lote ao servidor e só deixa o quadro seguir quando os botões dos dois jogadores
// chegaram. A cada 30 quadros manda o hash da RAM, que o servidor compara com o do outro lado.
using System.Diagnostics;
using System.Reflection;
using System.Security.Cryptography;
using FF1.Psx;
using FF1.Psx.Cd;
using FF1.Rede;

namespace FF1.App;

/// <summary>A sessão acabou (o outro saiu, dessincronia, servidor caiu, tempo esgotado). Mensagem em português.</summary>
public sealed class SessaoOnlineEncerradaException(string mensagem) : Exception(mensagem);

public static class IdentidadeLocal
{
    /// <summary>Versão do programa: a do assembly com o commit (o SDK acrescenta +commit quando compila de um clone git).</summary>
    public static string VersaoPrograma { get; } =
        typeof(IdentidadeLocal).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
        ?? typeof(IdentidadeLocal).Assembly.GetName().Version?.ToString() ?? "0";

    public static Identidade Criar(byte[] gameExe) =>
        new(Protocolo.Versao, VersaoPrograma, Convert.ToHexString(SHA256.HashData(gameExe)));

    /// <summary>O campo Jogo junta o GAME.EXE e o sumário do CD (faixas, início e tamanho de cada uma): o jogo lê
    /// o sumário e a posição da música para a RAM, então imagens com faixas diferentes (por exemplo uma sem as
    /// músicas) dessincronizariam mesmo com o mesmo executável.</summary>
    public static Identidade Criar(byte[] gameExe, IReadOnlyList<TrilhaCd> trilhas)
    {
        ArgumentNullException.ThrowIfNull(trilhas);
        var sumario = new System.Text.StringBuilder();
        foreach (TrilhaCd t in trilhas) sumario.Append($"{t.Numero}:{t.LbaInicio}:{t.Setores};");
        byte[] dados = [.. gameExe, .. System.Text.Encoding.ASCII.GetBytes(sumario.ToString())];
        return new(Protocolo.Versao, VersaoPrograma, Convert.ToHexString(SHA256.HashData(dados)));
    }

    /// <summary>Só o GAME.EXE (para os nomes das fases na lista de saves).</summary>
    public static byte[] LerGameExe(string? disco, string pastaDados)
    {
        if (string.IsNullOrEmpty(disco) && string.IsNullOrEmpty(pastaDados))
            throw new DiscoNaoSuportadoException("Escolha a imagem do disco na seção DISCO.");
        using ImagemCd imagem = !string.IsNullOrEmpty(disco) ? ImagemCd.AbrirImagem(disco) : new ImagemCd(Path.Combine(pastaDados, "DISC01.bin"));
        return DiscoJogo.LerGameExe(imagem);
    }

    /// <summary>Lê o GAME.EXE da imagem escolhida (ou da pasta de desenvolvimento) e monta a identidade.</summary>
    public static Identidade Calcular(string? disco, string pastaDados)
    {
        if (string.IsNullOrEmpty(disco) && string.IsNullOrEmpty(pastaDados))
            throw new DiscoNaoSuportadoException("Escolha a imagem do disco na seção DISCO antes de jogar online.");
        using ImagemCd imagem = !string.IsNullOrEmpty(disco) ? ImagemCd.AbrirImagem(disco) : new ImagemCd(Path.Combine(pastaDados, "DISC01.bin"));
        return Criar(DiscoJogo.LerGameExe(imagem), imagem.Trilhas);
    }
}

public enum EstadoPreparacao { Conectando, AguardandoSegundo, Entrando, Pareado, Falhou, Cancelado }

/// <summary>Conecta, cria ou entra na sala e espera o segundo jogador, em segundo plano. O launcher lê Estado e
/// Mensagem a cada quadro; ao parear, Sessao fica pronta.</summary>
public sealed class PreparacaoOnline : IDisposable
{
    private readonly CancellationTokenSource _cancelamento = new();
    private readonly Task _tarefa;
    private ClienteSala? _cliente;
    private SessaoOnline? _sessao;
    private volatile EstadoPreparacao _estado = EstadoPreparacao.Conectando;
    private volatile string _mensagem = "Conectando ao servidor...";

    private PreparacaoOnline(string endereco, Mensagem pedido, Func<Identidade> identidade)
    {
        Endereco = endereco;
        _tarefa = Task.Run(() => ExecutarAsync(pedido, identidade));
    }

    /// <summary>Abre a sala da campanha do código (quem abre é o jogador 1). Save: o id do save da campanha com que a
    /// partida começa; null começa do início. Fase 18: só salas clássicas.</summary>
    public static PreparacaoOnline Criar(string endereco, string codigo, string? save, Func<Identidade> identidade) =>
        new(endereco, new CriarSala(ModoSala.Classico, null!, CodigoSala.Normalizar(codigo), save), identidade);

    /// <summary>Cria uma campanha nova e já abre a sala dela, começando do início (linha de comando e testes).</summary>
    public static PreparacaoOnline CriarNova(string endereco, Func<Identidade> identidade) =>
        new(endereco, new CriarSala(ModoSala.Classico, null!), identidade);

    /// <summary>Entra na sala do código (quem entra é o jogador 2).</summary>
    public static PreparacaoOnline Entrar(string endereco, string codigo, Func<Identidade> identidade) =>
        new(endereco, new EntrarSala(CodigoSala.Normalizar(codigo), null!), identidade);

    public string Endereco { get; }
    public EstadoPreparacao Estado => _estado;
    public string Mensagem => _mensagem;
    public string? Codigo { get; private set; }
    public ModoSala? Modo { get; private set; }
    public double? PingMs { get; private set; }
    /// <summary>O código do erro do servidor quando falhou (ex.: SalaOcupada, para o launcher oferecer CONECTAR).</summary>
    public CodigoErro? CodigoDoErro { get; private set; }
    /// <summary>Quando a sala expira se o segundo jogador não chegar (só para quem criou).</summary>
    public DateTime? ExpiraEm { get; private set; }

    /// <summary>Tempo até a sala expirar (para o contador da tela); null se não há sala aguardando.</summary>
    public TimeSpan? TempoRestante => ExpiraEm is DateTime fim && _estado == EstadoPreparacao.AguardandoSegundo
        ? (fim > DateTime.UtcNow ? fim - DateTime.UtcNow : TimeSpan.Zero) : null;
    public bool Terminou => _estado is EstadoPreparacao.Pareado or EstadoPreparacao.Falhou or EstadoPreparacao.Cancelado;

    /// <summary>A sessão pareada; quem a toma passa a ser o dono (e a encerra).</summary>
    public SessaoOnline? TomarSessao()
    {
        SessaoOnline? sessao = _sessao;
        _sessao = null;
        return sessao;
    }

    /// <summary>Espera terminar (linha de comando e testes).</summary>
    public bool Esperar(TimeSpan limite) => _tarefa.Wait(limite);

    private void Mudar(EstadoPreparacao estado, string mensagem) { _mensagem = mensagem; _estado = estado; }

    private async Task ExecutarAsync(Mensagem pedido, Func<Identidade> fazerIdentidade)
    {
        CancellationToken ct = _cancelamento.Token;
        try
        {
            if (!EnderecoServidor.Valido(Endereco))
            {
                Mudar(EstadoPreparacao.Falhou, "Endereço do servidor inválido: use wss://servidor/sala.");
                return;
            }
            if (pedido is EntrarSala e && !CodigoSala.Valido(e.Codigo))
            {
                Mudar(EstadoPreparacao.Falhou, $"Código inválido: são {CodigoSala.Tamanho} letras ou números (sem 0, O, 1, I ou L).");
                return;
            }
            Identidade identidade;
            try { identidade = fazerIdentidade(); }
            catch (Exception ex) when (ex is IOException or DiscoNaoSuportadoException or InvalidDataException or UnauthorizedAccessException or FormatException)
            {
                Mudar(EstadoPreparacao.Falhou, ex.Message);
                return;
            }
            pedido = pedido switch
            {
                CriarSala c => c with { Identidade = identidade },
                EntrarSala en => en with { Identidade = identidade },
                _ => pedido,
            };

            _cliente = await ClienteSala.ConectarAsync(new Uri(Endereco.Trim()), TimeSpan.FromSeconds(10), ct).ConfigureAwait(false);
            // Fase 18: a sala pertence a uma campanha; primeiro a campanha é aberta (ou criada, sem código).
            _cliente.Enviar(pedido is CriarSala abrir ? new AbrirCampanha(abrir.Codigo, identidade) : pedido);
            Mudar(pedido is CriarSala ? EstadoPreparacao.Conectando : EstadoPreparacao.Entrando,
                pedido is CriarSala ? "Abrindo a sala..." : "Entrando na sala...");
            var relogio = Stopwatch.StartNew();
            long ultimoPing = -10_000;
            while (!ct.IsCancellationRequested)
            {
                // Ping a cada 5 s mantém a conexão viva enquanto o outro não chega (o servidor derruba em 30 s sem tráfego).
                if (relogio.ElapsedMilliseconds - ultimoPing >= 5000)
                {
                    ultimoPing = relogio.ElapsedMilliseconds;
                    _cliente.Enviar(new Ping(relogio.ElapsedMilliseconds));
                }
                Mensagem? m = await _cliente.ReceberAsync(TimeSpan.FromSeconds(1), ct).ConfigureAwait(false);
                if (m is null)
                {
                    if (_cliente.Falha != null) { Mudar(EstadoPreparacao.Falhou, _cliente.Falha); return; }
                    continue;
                }
                switch (m)
                {
                    case Campanha campanha when pedido is CriarSala sala:
                        // O código só aparece na tela com a sala aberta (SalaCriada).
                        pedido = sala with { Codigo = campanha.Codigo };
                        _cliente.Enviar(pedido);
                        break;
                    case SalaCriada criada:
                        Codigo = criada.Codigo;
                        Modo = criada.Modo;
                        ExpiraEm = DateTime.UtcNow.AddSeconds(criada.ExpiraEm is int s and > 0 ? s : 600);
                        Mudar(EstadoPreparacao.AguardandoSegundo, "Aguardando o segundo jogador...");
                        break;
                    case Pong p:
                        PingMs = relogio.ElapsedMilliseconds - p.Marca;
                        break;
                    case Pareado par:
                        Modo = par.Modo;
                        if (pedido is EntrarSala en) Codigo = en.Codigo;
                        _sessao = new SessaoOnline(_cliente, par, Codigo ?? "", PingMs ?? 0);
                        _cliente = null;
                        Mudar(EstadoPreparacao.Pareado, $"Pareado! Você é o jogador {par.Jogador}.");
                        return;
                    case Erro erro:
                        CodigoDoErro = erro.Codigo;
                        Mudar(EstadoPreparacao.Falhou, erro.Texto);
                        return;
                }
            }
        }
        catch (OperationCanceledException) { }
        catch (ClienteSalaException ex) { Mudar(EstadoPreparacao.Falhou, ex.Message); }
        catch (Exception ex)
        {
            Mudar(EstadoPreparacao.Falhou, $"Erro inesperado: {ex.Message}");
        }
        finally
        {
            if (ct.IsCancellationRequested && _estado != EstadoPreparacao.Pareado)
                Mudar(EstadoPreparacao.Cancelado, "Cancelado.");
            if (_estado != EstadoPreparacao.Pareado && _cliente != null)
            {
                _cliente.Enviar(new Saida("cancelou"));
                await _cliente.EncerrarAsync(TimeSpan.FromSeconds(1)).ConfigureAwait(false);
                _cliente = null;
            }
        }
    }

    public void Cancelar() => _cancelamento.Cancel();

    public void Dispose()
    {
        _cancelamento.Cancel();
        try { _tarefa.Wait(TimeSpan.FromSeconds(3)); } catch (AggregateException) { }
        _sessao?.Dispose();
        _sessao = null;
        _cancelamento.Dispose();
    }
}

/// <summary>Partida em andamento: lockstep sobre o cliente da sala.</summary>
public sealed class SessaoOnline : IEntradasSincronizadas, IDisposable
{
    /// <summary>A cada quantos VBlanks o hash da RAM é enviado.</summary>
    public const int IntervaloHash = 30;

    private readonly ClienteSala _cliente;
    private readonly Lockstep _lockstep;
    private readonly Stopwatch _relogio = Stopwatch.StartNew();
    private ushort _p1, _p2;
    private long _ultimoPing = -10_000;
    private long _ultimoLote = -10_000;
    private string? _fimPendente;
    private bool _recebeuAlgo;
    private bool _encerrada;

    public SessaoOnline(ClienteSala cliente, Pareado pareado, string codigo, double pingMs)
    {
        ArgumentNullException.ThrowIfNull(cliente);
        ArgumentNullException.ThrowIfNull(pareado);
        _cliente = cliente;
        _lockstep = new Lockstep(pareado.Jogador, pareado.Atraso);
        Modo = pareado.Modo;
        Codigo = codigo;
        PingMs = pingMs;
        if (pareado.Cartao != null)
            Cartao = ArquivoSave.DeBase64(pareado.Cartao, out string? problema)
                ?? throw new SessaoOnlineEncerradaException($"O servidor mandou um save inválido: {problema}");
    }

    /// <summary>Fase 18: o save da campanha com que os dois começam (null: cartão vazio). O Boot o põe no cartão 1.</summary>
    public byte[]? Cartao { get; }
    /// <summary>Saves desta partida que o servidor já guardou na campanha.</summary>
    public int SavesGuardados { get; private set; }
    /// <summary>Chamado quando o servidor confirma um save guardado (o Boot mostra um aviso na tela).</summary>
    public Action<InfoSave>? AoGuardarSave { get; set; }

    /// <summary>O jogo gravou o save no cartão: os dois mandam o hash e o jogador 1 manda o arquivo. O servidor só
    /// guarda quando os hashes batem. Nada disso entra na RAM do jogo.</summary>
    public void CartaoGravado(byte[] dados)
    {
        ArgumentNullException.ThrowIfNull(dados);
        if (_encerrada || ArquivoSave.Problema(dados) != null) return;
        string hash = ArquivoSave.Hash(dados);
        _cliente.Enviar(new SaveFeito(hash, Jogador == 1 ? Convert.ToBase64String(dados) : null));
    }

    public int Jogador => _lockstep.JogadorLocal;
    public int Atraso => _lockstep.Atraso;
    public ModoSala Modo { get; }
    public string Codigo { get; }
    public double PingMs { get; private set; }
    /// <summary>Quadros consumidos pelo lockstep.</summary>
    public long Quadro => _lockstep.Quadro;
    /// <summary>Quantas vezes um quadro teve de esperar o outro jogador (para o relatório da T14.6).</summary>
    public long QuadrosComEspera { get; private set; }
    /// <summary>Por que a sessão acabou (mostrado no launcher); null enquanto está em jogo.</summary>
    public string? MotivoFim { get; private set; }

    /// <summary>Sem resposta do outro por este tempo, a sessão encerra.</summary>
    public TimeSpan LimiteEspera { get; set; } = TimeSpan.FromSeconds(10);
    /// <summary>No começo (enquanto os dois ainda carregam o jogo) a espera pode ser maior.</summary>
    public TimeSpan LimiteEsperaInicial { get; set; } = TimeSpan.FromSeconds(30);
    /// <summary>Esperas maiores que isto mostram o aviso na tela.</summary>
    public TimeSpan EsperaVisivel { get; set; } = TimeSpan.FromMilliseconds(300);
    /// <summary>Desenha "Aguardando o outro jogador..." (também processa os eventos da janela).</summary>
    public Action<string>? MostrarEspera { get; set; }
    /// <summary>A janela foi fechada durante a espera.</summary>
    public Func<bool>? DeveFechar { get; set; }

    public void NovoQuadro(Func<ushort> lerLocal)
    {
        ArgumentNullException.ThrowIfNull(lerLocal);
        if (_encerrada) throw new SessaoOnlineEncerradaException(MotivoFim ?? "A sessão online já terminou.");
        _lockstep.RegistrarLocal(lerLocal());
        Processar();
        EnviarLote();

        if (_lockstep.TentarConsumir(out _p1, out _p2)) return;

        QuadrosComEspera++;
        var espera = Stopwatch.StartNew();
        long ultimoDesenho = -1000;
        while (true)
        {
            Thread.Sleep(1);
            Processar();
            if (_lockstep.TentarConsumir(out _p1, out _p2)) return;
            if (_fimPendente != null) Encerrar(_fimPendente);
            if (_cliente.Falha != null) Encerrar(_cliente.Falha);
            TimeSpan limite = _recebeuAlgo ? LimiteEspera : LimiteEsperaInicial;
            if (espera.Elapsed > limite)
                Encerrar($"O outro jogador não respondeu por {limite.TotalSeconds:0} segundos. A partida foi encerrada.");
            EnviarLote();
            if (espera.Elapsed >= EsperaVisivel && espera.ElapsedMilliseconds - ultimoDesenho >= 50)
            {
                ultimoDesenho = espera.ElapsedMilliseconds;
                MostrarEspera?.Invoke($"Aguardando o outro jogador... (ping {PingMs:0} ms)");
                if (DeveFechar?.Invoke() == true)
                    throw new JanelaFechadaException();
            }
        }
    }

    public ushort Ler(int porta) => porta switch
    {
        0 => _p1,
        1 => _p2,
        _ => throw new ArgumentOutOfRangeException(nameof(porta)),
    };

    /// <summary>Chamado no fim de cada VBlank: a cada 30 quadros manda o hash da RAM. Quadros forçados (meio de uma
    /// função) não são comparados, como em --hash-quadros.</summary>
    /// <param name="ram">Se dado, a RAM do quadro fica guardada (os últimos 8 envios) para, numa dessincronia,
    /// ser gravada em disco e comparada com a do outro PC (ferramentas/comparar_ram.py). Nada vai ao servidor.</param>
    public void QuadroCompleto(long quadro, bool forcado, Func<uint> hashRam, ReadOnlySpan<byte> ram = default)
    {
        ArgumentNullException.ThrowIfNull(hashRam);
        if (_encerrada || forcado || quadro % IntervaloHash != 0) return;
        _cliente.Enviar(new HashQuadro(quadro, hashRam()));
        if (!ram.IsEmpty)
        {
            var (_, copia) = _fotos[_proximaFoto];
            if (copia == null || copia.Length != ram.Length) copia = new byte[ram.Length];
            ram.CopyTo(copia);
            _fotos[_proximaFoto] = (quadro, copia);
            _proximaFoto = (_proximaFoto + 1) % _fotos.Length;
        }
    }

    private readonly (long Quadro, byte[]? Ram)[] _fotos = new (long, byte[]?)[8];
    private int _proximaFoto;

    /// <summary>Pasta onde a RAM do quadro dessincronizado é gravada; null não grava.</summary>
    public string? PastaDessincronia { get; set; }
    /// <summary>Arquivo gravado na última dessincronia (para o log e a mensagem).</summary>
    public string? ArquivoDessincronia { get; private set; }

    private void GravarDessincronia(string texto)
    {
        if (PastaDessincronia == null) return;
        var achado = System.Text.RegularExpressions.Regex.Match(texto, @"quadro (\d+)");
        if (!achado.Success || !long.TryParse(achado.Groups[1].Value, out long quadro)) return;
        foreach (var (q, ram) in _fotos)
        {
            if (q != quadro || ram == null) continue;
            try
            {
                Directory.CreateDirectory(PastaDessincronia);
                string arquivo = Path.Combine(PastaDessincronia, $"dessincronia-{Codigo}-quadro{quadro}-jogador{Jogador}.ram");
                File.WriteAllBytes(arquivo, ram);
                ArquivoDessincronia = arquivo;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            return;
        }
    }

    /// <summary>Intervalo mínimo entre dois lotes. A 60 quadros/s não muda nada (um lote por quadro); sem janela,
    /// na velocidade máxima, segura a conta abaixo do limite de mensagens por segundo do servidor (240).</summary>
    public const int IntervaloMinimoLoteMs = 6;

    private void EnviarLote()
    {
        if (_relogio.ElapsedMilliseconds - _ultimoLote >= IntervaloMinimoLoteMs && _lockstep.Lote() is Entradas lote)
        {
            _ultimoLote = _relogio.ElapsedMilliseconds;
            _cliente.Enviar(lote);
        }
        if (_relogio.ElapsedMilliseconds - _ultimoPing >= 1000)
        {
            _ultimoPing = _relogio.ElapsedMilliseconds;
            _cliente.Enviar(new Ping(_relogio.ElapsedMilliseconds));
        }
    }

    private void Processar()
    {
        while (_cliente.Recebidas.TryRead(out Mensagem? m))
        {
            switch (m)
            {
                case Entradas lote:
                    _recebeuAlgo = true;
                    try { _lockstep.Receber(lote); }
                    catch (InvalidDataException ex) { Encerrar($"Erro de protocolo: {ex.Message}"); }
                    break;
                case Pong p:
                    PingMs = _relogio.ElapsedMilliseconds - p.Marca;
                    break;
                case SaveGuardado guardado:
                    SavesGuardados++;
                    AoGuardarSave?.Invoke(guardado.Save);
                    break;
                case Erro { Codigo: CodigoErro.OutroSaiu } erro:
                    // As entradas que o outro mandou antes de sair ainda valem: só encerra quando faltar alguma.
                    _fimPendente ??= erro.Texto;
                    break;
                case Erro erro:
                    if (erro.Codigo == CodigoErro.Dessincronia) GravarDessincronia(erro.Texto);
                    Encerrar(ArquivoDessincronia == null ? erro.Texto
                        : erro.Texto + " A RAM desse quadro foi gravada na pasta dessincronias da configuração.");
                    break;
            }
        }
    }

    private void Encerrar(string motivo)
    {
        _encerrada = true;
        MotivoFim ??= motivo;
        throw new SessaoOnlineEncerradaException(MotivoFim);
    }

    /// <summary>Avisa o servidor (o outro recebe "saiu") e fecha a conexão.</summary>
    public void Dispose()
    {
        // O último lote vai sem a espera mínima: o outro ainda pode usar os quadros já agendados.
        if (!_encerrada && _lockstep.Lote() is Entradas lote) _cliente.Enviar(lote);
        _encerrada = true;
        _cliente.Enviar(new Saida("saiu"));
        _cliente.EncerrarAsync(TimeSpan.FromSeconds(2)).GetAwaiter().GetResult();
    }
}
