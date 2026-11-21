#nullable enable
// T12.6 — ligação da GPU emulada com o renderizador na GPU do PC (IRenderizadorGpu).
// A VRAM canônica é dividida em 16×8 blocos de 64×64; toda escrita marca os blocos alterados, e o
// renderizador reenvia à placa de vídeo só os blocos de que uma textura precisa.
namespace FF1.Psx;

public static partial class Gpu
{
    public const int LadoBloco = 64;
    public const int BlocosX = 1024 / LadoBloco;
    public const int BlocosY = 512 / LadoBloco;
    private static readonly bool[] _blocosAlterados = CriarBlocosAlterados();

    /// <summary>Blocos da VRAM canônica escritos desde o último envio à placa de vídeo.</summary>
    public static bool[] BlocosAlterados => _blocosAlterados;

    private static bool[] CriarBlocosAlterados()
    {
        var blocos = new bool[BlocosX * BlocosY];
        Array.Fill(blocos, true);
        return blocos;
    }

    internal static void MarcarAlterado(int x, int y, int largura, int altura)
    {
        if (largura <= 0 || altura <= 0) return;
        if (largura >= 1024 || altura >= 512) { Array.Fill(_blocosAlterados, true); return; }
        int bx0 = (x & 1023) / LadoBloco, by0 = (y & 511) / LadoBloco;
        int bx1 = ((x & 1023) + largura - 1) / LadoBloco, by1 = ((y & 511) + altura - 1) / LadoBloco;
        for (int by = by0; by <= by1; by++)
        for (int bx = bx0; bx <= bx1; bx++)
            _blocosAlterados[(by % BlocosY) * BlocosX + (bx % BlocosX)] = true;
    }

    internal static void MarcarTudoAlterado() => Array.Fill(_blocosAlterados, true);

    /// <summary>T12.8: preenchimento com cor já feito na canônica; a placa recebe a cor (ou a CPU copia).</summary>
    internal static void PreencherAlta(int x, int y, int largura, int altura, ushort cor)
    {
        if (Placa is { } placa)
        {
            MarcarAlterado(x, y, largura, altura);
            placa.GpuPreencher(Vram, x & 1023, y & 511, largura, altura, cor);
            return;
        }
        SincronizarRetanguloAlta(x, y, largura, altura);
    }
    public static void MarcarTudoAlteradoPublico() => MarcarTudoAlterado();

    /// <summary>O renderizador na GPU do PC está desenhando a VRAM ampliada (em vez da CPU).</summary>
    private static IRenderizadorGpu? Placa =>
        _escalaInterna > 1 && Plataforma.Janela is IRenderizadorGpu r && r.RenderizadorGpuAtivo ? r : null;

    private static void EnviarTrianguloPlaca(IRenderizadorGpu placa, VerticeGpu v0, VerticeGpu v1, VerticeGpu v2,
        bool texturizado, bool crua, bool semitransparente, uint uvClut)
    {
        bool perspectiva = GeometriaPrecisa.PerspectivaAtiva && v0.Z > 0 && v1.Z > 0 && v2.Z > 0;
        // T12.7: no widescreen o 3D já vem comprimido do GTE; o 2D (algum vértice que não saiu do GTE) é
        // comprimido aqui, exceto primitivas da largura da tela inteira (escurecimentos, fundos).
        float centro = CentroWidescreen(v0, v1, v2);
        var t = new TrianguloGpu(
            Converter(v0, perspectiva, centro), Converter(v1, perspectiva, centro), Converter(v2, perspectiva, centro),
            texturizado, crua, semitransparente, ModoSemitransparencia,
            Texpage, (int)(uvClut >> 16),
            JanelaMascaraX | (JanelaMascaraY << 5) | (JanelaDesvioX << 10) | (JanelaDesvioY << 15),
            AreaX1, AreaY1, AreaX2, AreaY2, v0.DoGte && v1.DoGte && v2.DoGte);
        placa.GpuDesenharTriangulo(t, Vram);
    }

    private static VerticeGpuPc Converter(VerticeGpu v, bool perspectiva, float centro) => new(
        float.IsNaN(centro) ? (float)v.XR : Comprimir((float)v.XR, centro), (float)v.YR, perspectiva ? (float)v.Z : 1f,
        (byte)v.R, (byte)v.G, (byte)v.B, v.U, v.V, v.Id);

    /// <summary>Largura da tela do PS1 (os dois framebuffers do jogo têm 320 de largura, FUN_8005748c).</summary>
    public const int LarguraTelaWidescreen = 320;

    /// <summary>NaN = não comprimir; senão, o centro do framebuffer em X para comprimir o 2D.</summary>
    private static float CentroWidescreen(VerticeGpu v0, VerticeGpu v1, VerticeGpu v2)
    {
        if (!CamadaPc.Widescreen || (v0.DoGte && v1.DoGte && v2.DoGte)) return float.NaN;
        int minimo = Math.Min(v0.X, Math.Min(v1.X, v2.X)), maximo = Math.Max(v0.X, Math.Max(v1.X, v2.X));
        if (maximo - minimo >= LarguraTelaWidescreen) return float.NaN;
        return OffsetX + LarguraTelaWidescreen / 2f;
    }

    internal static float Comprimir(float x, float centro) => centro + (x - centro) * (float)CamadaPc.FatorWidescreen;

    /// <summary>Retângulo GP0 na placa: dois triângulos com UV nas bordas (amostra no centro do pixel
    /// ampliado = u0 + (hx+0,5)/s − x, igual ao rasterizador ampliado em CPU).</summary>
    private static void EnviarRetanguloPlaca(IRenderizadorGpu placa, byte comando, uint cor, int x, int y, uint uvClut,
        int esquerda, int direita, int topo, int baseLinha, bool texturizado)
    {
        byte r = (byte)cor, g = (byte)(cor >> 8), b = (byte)(cor >> 16);
        float u0 = (uvClut & 0xFF) + esquerda - x, v0 = ((uvClut >> 8) & 0xFF) + topo - y;
        float u1 = u0 + direita - esquerda + 1, v1 = v0 + baseLinha - topo + 1;
        // T12.7: retângulos (sprites, HUD) são 2D; no widescreen são comprimidos, exceto os da tela inteira.
        float xe = esquerda, xd = direita + 1;
        if (CamadaPc.Widescreen && direita - esquerda + 1 < LarguraTelaWidescreen)
        {
            float centro = OffsetX + LarguraTelaWidescreen / 2f;
            xe = Comprimir(xe, centro);
            xd = Comprimir(xd, centro);
        }
        var a = new VerticeGpuPc(xe, topo, 1, r, g, b, u0, v0);
        var c = new VerticeGpuPc(xd, baseLinha + 1, 1, r, g, b, u1, v1);
        var b0 = new VerticeGpuPc(xd, topo, 1, r, g, b, u1, v0);
        var d = new VerticeGpuPc(xe, baseLinha + 1, 1, r, g, b, u0, v1);
        bool crua = (comando & 1) != 0, semi = (comando & 2) != 0;
        int clut = (int)(uvClut >> 16);
        int janela = JanelaMascaraX | (JanelaMascaraY << 5) | (JanelaDesvioX << 10) | (JanelaDesvioY << 15);
        placa.GpuDesenharTriangulo(new TrianguloGpu(a, b0, c, texturizado, crua, semi, ModoSemitransparencia,
            Texpage, clut, janela, AreaX1, AreaY1, AreaX2, AreaY2), Vram);
        placa.GpuDesenharTriangulo(new TrianguloGpu(a, c, d, texturizado, crua, semi, ModoSemitransparencia,
            Texpage, clut, janela, AreaX1, AreaY1, AreaX2, AreaY2), Vram);
    }
}
