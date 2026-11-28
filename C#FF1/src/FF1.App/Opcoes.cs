#nullable enable
using System.Globalization;

namespace FF1.App;

public sealed class Opcoes
{
    public string Modo { get; private set; } = "nativo"; // T11.6: nativo é o padrão; híbrido = diagnóstico
    public bool SemJanela { get; private set; }
    public int Quadros { get; private set; }
    public bool VelocidadeMaxima { get; private set; }
    public string PastaDados { get; private set; } = string.Empty;
    private bool _pastaDadosExplicita;
    public string? ArquivoEntrada { get; private set; }
    public string? GravarEntrada { get; private set; }
    public bool LogHardware { get; private set; }
    public string? Verificar { get; private set; }
    public bool VerificarFeitas { get; private set; }
    public int MaxVerificacoes { get; private set; } = 3;
    public bool SemCSharpDoJogo { get; private set; }
    public string? LigarSomente { get; private set; }
    public string? HashQuadros { get; private set; }
    public bool RelogioPorQuadro { get; private set; }
    public bool SemLauncher { get; private set; }
    public ConfiguracaoUsuario Configuracao { get; private set; } = new();
    public int? EscalaInternaExplicita { get; private set; }
    public bool RenderizadorGpuExplicito { get; private set; }
    public bool RenderizadorCpuExplicito { get; private set; }
    /// <summary>Medição: janela sem VSync e sem limite de FPS.</summary>
    public bool SemLimiteFps { get; private set; }
    public bool GeometriaPrecisaExplicita { get; private set; }
    public bool TexturasPerspectivaExplicita { get; private set; }
    public bool WidescreenExplicito { get; private set; }
    public bool Interpolar60Explicito { get; private set; }
    public PerfilGrafico? PerfilGraficoExplicito { get; private set; }
    /// <summary>T12.4: pedidos de save state por quadro (testes): salvar/carregar no quadro Q, no arquivo.</summary>
    public List<(FF1.Psx.TipoPedidoEstado Tipo, long Quadro, string Caminho)> PedidosEstado { get; } = new();
    public string? PastaTexturasHdExplicita { get; private set; }
    public string? CatalogarTexturas { get; private set; }
    public FiltroVideo? FiltroVideoExplicito { get; private set; }
    public string? CapturarTela { get; private set; }
    /// <summary>T12.6: salva a imagem interna do quadro (área exibida, na escala interna), sem passar pela janela.</summary>
    public string? CapturarInterna { get; private set; }
    /// <summary>T13.2: imagem do disco do jogador (.cue/.bin); sem ela, usa C#FF1/dados (desenvolvimento).</summary>
    public string? Disco { get; private set; }
    private bool _discoExplicito;
    public long CapturarNoQuadro { get; private set; }
    /// <summary>T14.4: partida online pareada (launcher ou --online-*); null no jogo local.</summary>
    public SessaoOnline? Online { get; set; }
    /// <summary>T14.4: --online-criar classico|modificado (linha de comando e testes de ponta a ponta).</summary>
    public FF1.Rede.ModoSala? OnlineCriar { get; private set; }
    /// <summary>T14.4: --online-entrar CODIGO.</summary>
    public string? OnlineEntrar { get; private set; }
    /// <summary>T14.4: --online-servidor wss://.../sala (padrão: o da configuração).</summary>
    public string? OnlineServidor { get; private set; }
    /// <summary>T14.4: --online-codigo-arquivo: grava ali o código da sala criada (para o roteiro de teste).</summary>
    public string? OnlineCodigoArquivo { get; private set; }
    /// <summary>Fase 18: --online-campanha CODIGO com --online-criar: abre a sala dessa campanha (sem ele, cria uma nova).</summary>
    public string? OnlineCampanha { get; private set; }
    /// <summary>Fase 18: --online-save ID: o save da campanha com que a partida começa (sem ele, do início).</summary>
    public string? OnlineSave { get; private set; }
    public bool PedeOnline => OnlineCriar != null || OnlineEntrar != null;

    public bool DeveAbrirLauncher => !SemLauncher && !SemJanela && Quadros == 0 && !PedeOnline
        && ArquivoEntrada == null && GravarEntrada == null && Verificar == null
        && !VerificarFeitas && HashQuadros == null;

    private Opcoes()
    {
    }

    public void AplicarConfiguracao(ConfiguracaoUsuario configuracao)
    {
        ArgumentNullException.ThrowIfNull(configuracao);
        configuracao.Normalizar();
        if (PerfilGraficoExplicito is PerfilGrafico perfil)
            configuracao.Video.AplicarPerfil(perfil);
        if (EscalaInternaExplicita is int escala)
            configuracao.Video.EscalaInterna = escala;
        if (RenderizadorGpuExplicito)
            configuracao.Video.RenderizadorModerno = true;
        if (RenderizadorCpuExplicito)
            configuracao.Video.RenderizadorModerno = false;
        if (SemLimiteFps)
            configuracao.Video.SemLimiteParaMedicao = true;
        if (TexturasPerspectivaExplicita)
            configuracao.Video.TexturasPerspectiva = true;
        if (Interpolar60Explicito)
        {
            configuracao.Video.Interpolar60 = true;
            configuracao.Video.RenderizadorModerno = true;
            configuracao.Video.GeometriaPrecisa = true;
            if (configuracao.Video.EscalaInterna == 1) configuracao.Video.EscalaInterna = 2;
        }
        if (WidescreenExplicito)
        {
            configuracao.Video.Widescreen = true;
            configuracao.Video.RenderizadorModerno = true;
            configuracao.Video.GeometriaPrecisa = true;
            if (configuracao.Video.EscalaInterna == 1) configuracao.Video.EscalaInterna = 2;
        }
        if (GeometriaPrecisaExplicita || TexturasPerspectivaExplicita)
        {
            configuracao.Video.GeometriaPrecisa = true;
            if (configuracao.Video.EscalaInterna == 1) configuracao.Video.EscalaInterna = 2;
        }
        if (PastaTexturasHdExplicita != null)
        {
            configuracao.Video.TexturasHd = true;
            configuracao.Video.PastaTexturasHd = PastaTexturasHdExplicita;
            // T12.10: as texturas HD valem com a placa de vídeo e com a CPU, em qualquer escala a partir de 2x.
            if (configuracao.Video.EscalaInterna == 1) configuracao.Video.EscalaInterna = 2;
        }
        if (CatalogarTexturas != null)
        {
            configuracao.Video.RenderizadorModerno = true;
            if (configuracao.Video.EscalaInterna is not (2 or 3)) configuracao.Video.EscalaInterna = 2;
        }
        if (FiltroVideoExplicito.HasValue)
            configuracao.Video.Filtro = FiltroVideoExplicito.Value;
        Configuracao = configuracao;
        UsarDiscoDaConfiguracao(configuracao);
    }

    public static Opcoes Ler(string[] args)
    {
        ArgumentNullException.ThrowIfNull(args);
        var opcoes = new Opcoes();

        for (int i = 0; i < args.Length; i++)
        {
            string argumento = args[i];
            switch (argumento)
            {
                case "--modo":
                    opcoes.Modo = ObterValor(args, ref i, argumento).ToLowerInvariant();
                    if (opcoes.Modo is not ("hibrido" or "nativo"))
                        throw new ArgumentException($"Modo inválido: {opcoes.Modo}. Use hibrido ou nativo.");
                    break;
                case "--sem-janela":
                    opcoes.SemJanela = true;
                    break;
                case "--sem-launcher":
                    opcoes.SemLauncher = true;
                    break;
                case "--perfil-grafico":
                    string perfil = ObterValor(args, ref i, argumento).ToLowerInvariant();
                    opcoes.PerfilGraficoExplicito = perfil switch
                    {
                        "fiel" => PerfilGrafico.Fiel,
                        "moderno" => PerfilGrafico.Moderno,
                        _ => throw new ArgumentException($"Perfil gráfico inválido: {perfil}. Use fiel ou moderno.")
                    };
                    break;
                case "--escala-interna":
                    opcoes.EscalaInternaExplicita = LerInteiro(args, ref i, argumento, minimo: 1);
                    if (opcoes.EscalaInternaExplicita > FF1.Psx.Gpu.EscalaInternaMaxima)
                        throw new ArgumentException($"--escala-interna aceita valores de 1 a {FF1.Psx.Gpu.EscalaInternaMaxima} (acima de 4 só com o renderizador GPU).");
                    break;
                case "--renderizador-gpu":
                    opcoes.RenderizadorGpuExplicito = true;
                    break;
                case "--sem-limite-fps":
                    opcoes.SemLimiteFps = true;
                    break;
                case "--renderizador-cpu":
                    opcoes.RenderizadorCpuExplicito = true;
                    break;
                case "--geometria-precisa":
                    opcoes.GeometriaPrecisaExplicita = true;
                    break;
                case "--salvar-estado":
                case "--carregar-estado":
                    string pedido = ObterValor(args, ref i, argumento);
                    int doisPontos = pedido.IndexOf(':');
                    if (doisPontos <= 0 || !long.TryParse(pedido[..doisPontos], System.Globalization.NumberStyles.None,
                            System.Globalization.CultureInfo.InvariantCulture, out long quadroPedido) || doisPontos == pedido.Length - 1)
                        throw new ArgumentException($"{argumento} espera QUADRO:ARQUIVO.");
                    opcoes.PedidosEstado.Add((argumento == "--salvar-estado" ? FF1.Psx.TipoPedidoEstado.Salvar : FF1.Psx.TipoPedidoEstado.Carregar,
                        quadroPedido, Path.GetFullPath(pedido[(doisPontos + 1)..])));
                    break;
                case "--60fps":
                    opcoes.Interpolar60Explicito = true;
                    break;
                case "--widescreen":
                    opcoes.WidescreenExplicito = true;
                    break;
                case "--texturas-perspectiva":
                    opcoes.TexturasPerspectivaExplicita = true;
                    break;
                case "--texturas-hd":
                    opcoes.PastaTexturasHdExplicita = Path.GetFullPath(ObterValor(args, ref i, argumento));
                    break;
                case "--catalogar-texturas":
                    opcoes.CatalogarTexturas = Path.GetFullPath(ObterValor(args, ref i, argumento));
                    break;
                case "--filtro-video":
                    string filtro = ObterValor(args, ref i, argumento).ToLowerInvariant();
                    opcoes.FiltroVideoExplicito = filtro switch
                    {
                        "nearest" => FiltroVideo.Nearest,
                        "bilinear" => FiltroVideo.Bilinear,
                        "bicubico" => FiltroVideo.Bicubico,
                        "fxaa" => FiltroVideo.Fxaa,
                        _ => throw new ArgumentException($"Filtro de vídeo inválido: {filtro}.")
                    };
                    break;
                case "--disco":
                    opcoes.Disco = Path.GetFullPath(ObterValor(args, ref i, argumento));
                    opcoes._discoExplicito = true;
                    break;
                case "--capturar-interna":
                    opcoes.CapturarInterna = Path.GetFullPath(ObterValor(args, ref i, argumento));
                    break;
                case "--capturar-tela":
                    opcoes.CapturarTela = Path.GetFullPath(ObterValor(args, ref i, argumento));
                    break;
                case "--capturar-em":
                    opcoes.CapturarNoQuadro = LerInteiro(args, ref i, argumento, minimo: 1);
                    break;
                case "--quadros":
                    opcoes.Quadros = LerInteiro(args, ref i, argumento, minimo: 0);
                    break;
                case "--velocidade-maxima":
                    opcoes.VelocidadeMaxima = true;
                    break;
                case "--dados":
                    opcoes.PastaDados = Path.GetFullPath(ObterValor(args, ref i, argumento));
                    opcoes._pastaDadosExplicita = true;
                    break;
                case "--entrada":
                    opcoes.ArquivoEntrada = ObterValor(args, ref i, argumento);
                    break;
                case "--gravar-entrada":
                    opcoes.GravarEntrada = ObterValor(args, ref i, argumento);
                    break;
                case "--log-hardware":
                    opcoes.LogHardware = true;
                    break;
                case "--verificar":
                    opcoes.Verificar = ObterValor(args, ref i, argumento);
                    break;
                case "--verificar-feitas":
                    opcoes.VerificarFeitas = true;
                    break;
                case "--max-verificacoes":
                    opcoes.MaxVerificacoes = LerInteiro(args, ref i, argumento, minimo: 0);
                    break;
                case "--sem-csharp-do-jogo":
                    opcoes.SemCSharpDoJogo = true;
                    break;
                case "--ligar-somente":
                    opcoes.LigarSomente = ObterValor(args, ref i, argumento);
                    break;
                case "--relogio-por-quadro":
                    opcoes.RelogioPorQuadro = true;
                    break;
                case "--online-criar":
                    string modoSala = ObterValor(args, ref i, argumento).ToLowerInvariant();
                    opcoes.OnlineCriar = modoSala switch
                    {
                        "classico" => FF1.Rede.ModoSala.Classico,
                        // Fase 18: a sala MODIFICADA está desligada nesta versão (volta numa versão futura).
                        "modificado" => throw new ArgumentException("A sala modificada está desligada nesta versão. Use classico."),
                        _ => throw new ArgumentException($"Modo de sala inválido: {modoSala}. Use classico.")
                    };
                    break;
                case "--online-entrar":
                    opcoes.OnlineEntrar = FF1.Rede.CodigoSala.Normalizar(ObterValor(args, ref i, argumento));
                    if (!FF1.Rede.CodigoSala.Valido(opcoes.OnlineEntrar))
                        throw new ArgumentException($"Código de sala inválido: {opcoes.OnlineEntrar}.");
                    break;
                case "--online-servidor":
                    opcoes.OnlineServidor = ObterValor(args, ref i, argumento);
                    if (!FF1.Rede.EnderecoServidor.Valido(opcoes.OnlineServidor))
                        throw new ArgumentException("--online-servidor espera ws://... ou wss://.../sala.");
                    break;
                case "--online-codigo-arquivo":
                    opcoes.OnlineCodigoArquivo = Path.GetFullPath(ObterValor(args, ref i, argumento));
                    break;
                case "--online-campanha":
                    opcoes.OnlineCampanha = FF1.Rede.CodigoSala.Normalizar(ObterValor(args, ref i, argumento));
                    if (!FF1.Rede.CodigoSala.Valido(opcoes.OnlineCampanha))
                        throw new ArgumentException($"Código de sala inválido: {opcoes.OnlineCampanha}.");
                    break;
                case "--online-save":
                    opcoes.OnlineSave = ObterValor(args, ref i, argumento);
                    break;
                case "--hash-quadros":
                    opcoes.HashQuadros = ObterValor(args, ref i, argumento);
                    break;
                default:
                    throw new ArgumentException($"Opção desconhecida: {argumento}");
            }
        }

        if (opcoes.PastaDados.Length == 0 && opcoes.Disco == null)
            opcoes.PastaDados = EncontrarPastaDados();
        if (opcoes.SemJanela && !args.Contains("--velocidade-maxima", StringComparer.Ordinal))
            opcoes.VelocidadeMaxima = true;
        if (opcoes.CapturarTela != null && opcoes.SemJanela)
            throw new ArgumentException("--capturar-tela requer uma janela.");
        if (opcoes.CatalogarTexturas != null && opcoes.SemJanela)
            throw new ArgumentException("--catalogar-texturas requer uma janela.");
        if (opcoes.CapturarInterna != null && opcoes.SemJanela)
            throw new ArgumentException("--capturar-interna requer uma janela.");
        if (opcoes.OnlineCriar != null && opcoes.OnlineEntrar != null)
            throw new ArgumentException("Use --online-criar ou --online-entrar, não os dois.");
        if ((opcoes.OnlineCampanha != null || opcoes.OnlineSave != null) && opcoes.OnlineCriar == null)
            throw new ArgumentException("--online-campanha e --online-save valem com --online-criar.");
        if (opcoes.OnlineSave != null && opcoes.OnlineCampanha == null)
            throw new ArgumentException("--online-save precisa de --online-campanha (o código da sala).");
        if (opcoes.PedeOnline && (opcoes.Modo != "nativo" || opcoes.PedidosEstado.Count > 0))
            throw new ArgumentException("O jogo online exige o modo nativo e não aceita save states.");
        if ((opcoes.CapturarTela != null || opcoes.CapturarInterna != null) && opcoes.CapturarNoQuadro == 0)
            opcoes.CapturarNoQuadro = opcoes.Quadros > 0 ? opcoes.Quadros : 1;

        return opcoes;
    }

    private static string ObterValor(string[] args, ref int indice, string opcao)
    {
        if (indice + 1 >= args.Length || args[indice + 1].StartsWith("--", StringComparison.Ordinal))
            throw new ArgumentException($"A opção {opcao} requer um valor.");
        return args[++indice];
    }

    private static int LerInteiro(string[] args, ref int indice, string opcao, int minimo)
    {
        string valor = ObterValor(args, ref indice, opcao);
        if (!int.TryParse(valor, NumberStyles.Integer, CultureInfo.InvariantCulture, out int resultado)
            || resultado < minimo)
            throw new ArgumentException($"Valor inválido para {opcao}: {valor}.");
        return resultado;
    }

    /// <summary>T13.3: usa a imagem escolhida no launcher, exceto quando a linha de comando já indicou o disco ou
    /// a pasta de dados, ou numa execução de teste (roteiro, hash, verificação) com a pasta C#FF1/dados presente.</summary>
    public void UsarDiscoDaConfiguracao(ConfiguracaoUsuario configuracao)
    {
        ArgumentNullException.ThrowIfNull(configuracao);
        if (_discoExplicito || _pastaDadosExplicita) return;
        string caminho = configuracao.Disco?.Caminho ?? string.Empty;
        bool execucaoDeTeste = !DeveAbrirLauncher && PastaDados.Length > 0;
        Disco = caminho.Length == 0 || execucaoDeTeste ? null : caminho;
    }

    /// <summary>Há de onde ler o jogo: uma imagem (--disco ou launcher) ou a pasta de desenvolvimento.</summary>
    public bool TemFonteDoJogo => Disco != null || PastaDados.Length > 0;

    private static string EncontrarPastaDados()
    {
        DirectoryInfo? diretorio = new(AppContext.BaseDirectory);
        while (diretorio != null)
        {
            string pastaDados = Path.Combine(diretorio.FullName, "dados");
            if (File.Exists(Path.Combine(pastaDados, "DISC01.bin")))
                return pastaDados;
            diretorio = diretorio.Parent;
        }

        // T13.3: sem a pasta de desenvolvimento, o jogo vem da imagem escolhida no launcher (ou --disco).
        return string.Empty;
    }
}
