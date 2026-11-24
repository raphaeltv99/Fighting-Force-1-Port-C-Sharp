#nullable enable
using System.Globalization;
using System.Text;

namespace FF1.Psx;

/// <summary>T14.4: entradas que vêm de fora do PC (jogo online). A cada VBlank a janela entrega os botões locais e
/// recebe os dos dois jogadores; o quadro só segue quando os dois chegaram.</summary>
public interface IEntradasSincronizadas
{
    /// <summary>Chamado uma vez por VBlank, antes de o jogo ler os controles. Pode esperar o outro jogador.</summary>
    void NovoQuadro(Func<ushort> lerLocal);
    /// <summary>Botões da porta 0 ou 1 neste VBlank.</summary>
    ushort Ler(int porta);
}

public sealed class JanelaComRoteiro : IJanela, IJanelaAltaResolucao, IJanelaRenderizacaoModerna, IRenderizadorGpu,
    IProvedorTexturasHd, IDisposable
{
    private readonly IJanela _janela;
    private readonly ReprodutorRoteiro? _reprodutor;
    private readonly GravadorRoteiro? _gravador;

    public JanelaComRoteiro(IJanela janela, string? arquivoEntrada, string? gravarEntrada)
    {
        ArgumentNullException.ThrowIfNull(janela);
        _janela = janela;
        if (arquivoEntrada != null)
            _reprodutor = new ReprodutorRoteiro(arquivoEntrada);
        if (gravarEntrada != null)
            _gravador = new GravadorRoteiro(gravarEntrada);
    }

    public bool DeveFechar => _janela.DeveFechar;

    public bool RenderizadorGpuAtivo => _janela is IRenderizadorGpu gpu && gpu.RenderizadorGpuAtivo;
    public void GpuSincronizarRegiao(ushort[] vram, int x, int y, int largura, int altura) =>
        ((IRenderizadorGpu)_janela).GpuSincronizarRegiao(vram, x, y, largura, altura);
    public void GpuDesenharTriangulo(in TrianguloGpu triangulo, ushort[] vram) =>
        ((IRenderizadorGpu)_janela).GpuDesenharTriangulo(triangulo, vram);
    public void GpuPreencher(ushort[] vram, int x, int y, int largura, int altura, ushort cor) =>
        ((IRenderizadorGpu)_janela).GpuPreencher(vram, x, y, largura, altura, cor);
    public void GpuApresentar(int x, int y, int largura, int altura, bool exibicaoLigada) =>
        ((IRenderizadorGpu)_janela).GpuApresentar(x, y, largura, altura, exibicaoLigada);

    /// <summary>T12.4: true enquanto um roteiro de entrada é gravado (carregar estado é recusado).</summary>
    public bool GravandoRoteiro => _gravador != null;

    /// <summary>T12.4: depois de carregar um estado o quadro volta; o roteiro é relido do início.</summary>
    public void ReposicionarRoteiro() => _reprodutor?.Reposicionar();

    /// <summary>T14.4: no jogo online as duas portas vêm daqui (e as duas contam como conectadas).</summary>
    public IEntradasSincronizadas? Sincronizadas { get; set; }

    public void ProcessarEventos()
    {
        _janela.ProcessarEventos();
        Sincronizadas?.NovoQuadro(LerLocal);
    }

    public bool ControleConectado(int porta) =>
        Sincronizadas != null ? porta is 0 or 1 : _janela.ControleConectado(porta);

    public void ApresentarQuadro(
        ushort[] vram, int x, int y, int largura, int altura, bool cor24Bits, bool exibicaoLigada) =>
        _janela.ApresentarQuadro(vram, x, y, largura, altura, cor24Bits, exibicaoLigada);

    public void ApresentarQuadroAltaResolucao(ushort[] vram, int larguraVram, int alturaVram,
        int x, int y, int largura, int altura, bool exibicaoLigada)
    {
        if (_janela is IJanelaAltaResolucao alta)
            alta.ApresentarQuadroAltaResolucao(vram, larguraVram, alturaVram,
                x, y, largura, altura, exibicaoLigada);
    }

    public bool RenderizacaoModernaAtiva =>
        _janela is IJanelaRenderizacaoModerna moderna && moderna.RenderizacaoModernaAtiva;

    public void ApresentarQuadroRenderizacaoModerna(ushort[] vramNativa, ushort[] vramAlta,
        int larguraVramAlta, int alturaVramAlta, int x, int y, int largura, int altura,
        bool exibicaoLigada, IReadOnlyList<TrianguloRenderizacaoModerna> triangulos)
    {
        if (_janela is IJanelaRenderizacaoModerna moderna && moderna.RenderizacaoModernaAtiva)
            moderna.ApresentarQuadroRenderizacaoModerna(vramNativa, vramAlta,
                larguraVramAlta, alturaVramAlta, x, y, largura, altura, exibicaoLigada, triangulos);
        else
            ApresentarQuadroAltaResolucao(vramAlta, larguraVramAlta, alturaVramAlta,
                x, y, largura, altura, exibicaoLigada);
    }

    public ITexturaHdAmostravel? ObterTexturaHd(ushort[] vram, int texpage, int profundidade,
        int clutX, int clutY, bool tresD, LimitesUvHd? limites) => (_janela as IProvedorTexturasHd)?.ObterTexturaHd(
            vram, texpage, profundidade, clutX, clutY, tresD, limites);

    public ushort LerBotoes(int porta)
    {
        if (Sincronizadas != null)
            return Sincronizadas.Ler(porta);
        if (porta != 0)
            return _janela.LerBotoes(porta);
        return LerLocal();
    }

    /// <summary>O jogador deste PC: o roteiro, se houver, ou o controle da porta 0.</summary>
    private ushort LerLocal()
    {
        ushort botoes = _reprodutor?.Ler(Plataforma.Quadros) ?? _janela.LerBotoes(0);
        _gravador?.Registrar(Plataforma.Quadros, botoes);
        return botoes;
    }

    public void EnviarAudio(short[] amostras, int quadros) => _janela.EnviarAudio(amostras, quadros);

    public void Dispose() => _gravador?.Dispose();
}

public sealed class ReprodutorRoteiro
{
    private readonly (long Quadro, ushort Botoes)[] _entradas;
    private int _indice;
    private long _ultimoQuadro = -1;

    public ReprodutorRoteiro(string caminho)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(caminho);
        var entradas = new List<(long Quadro, ushort Botoes)>();
        int numeroLinha = 0;
        foreach (string linhaOriginal in File.ReadLines(caminho))
        {
            numeroLinha++;
            string linha = linhaOriginal;
            int inicioComentario = linha.IndexOf('#');
            if (inicioComentario >= 0)
                linha = linha[..inicioComentario];

            string[] campos = linha.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (campos.Length == 0)
                continue;
            if (campos.Length < 2 || (campos.Length > 2 && campos[2] != "<-"))
                throw new FormatException($"Linha {numeroLinha} inválida no roteiro: {linhaOriginal}");
            if (!long.TryParse(campos[0], NumberStyles.None, CultureInfo.InvariantCulture, out long quadro)
                || !ushort.TryParse(campos[1], NumberStyles.AllowHexSpecifier,
                    CultureInfo.InvariantCulture, out ushort botoes))
                throw new FormatException($"Linha {numeroLinha} inválida no roteiro: {linhaOriginal}");
            if (entradas.Count > 0 && quadro <= entradas[^1].Quadro)
                throw new FormatException($"Quadros fora de ordem na linha {numeroLinha} do roteiro.");

            entradas.Add((quadro, botoes));
        }

        if (entradas.Count == 0 || entradas[0].Quadro != 0)
            throw new FormatException("O roteiro deve começar no quadro 0.");
        _entradas = entradas.ToArray();
    }

    public void Reposicionar()
    {
        _indice = 0;
        _ultimoQuadro = 0;
    }

    public ushort Ler(long quadro)
    {
        if (quadro < _ultimoQuadro)
            throw new InvalidOperationException("O quadro do roteiro não pode retroceder.");
        _ultimoQuadro = quadro;
        while (_indice + 1 < _entradas.Length && _entradas[_indice + 1].Quadro <= quadro)
            _indice++;
        return _entradas[_indice].Botoes;
    }
}

public sealed class GravadorRoteiro : IDisposable
{
    private readonly StreamWriter _arquivo;
    private bool _registrado;
    private ushort _ultimosBotoes;

    public GravadorRoteiro(string caminho)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(caminho);
        string caminhoCompleto = Path.GetFullPath(caminho);
        string? pasta = Path.GetDirectoryName(caminhoCompleto);
        if (!string.IsNullOrEmpty(pasta))
            Directory.CreateDirectory(pasta);
        _arquivo = new StreamWriter(caminhoCompleto, false, new UTF8Encoding(false));
        _arquivo.AutoFlush = true;
    }

    public void Registrar(long quadro, ushort botoes)
    {
        if (quadro < 0)
            throw new ArgumentOutOfRangeException(nameof(quadro));
        if (_registrado && botoes == _ultimosBotoes)
            return;

        _arquivo.WriteLine(
            $"{quadro.ToString(CultureInfo.InvariantCulture)}\t{botoes.ToString("X4", CultureInfo.InvariantCulture)}");
        _registrado = true;
        _ultimosBotoes = botoes;
    }

    public void Dispose() => _arquivo.Dispose();
}
