#nullable enable
// Ponte entre a plataforma (FF1.Psx) e o programa (FF1.App): janela, entrada, áudio, tempo.
namespace FF1.Psx;

public sealed class JanelaFechadaException : Exception;

public interface IJanela
{
    /// <summary>true quando o usuário fechou a janela.</summary>
    bool DeveFechar { get; }
    /// <summary>Processa eventos do sistema (teclado, fechar janela). Chamado uma vez por quadro.</summary>
    void ProcessarEventos();
    /// <summary>Informa se há uma fonte de entrada conectada à porta.</summary>
    bool ControleConectado(int porta);
    /// <summary>Mostra a área da VRAM indicada. vram tem 1024*512 pixels de 16 bits.</summary>
    void ApresentarQuadro(ushort[] vram, int x, int y, int largura, int altura, bool cor24Bits, bool exibicaoLigada);
    /// <summary>Botões do controle 'porta' (0 ou 1) no formato PS1, 1 = pressionado (bit 0 SELECT ... bit 15 QUADRADO).</summary>
    ushort LerBotoes(int porta);
    /// <summary>Envia áudio estéreo 44100 Hz: 'quadros' pares (esquerda, direita).</summary>
    void EnviarAudio(short[] amostras, int quadros);
}

/// <summary>Extensão opcional para apresentar o framebuffer rasterizado acima da resolução nativa.</summary>
public interface IJanelaAltaResolucao
{
    void ApresentarQuadroAltaResolucao(ushort[] vram, int larguraVram, int alturaVram,
        int x, int y, int largura, int altura, bool exibicaoLigada);
}

/// <summary>Extensão opcional que recompõe primitivas GP0 na GPU do computador.</summary>
public interface IJanelaRenderizacaoModerna
{
    bool RenderizacaoModernaAtiva { get; }
    void ApresentarQuadroRenderizacaoModerna(
        ushort[] vramNativa, ushort[] vramAlta, int larguraVramAlta, int alturaVramAlta,
        int x, int y, int largura, int altura, bool exibicaoLigada,
        IReadOnlyList<TrianguloRenderizacaoModerna> triangulos);
}

public readonly record struct AmostraTexturaHd(byte R, byte G, byte B, byte A);

public interface ITexturaHdAmostravel
{
    bool Detalhe => false;
    bool Amostrar(double u, double v, out AmostraTexturaHd amostra);
}

/// <summary>Fonte opcional de texturas externas usada somente pela VRAM ampliada.</summary>
public interface IProvedorTexturasHd
{
    ITexturaHdAmostravel? ObterTexturaHd(ushort[] vram, int texpage, int profundidade,
        int clutX, int clutY, bool tresD, LimitesUvHd? limites);
}

/// <summary>Limites inclusivos dos vértices UV de uma primitiva sem janela de textura.</summary>
public readonly record struct LimitesUvHd(float U0, float V0, float U1, float V1)
{
    public static LimitesUvHd Triangulo(float u0, float v0, float u1, float v1, float u2, float v2) => new(
        Math.Min(u0, Math.Min(u1, u2)), Math.Min(v0, Math.Min(v1, v2)),
        Math.Max(u0, Math.Max(u1, u2)), Math.Max(v0, Math.Max(v1, v2)));
}

/// <summary>Implementação sem janela (testes e verificação em lote).</summary>
public sealed class JanelaNula : IJanela
{
    public bool DeveFechar => false;
    public void ProcessarEventos() { }
    public bool ControleConectado(int porta) => porta == 0;
    public void ApresentarQuadro(ushort[] vram, int x, int y, int largura, int altura, bool cor24Bits, bool exibicaoLigada) { }
    public ushort LerBotoes(int porta) => Roteiro?.Invoke(porta) ?? 0;
    public void EnviarAudio(short[] amostras, int quadros) { }
    /// <summary>Entrada simulada (fase 8, arquivo de roteiro).</summary>
    public Func<int, ushort>? Roteiro;
}

public static class Plataforma
{
    public static IJanela Janela = new JanelaNula();
    /// <summary>Se true, não espera 1/60 s entre quadros (verificação em lote).</summary>
    public static bool VelocidadeMaxima;
    /// <summary>Quantos quadros (VBlanks) já passaram.</summary>
    public static long Quadros;
    public static Action? AoCompletarQuadro;
    /// <summary>Relógio virtual em ciclos de CPU (33,8688 MHz). Avança 564480 por quadro.
    /// Usado pelos contadores (RCnt) — determinístico, igual em toda execução.</summary>
    public static long Ciclos => RelogioPorQuadro
        ? Quadros * 564480L
        : Quadros * 564480L + Runtime.Mips.InstrucoesNoQuadro;
    /// <summary>T8.9 (--relogio-por-quadro): o relógio não depende do número de instruções MIPS,
    /// para que as execuções com e sem C# do jogo vejam os mesmos tempos.</summary>
    public static bool RelogioPorQuadro;
}

/// <summary>Vértice já em coordenadas da VRAM 1x (com fração, se houver geometria precisa).
/// W = profundidade para correção de perspectiva (1 = interpolação linear, como no PS1).</summary>
public readonly record struct VerticeGpuPc(float X, float Y, float W, byte R, byte G, byte B, float U, float V, ulong Id = 0);

/// <summary>T12.6: triângulo GP0 com o estado vigente, para o renderizador na GPU do PC.</summary>
public readonly record struct TrianguloGpu(
    VerticeGpuPc V0, VerticeGpuPc V1, VerticeGpuPc V2,
    bool Texturizado, bool Crua, bool Semitransparente, int ModoSemitransparencia,
    int Texpage, int Clut, int JanelaTextura,
    int AreaX1, int AreaY1, int AreaX2, int AreaY2,
    bool TresD = false);

/// <summary>
/// T12.6: renderizador da VRAM ampliada na GPU do PC. A VRAM canônica (1024×512, CPU) continua sendo a do
/// jogo; a GPU desenha a cópia ampliada, amostrando texturas da canônica (como o rasterizador ampliado em CPU).
/// </summary>
public interface IRenderizadorGpu
{
    bool RenderizadorGpuAtivo { get; }
    /// <summary>Copia uma região da VRAM canônica para a ampliada (envio CPU→VRAM, preenchimento, cópia,
    /// linhas e primitivas com bit de máscara).</summary>
    void GpuSincronizarRegiao(ushort[] vram, int x, int y, int largura, int altura);
    void GpuDesenharTriangulo(in TrianguloGpu triangulo, ushort[] vram);
    /// <summary>T12.8: preenchimento com cor (limpeza do fundo, ClearImage/GP0 0x02). Padrão: cópia da canônica.</summary>
    void GpuPreencher(ushort[] vram, int x, int y, int largura, int altura, ushort cor) =>
        GpuSincronizarRegiao(vram, x, y, largura, altura);
    /// <summary>Mostra a área de exibição (coordenadas da VRAM 1x).</summary>
    void GpuApresentar(int x, int y, int largura, int altura, bool exibicaoLigada);
}
