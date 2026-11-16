namespace FF1.Psx;

public static partial class Gpu
{
    private static int _escalaInterna = 1;
    private static ushort[] _vramAlta = Array.Empty<ushort>();

    public static int EscalaInterna => _escalaInterna;
    public static ReadOnlySpan<ushort> VramAltaResolucao => _vramAlta;

    public static void ConfigurarEscalaInterna(int escala)
    {
        escala = Math.Clamp(escala, 1, 4);
        if (escala == _escalaInterna && (escala == 1 || _vramAlta.Length != 0)) return;
        _escalaInterna = escala;
        if (escala == 1) { _vramAlta = Array.Empty<ushort>(); return; }
        _vramAlta = new ushort[1024 * escala * 512 * escala];
        SincronizarRetanguloAlta(0, 0, 1024, 512);
    }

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
        double area = AreaReal(v0, v1, v2);
        if (Math.Abs(area) < double.Epsilon) return;
        if (area < 0) { (v1, v2) = (v2, v1); area = -area; }
        int s = _escalaInterna;
        int esquerda = Math.Max(Math.Max(Math.Min(v0.X, Math.Min(v1.X, v2.X)), AreaX1), 0) * s;
        int direita = Math.Min(Math.Min(Math.Max(v0.X, Math.Max(v1.X, v2.X)), AreaX2 + 1), 1024) * s - 1;
        int topo = Math.Max(Math.Max(Math.Min(v0.Y, Math.Min(v1.Y, v2.Y)), AreaY1), 0) * s;
        int baseLinha = Math.Min(Math.Min(Math.Max(v0.Y, Math.Max(v1.Y, v2.Y)), AreaY2 + 1), 512) * s - 1;
        if (esquerda > direita || topo > baseLinha) return;

        for (int hy = topo; hy <= baseLinha; hy++)
        for (int hx = esquerda; hx <= direita; hx++)
        {
            double px = (hx + 0.5) / s, py = (hy + 0.5) / s;
            double e0 = ArestaReal(v1, v2, px, py), e1 = ArestaReal(v2, v0, px, py), e2 = ArestaReal(v0, v1, px, py);
            if (!DentroReal(e0, v1, v2) || !DentroReal(e1, v2, v0) || !DentroReal(e2, v0, v1)) continue;
            double w0 = e0 / area, w1 = e1 / area, w2 = e2 / area;
            ushort pixel; bool texelSemi = false;
            if (texturizado)
            {
                int u = Interpolar(v0.U, v1.U, v2.U, w0, w1, w2) & 0xFF;
                int v = Interpolar(v0.V, v1.V, v2.V, w0, w1, w2) & 0xFF;
                ushort texel = LerTexel(u, v, uvClut); if (texel == 0) continue;
                texelSemi = (texel & 0x8000) != 0;
                if (crua) pixel = (ushort)(texel & 0x7FFF);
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
                int u = (u0 + hx / s - x) & 0xFF, v = (v0 + hy / s - y) & 0xFF;
                ushort texel = LerTexel(u, v, uvClut); if (texel == 0) continue;
                texelSemi = (texel & 0x8000) != 0;
                pixel = (comando & 1) != 0 ? (ushort)(texel & 0x7FFF) : Modular(texel, r, g, b);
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
        (double)(b.X - a.X) * (c.Y - a.Y) - (double)(b.Y - a.Y) * (c.X - a.X);
    private static double ArestaReal(VerticeGpu a, VerticeGpu b, double x, double y) =>
        (b.X - a.X) * (y - a.Y) - (b.Y - a.Y) * (x - a.X);
    private static bool DentroReal(double valor, VerticeGpu a, VerticeGpu b) =>
        valor > 0 || (Math.Abs(valor) < 1e-9 && BordaSuperiorEsquerda(a, b));
    private static ushort Cor15(int r, int g, int b) =>
        (ushort)(((b >> 3) << 10) | ((g >> 3) << 5) | (r >> 3));
}
