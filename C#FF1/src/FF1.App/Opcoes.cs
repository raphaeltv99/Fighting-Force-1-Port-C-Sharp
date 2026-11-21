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
    public long CapturarNoQuadro { get; private set; }

    public bool DeveAbrirLauncher => !SemLauncher && !SemJanela && Quadros == 0
        && ArquivoEntrada == null && GravarEntrada == null && Verificar == null
        && !VerificarFeitas && HashQuadros == null;

    private Opcoes()
    {
    }

    public void AplicarConfiguracao(ConfiguracaoUsuario configuracao)
    {
        ArgumentNullException.ThrowIfNull(configuracao);
        configuracao.Normalizar();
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
        if (GeometriaPrecisaExplicita || TexturasPerspectivaExplicita)
        {
            configuracao.Video.GeometriaPrecisa = true;
            if (configuracao.Video.EscalaInterna == 1) configuracao.Video.EscalaInterna = 2;
        }
        if (PastaTexturasHdExplicita != null)
        {
            configuracao.Video.TexturasHd = true;
            configuracao.Video.PastaTexturasHd = PastaTexturasHdExplicita;
            configuracao.Video.RenderizadorModerno = true;
            if (configuracao.Video.EscalaInterna is not (2 or 3)) configuracao.Video.EscalaInterna = 2;
        }
        if (CatalogarTexturas != null)
        {
            configuracao.Video.RenderizadorModerno = true;
            if (configuracao.Video.EscalaInterna is not (2 or 3)) configuracao.Video.EscalaInterna = 2;
        }
        if (FiltroVideoExplicito.HasValue)
            configuracao.Video.Filtro = FiltroVideoExplicito.Value;
        Configuracao = configuracao;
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
                case "--escala-interna":
                    opcoes.EscalaInternaExplicita = LerInteiro(args, ref i, argumento, minimo: 1);
                    if (opcoes.EscalaInternaExplicita > 4)
                        throw new ArgumentException("--escala-interna aceita valores de 1 a 4.");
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

        throw new DirectoryNotFoundException(
            "Não achei a imagem do disco (C#FF1/dados/DISC01.bin). Informe a pasta com --dados CAMINHO.");
    }
}
