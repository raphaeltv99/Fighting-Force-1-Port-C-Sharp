#nullable enable
namespace FF1.Psx;

public static partial class Gpu
{
    private static int _escalaInterna = 1;
    private static ushort[] _vramAlta = Array.Empty<ushort>();
    private static readonly List<TrianguloRenderizacaoModerna> _triangulosModernos = new(4096);

    public static int EscalaInterna => _escalaInterna;
    /// <summary>T12.9: até 8x com a placa de vídeo; o ampliado em CPU fica limitado a 4x pela configuração.</summary>
    public const int EscalaInternaMaxima = 8;
    public static ReadOnlySpan<ushort> VramAltaResolucao => _vramAlta;
    public static int TriangulosModernosPendentes => _triangulosModernos.Count;

    public static void ConfigurarEscalaInterna(int escala)
    {
        escala = Math.Clamp(escala, 1, EscalaInternaMaxima);
        if (escala == _escalaInterna && (escala == 1 || _vramAlta.Length != 0)) return;
        _triangulosModernos.Clear();
        _escalaInterna = escala;
        if (escala == 1) { _vramAlta = Array.Empty<ushort>(); return; }
        _vramAlta = new ushort[1024 * escala * 512 * escala];
        SincronizarRetanguloAlta(0, 0, 1024, 512);
    }

    private static void RegistrarTrianguloModerno(
        VerticeGpu v0, VerticeGpu v1, VerticeGpu v2,
        bool texturizado, bool crua, bool semitransparente, uint uvClut)
    {
        if (_escalaInterna == 1 || Plataforma.Janela is not IJanelaRenderizacaoModerna moderna
            || !moderna.RenderizacaoModernaAtiva)
            return;

        int clut = (int)(uvClut >> 16);
        _triangulosModernos.Add(new TrianguloRenderizacaoModerna(
            Converter(v0), Converter(v1), Converter(v2), texturizado, crua, semitransparente,
            Texpage, ProfundidadeTextura, ModoSemitransparencia,
            (clut & 0x3F) * 16, (clut >> 6) & 0x1FF,
            JanelaMascaraX, JanelaMascaraY, JanelaDesvioX, JanelaDesvioY,
            AreaX1, AreaY1, AreaX2, AreaY2, ForcarBitMascara, VerificarBitMascara,
            v0.DoGte && v1.DoGte && v2.DoGte));
    }

    private static VerticeRenderizacaoModerna Converter(VerticeGpu v) => new(
        v.X, v.Y, (byte)v.R, (byte)v.G, (byte)v.B, (byte)v.U, (byte)v.V);

    private static void RegistrarRetanguloModerno(byte comando, uint cor, int x, int y, uint uvClut,
        int esquerda, int direita, int topo, int baseLinha, bool texturizado)
    {
        if (_escalaInterna == 1) return;
        byte r = (byte)cor, g = (byte)(cor >> 8), b = (byte)(cor >> 16);
        int u0 = (int)(uvClut & 0xFF) + esquerda - x;
        int v0 = (int)((uvClut >> 8) & 0xFF) + topo - y;
        int u1 = u0 + direita - esquerda + 1;
        int v1 = v0 + baseLinha - topo + 1;
        var a = new VerticeGpu(esquerda, topo, r, g, b, u0 & 0xFF, v0 & 0xFF);
        var c = new VerticeGpu(direita + 1, baseLinha + 1, r, g, b, u1 & 0xFF, v1 & 0xFF);
        var b0 = new VerticeGpu(direita + 1, topo, r, g, b, u1 & 0xFF, v0 & 0xFF);
        var d = new VerticeGpu(esquerda, baseLinha + 1, r, g, b, u0 & 0xFF, v1 & 0xFF);
        bool crua = (comando & 1) != 0, semi = (comando & 2) != 0;
        RegistrarTrianguloModerno(a, b0, c, texturizado, crua, semi, uvClut);
        RegistrarTrianguloModerno(a, c, d, texturizado, crua, semi, uvClut);
    }

    private static void LimparTriangulosModernos() => _triangulosModernos.Clear();

    internal static void SincronizarPixelAlta(int x, int y, ushort pixel)
    {
        if (_escalaInterna == 1) return;
        int escala = _escalaInterna;
        int largura = 1024 * escala;
        int inicioX = (x & 1023) * escala;
        int inicioY = (y & 511) * escala;
        for (int dy = 0; dy < escala; dy++)
        {
            int linha = (inicioY + dy) * largura + inicioX;
            _vramAlta.AsSpan(linha, escala).Fill(pixel);
        }
    }

    internal static void SincronizarRetanguloAlta(int x, int y, int largura, int altura)
    {
        MarcarAlterado(x, y, largura, altura);
        if (Placa is { } placa) { placa.GpuSincronizarRegiao(Vram, x & 1023, y & 511, largura, altura); return; }
        if (_escalaInterna == 1) return;
        for (int dy = 0; dy < altura; dy++)
        for (int dx = 0; dx < largura; dx++)
        {
            int nx = (x + dx) & 1023, ny = (y + dy) & 511;
            SincronizarPixelAlta(nx, ny, Vram[ny * 1024 + nx]);
        }
    }

    private static void RasterizarTrianguloAlta(VerticeGpu v0, VerticeGpu v1, VerticeGpu v2,
        bool texturizado, bool crua, bool semitransparente, uint uvClut)
    {
        if (_escalaInterna == 1) return;
        ITexturaHdAmostravel? texturaHd = texturizado ? ObterTexturaHd(uvClut,
            v0.DoGte && v1.DoGte && v2.DoGte, JanelaMascaraX == 0 && JanelaMascaraY == 0
                ? LimitesUvHd.Triangulo(v0.U, v0.V, v1.U, v1.V, v2.U, v2.V) : null) : null;
        double area = AreaReal(v0, v1, v2);
        if (Math.Abs(area) < double.Epsilon) return;
        if (area < 0) { (v1, v2) = (v2, v1); area = -area; }
        int s = _escalaInterna;
        // Com geometria precisa (T12.1) as posições têm fração; sem ela XR/YR são os inteiros de sempre.
        int esquerda = (int)Math.Max(Math.Max(Math.Floor(Math.Min(v0.XR, Math.Min(v1.XR, v2.XR)) * s), AreaX1 * s), 0);
        int direita = (int)Math.Min(Math.Min(Math.Ceiling(Math.Max(v0.XR, Math.Max(v1.XR, v2.XR)) * s), (AreaX2 + 1) * s), 1024 * s) - 1;
        int topo = (int)Math.Max(Math.Max(Math.Floor(Math.Min(v0.YR, Math.Min(v1.YR, v2.YR)) * s), AreaY1 * s), 0);
        int baseLinha = (int)Math.Min(Math.Min(Math.Ceiling(Math.Max(v0.YR, Math.Max(v1.YR, v2.YR)) * s), (AreaY2 + 1) * s), 512 * s) - 1;
        if (esquerda > direita || topo > baseLinha) return;
        // T12.2: com os três vértices vindos do GTE (profundidade conhecida), UV e cor são interpolados com
        // correção de perspectiva (pesos divididos por SZ). Sem profundidade, a interpolação linear de sempre.
        bool perspectiva = GeometriaPrecisa.PerspectivaAtiva && v0.Z > 0 && v1.Z > 0 && v2.Z > 0;
        double iz0 = perspectiva ? 1.0 / v0.Z : 0, iz1 = perspectiva ? 1.0 / v1.Z : 0, iz2 = perspectiva ? 1.0 / v2.Z : 0;

        for (int hy = topo; hy <= baseLinha; hy++)
        for (int hx = esquerda; hx <= direita; hx++)
        {
            double px = (hx + 0.5) / s, py = (hy + 0.5) / s;
            double e0 = ArestaReal(v1, v2, px, py), e1 = ArestaReal(v2, v0, px, py), e2 = ArestaReal(v0, v1, px, py);
            if (!DentroReal(e0, v1, v2) || !DentroReal(e1, v2, v0) || !DentroReal(e2, v0, v1)) continue;
            double w0 = e0 / area, w1 = e1 / area, w2 = e2 / area;
            if (perspectiva)
            {
                double q0 = w0 * iz0, q1 = w1 * iz1, q2 = w2 * iz2, soma = q0 + q1 + q2;
                w0 = q0 / soma; w1 = q1 / soma; w2 = q2 / soma;
            }
            ushort pixel; bool texelSemi = false;
            if (texturizado)
            {
                double uReal = v0.U * w0 + v1.U * w1 + v2.U * w2;
                double vReal = v0.V * w0 + v1.V * w1 + v2.V * w2;
                int u = ((int)uReal) & 0xFF;
                int v = ((int)vReal) & 0xFF;
                ushort texel = LerTexel(u, v, uvClut); if (texel == 0) continue;
                texelSemi = (texel & 0x8000) != 0;
                if (texturaHd != null && texturaHd.Amostrar(uReal, vReal, out AmostraTexturaHd hd))
                {
                    ushort corHd = CorAmostraHd(texel, hd, texturaHd.Detalhe);
                    if (crua) pixel = corHd;
                    else pixel = Modular(corHd,
                        Interpolar(v0.R, v1.R, v2.R, w0, w1, w2),
                        Interpolar(v0.G, v1.G, v2.G, w0, w1, w2),
                        Interpolar(v0.B, v1.B, v2.B, w0, w1, w2));
                }
                else if (texturaHd != null) continue;
                else if (crua) pixel = (ushort)(texel & 0x7FFF);
                else pixel = Modular(texel,
                        Interpolar(v0.R, v1.R, v2.R, w0, w1, w2),
                        Interpolar(v0.G, v1.G, v2.G, w0, w1, w2),
                        Interpolar(v0.B, v1.B, v2.B, w0, w1, w2));
            }
            else pixel = Cor15(
                Interpolar(v0.R, v1.R, v2.R, w0, w1, w2),
                Interpolar(v0.G, v1.G, v2.G, w0, w1, w2),
                Interpolar(v0.B, v1.B, v2.B, w0, w1, w2));
            EscreverPixelAlta(hx, hy, pixel, semitransparente, texturizado, texelSemi);
        }
    }

    private static void RasterizarRetanguloAlta(byte comando, uint cor, int x, int y, uint uvClut,
        int esquerda, int direita, int topo, int baseLinha, bool texturizado)
    {
        if (_escalaInterna == 1) return;
        ITexturaHdAmostravel? texturaHd = texturizado ? ObterTexturaHd(uvClut, false) : null;
        int s = _escalaInterna;
        int r = (int)(cor & 0xFF), g = (int)((cor >> 8) & 0xFF), b = (int)((cor >> 16) & 0xFF);
        ushort solida = Cor15(r, g, b);
        int u0 = (int)(uvClut & 0xFF), v0 = (int)((uvClut >> 8) & 0xFF);
        for (int hy = topo * s; hy < (baseLinha + 1) * s; hy++)
        for (int hx = esquerda * s; hx < (direita + 1) * s; hx++)
        {
            ushort pixel = solida; bool texelSemi = false;
            if (texturizado)
            {
                double uReal = u0 + (hx + 0.5) / s - x;
                double vReal = v0 + (hy + 0.5) / s - y;
                int u = ((int)uReal) & 0xFF, v = ((int)vReal) & 0xFF;
                ushort texel = LerTexel(u, v, uvClut); if (texel == 0) continue;
                texelSemi = (texel & 0x8000) != 0;
                if (texturaHd != null && texturaHd.Amostrar(uReal, vReal, out AmostraTexturaHd hd))
                {
                    ushort corHd = CorAmostraHd(texel, hd, texturaHd.Detalhe);
                    pixel = (comando & 1) != 0 ? corHd : Modular(corHd, r, g, b);
                }
                else if (texturaHd != null) continue;
                else pixel = (comando & 1) != 0 ? (ushort)(texel & 0x7FFF) : Modular(texel, r, g, b);
            }
            EscreverPixelAlta(hx, hy, pixel, (comando & 2) != 0, texturizado, texelSemi);
        }
    }

    private static void EscreverPixelAlta(int x, int y, ushort pixel, bool semitransparente, bool texturizado, bool texelSemi)
    {
        int largura = 1024 * _escalaInterna;
        int indice = (y % (512 * _escalaInterna)) * largura + (x % largura);
        ushort destino = _vramAlta[indice];
        if (VerificarBitMascara && (destino & 0x8000) != 0) return;
        if (semitransparente && (!texturizado || texelSemi)) pixel = Misturar(destino, pixel);
        if (ForcarBitMascara) pixel |= 0x8000;
        _vramAlta[indice] = pixel;
    }

    private static double AreaReal(VerticeGpu a, VerticeGpu b, VerticeGpu c) =>
        (b.XR - a.XR) * (c.YR - a.YR) - (b.YR - a.YR) * (c.XR - a.XR);
    private static double ArestaReal(VerticeGpu a, VerticeGpu b, double x, double y) =>
        (b.XR - a.XR) * (y - a.YR) - (b.YR - a.YR) * (x - a.XR);
    private static bool DentroReal(double valor, VerticeGpu a, VerticeGpu b) =>
        valor > 0 || (Math.Abs(valor) < 1e-9 && BordaSuperiorEsquerda(a, b));
    private static ushort Cor15(int r, int g, int b) =>
        (ushort)(((b >> 3) << 10) | ((g >> 3) << 5) | (r >> 3));

    private static ushort CorAmostraHd(ushort texel, AmostraTexturaHd hd, bool detalhe)
    {
        if (!detalhe) return Cor15(hd.R, hd.G, hd.B);
        int alfa = hd.A;
        int Canal(int original, int novo) => (original * (255 - alfa) + (novo >> 3) * alfa + 127) / 255;
        return (ushort)(Canal(texel & 31, hd.R) | (Canal((texel >> 5) & 31, hd.G) << 5)
            | (Canal((texel >> 10) & 31, hd.B) << 10));
    }

    private static ITexturaHdAmostravel? ObterTexturaHd(uint uvClut, bool tresD, LimitesUvHd? limites = null)
    {
        if (Plataforma.Janela is not IProvedorTexturasHd provedor) return null;
        int clut = (int)(uvClut >> 16);
        return provedor.ObterTexturaHd(Vram, Texpage, ProfundidadeTextura,
            (clut & 0x3F) * 16, (clut >> 6) & 0x1FF, tresD, limites);
    }
}
