#nullable enable
using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using FF1.Psx;
using FF1.Runtime;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace FF1.App;

internal readonly record struct TexturaPs1Decodificada(string Hash, byte[] Rgba);

internal static class DecodificadorTexturaPs1
{
    public const int Largura = 256;
    public const int Altura = 256;

    public static TexturaPs1Decodificada Decodificar(
        ushort[] vram, int texpage, int profundidade, int clutX, int clutY)
    {
        ArgumentNullException.ThrowIfNull(vram);
        if (vram.Length != 1024 * 512) throw new ArgumentException("VRAM PS1 inválida.", nameof(vram));
        if (profundidade is < 0 or > 2) throw new ArgumentOutOfRangeException(nameof(profundidade));

        var rgba = new byte[Largura * Altura * 4];
        int baseX = (texpage & 0xF) * 64;
        int baseY = ((texpage >> 4) & 1) * 256;
        for (int v = 0; v < Altura; v++)
        for (int u = 0; u < Largura; u++)
        {
            ushort texel;
            if (profundidade == 0)
            {
                ushort palavra = vram[((baseY + v) & 511) * 1024 + ((baseX + u / 4) & 1023)];
                int indice = (palavra >> ((u & 3) * 4)) & 0xF;
                texel = vram[(clutY & 511) * 1024 + ((clutX + indice) & 1023)];
            }
            else if (profundidade == 1)
            {
                ushort palavra = vram[((baseY + v) & 511) * 1024 + ((baseX + u / 2) & 1023)];
                int indice = (palavra >> ((u & 1) * 8)) & 0xFF;
                texel = vram[(clutY & 511) * 1024 + ((clutX + indice) & 1023)];
            }
            else
            {
                texel = vram[((baseY + v) & 511) * 1024 + ((baseX + u) & 1023)];
            }

            int p = (v * Largura + u) * 4;
            rgba[p] = (byte)((texel & 0x1F) << 3);
            rgba[p + 1] = (byte)(((texel >> 5) & 0x1F) << 3);
            rgba[p + 2] = (byte)(((texel >> 10) & 0x1F) << 3);
            rgba[p + 3] = (byte)((texel & 0x7FFF) == 0 ? 0 : 255);
        }

        string hash = Convert.ToHexString(SHA256.HashData(rgba)).ToLowerInvariant();
        return new TexturaPs1Decodificada(hash, rgba);
    }
}

internal sealed class CatalogoTexturasHd : IDisposable
{
    private readonly record struct Chave(int Texpage, int Profundidade, int ClutX, int ClutY);

    private readonly bool _substituir;
    private readonly string _pastaSubstituicoes;
    private readonly string? _pastaCatalogo;
    private readonly Dictionary<Chave, TexturaPs1Decodificada> _decodificadas = new();
    private readonly Dictionary<string, Texture2D> _texturas = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, TexturaHdCpu> _texturasCpu = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _ausentes = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _catalogadas = new(StringComparer.OrdinalIgnoreCase);
    private long _revisao = -1;

    public CatalogoTexturasHd(ConfiguracaoVideo video, string? pastaCatalogo)
    {
        _substituir = video.TexturasHd;
        _pastaSubstituicoes = Path.GetFullPath(video.PastaTexturasHd);
        _pastaCatalogo = string.IsNullOrWhiteSpace(pastaCatalogo) ? null : Path.GetFullPath(pastaCatalogo);
        if (_substituir) Directory.CreateDirectory(_pastaSubstituicoes);
        if (_pastaCatalogo != null)
        {
            Directory.CreateDirectory(Path.Combine(_pastaCatalogo, "originais"));
            string indice = Path.Combine(_pastaCatalogo, "catalogo.tsv");
            if (!File.Exists(indice))
                File.WriteAllText(indice, "hash\tcontexto\ttexpage\tprofundidade\tclut_x\tclut_y\tprimeiro_quadro\n", Encoding.UTF8);
        }
    }

    public Texture2D? Obter(TrianguloRenderizacaoModerna triangulo, ushort[] vram)
    {
        if (!triangulo.Texturizado || triangulo.ProfundidadeTextura > 2) return null;
        TexturaPs1Decodificada textura = ObterDecodificada(vram, triangulo.Texpage,
            triangulo.ProfundidadeTextura, triangulo.ClutX, triangulo.ClutY, triangulo.TresD);

        if (!_substituir) return null;
        string chaveContexto = textura.Hash + (triangulo.TresD ? ".3d" : ".2d");
        if (_texturas.TryGetValue(chaveContexto, out Texture2D carregada)) return carregada;
        string? caminho = EncontrarSubstituicao(textura.Hash, triangulo.TresD);
        if (caminho == null) return null;

        Texture2D nova = LoadTexture(caminho);
        if (!IsTextureValid(nova))
        {
            Log.AvisoUmaVez("textura-hd-invalida-" + textura.Hash,
                $"Textura HD inválida: {caminho}");
            _ausentes.Add(textura.Hash);
            return null;
        }
        SetTextureFilter(nova, TextureFilter.Bilinear);
        _texturas.Add(chaveContexto, nova);
        Log.Info($"Textura HD carregada: {textura.Hash} ({nova.Width}x{nova.Height})");
        return nova;
    }

    /// <summary>T12.10: substituta HD (Texture2D) para o renderizador GPU, pela página e CLUT do triângulo.</summary>
    public Texture2D? ObterTexturaGpu(ushort[] vram, int texpage, int clut, bool tresD)
    {
        int profundidade = (texpage >> 7) & 3;
        if (profundidade > 2) return null;
        TexturaPs1Decodificada textura = ObterDecodificada(vram, texpage & 0x1FF, profundidade,
            (clut & 0x3F) * 16, (clut >> 6) & 0x1FF, tresD);
        if (!_substituir) return null;
        string chaveContexto = textura.Hash + (tresD ? ".3d" : ".2d");
        if (_texturas.TryGetValue(chaveContexto, out Texture2D carregada)) return carregada;
        string? caminho = EncontrarSubstituicao(textura.Hash, tresD);
        if (caminho == null) return null;
        Texture2D nova = LoadTexture(caminho);
        if (!IsTextureValid(nova))
        {
            Log.AvisoUmaVez("textura-hd-invalida-" + textura.Hash, $"Textura HD inválida: {caminho}");
            _ausentes.Add(textura.Hash);
            return null;
        }
        SetTextureFilter(nova, TextureFilter.Point); // o shader lê por texelFetch, como a CPU (vizinho mais próximo)
        _texturas.Add(chaveContexto, nova);
        Log.Info($"Textura HD carregada na placa de vídeo: {textura.Hash} ({nova.Width}x{nova.Height})");
        return nova;
    }

    public ITexturaHdAmostravel? ObterAmostravel(ushort[] vram, int texpage, int profundidade,
        int clutX, int clutY, bool tresD)
    {
        if (profundidade is < 0 or > 2) return null;
        TexturaPs1Decodificada textura = ObterDecodificada(vram, texpage, profundidade, clutX, clutY, tresD);
        if (!_substituir) return null;
        string chaveContexto = textura.Hash + (tresD ? ".3d" : ".2d");
        if (_texturasCpu.TryGetValue(chaveContexto, out TexturaHdCpu? carregada)) return carregada;
        string? caminho = EncontrarSubstituicao(textura.Hash, tresD);
        if (caminho == null) return null;

        Image imagem = LoadImage(caminho);
        if (!IsImageValid(imagem))
        {
            _ausentes.Add(textura.Hash);
            return null;
        }
        try
        {
            var pixels = new Color[imagem.Width * imagem.Height];
            unsafe
            {
                Color* cores = LoadImageColors(imagem);
                if (cores == null) return null;
                try
                {
                    for (int i = 0; i < pixels.Length; i++) pixels[i] = cores[i];
                }
                finally { UnloadImageColors(cores); }
            }
            var nova = new TexturaHdCpu(imagem.Width, imagem.Height, pixels);
            _texturasCpu.Add(chaveContexto, nova);
            Log.Info($"Textura HD carregada para rasterização: {textura.Hash} ({imagem.Width}x{imagem.Height})");
            return nova;
        }
        finally { UnloadImage(imagem); }
    }

    private TexturaPs1Decodificada ObterDecodificada(ushort[] vram, int texpage, int profundidade,
        int clutX, int clutY, bool tresD)
    {
        if (_revisao != Gpu.RevisaoTransferenciasVram)
        {
            _revisao = Gpu.RevisaoTransferenciasVram;
            _decodificadas.Clear();
        }

        var chave = new Chave(texpage, profundidade, clutX, clutY);
        if (!_decodificadas.TryGetValue(chave, out TexturaPs1Decodificada textura))
        {
            textura = DecodificadorTexturaPs1.Decodificar(vram, chave.Texpage,
                chave.Profundidade, chave.ClutX, chave.ClutY);
            _decodificadas.Add(chave, textura);
            ExportarSeNecessario(chave, textura);
        }
        RegistrarContexto(chave, textura, tresD);
        return textura;
    }

    private string? EncontrarSubstituicao(string hash, bool tresD)
    {
        string contexto = tresD ? "3d" : "2d";
        string chave = hash + "." + contexto;
        if (_ausentes.Contains(chave)) return null;
        string? caminho = EncontrarSubstituicao(_pastaSubstituicoes, hash, tresD);
        if (caminho != null) return caminho;
        _ausentes.Add(chave);
        return null;
    }

    internal static string? EncontrarSubstituicao(string pasta, string hash, bool tresD)
    {
        string contexto = tresD ? "3d" : "2d";
        string caminho = Path.Combine(pasta, hash + "." + contexto + ".png");
        if (File.Exists(caminho)) return caminho;
        // Compatibilidade com os pacotes da T12.10, que substituíam a página em qualquer contexto.
        caminho = Path.Combine(pasta, hash + ".png");
        return File.Exists(caminho) ? caminho : null;
    }

    private void ExportarSeNecessario(Chave chave, TexturaPs1Decodificada textura)
    {
        if (_pastaCatalogo == null) return;
        // A página original é exportada uma vez; o uso 2D/3D é registrado quando a primitiva é consultada.
        string png = Path.Combine(_pastaCatalogo, "originais", textura.Hash + ".png");
        if (!File.Exists(png))
            PngRgba.Salvar(png, DecodificadorTexturaPs1.Largura,
                DecodificadorTexturaPs1.Altura, textura.Rgba);
    }

    private void RegistrarContexto(Chave chave, TexturaPs1Decodificada textura, bool tresD)
    {
        if (_pastaCatalogo == null) return;
        string contexto = tresD ? "3d" : "2d";
        if (!_catalogadas.Add(textura.Hash + "." + contexto)) return;
        string linha = string.Join('\t', textura.Hash, contexto, chave.Texpage, chave.Profundidade,
            chave.ClutX, chave.ClutY, Plataforma.Quadros) + "\n";
        File.AppendAllText(Path.Combine(_pastaCatalogo, "catalogo.tsv"), linha, Encoding.UTF8);
    }

    public void Dispose()
    {
        foreach (Texture2D textura in _texturas.Values) UnloadTexture(textura);
        _texturas.Clear();
        _texturasCpu.Clear();
    }

    private sealed class TexturaHdCpu(int largura, int altura, Color[] pixels) : ITexturaHdAmostravel
    {
        public bool Amostrar(double u, double v, out AmostraTexturaHd amostra)
        {
            u -= Math.Floor(u / 256.0) * 256.0;
            v -= Math.Floor(v / 256.0) * 256.0;
            int x = Math.Clamp((int)(u * largura / 256.0), 0, largura - 1);
            int y = Math.Clamp((int)(v * altura / 256.0), 0, altura - 1);
            Color cor = pixels[y * largura + x];
            amostra = new AmostraTexturaHd(cor.R, cor.G, cor.B, cor.A);
            return amostra.A != 0;
        }
    }
}

internal static class PngRgba
{
    private static readonly byte[] Assinatura = { 137, 80, 78, 71, 13, 10, 26, 10 };

    public static void Salvar(string caminho, int largura, int altura, byte[] rgba)
    {
        if (rgba.Length != largura * altura * 4) throw new ArgumentException("Pixels RGBA inválidos.", nameof(rgba));
        using var arquivo = File.Create(caminho);
        arquivo.Write(Assinatura);
        var ihdr = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(ihdr.AsSpan(0, 4), largura);
        BinaryPrimitives.WriteInt32BigEndian(ihdr.AsSpan(4, 4), altura);
        ihdr[8] = 8; ihdr[9] = 6;
        EscreverChunk(arquivo, "IHDR", ihdr);

        using var bruto = new MemoryStream();
        for (int y = 0; y < altura; y++)
        {
            bruto.WriteByte(0);
            bruto.Write(rgba, y * largura * 4, largura * 4);
        }
        using var comprimido = new MemoryStream();
        // Catálogo é gerado durante o jogo; prioriza velocidade. O PNG continua sem perdas.
        using (var zlib = new ZLibStream(comprimido, CompressionLevel.Fastest, true))
            zlib.Write(bruto.GetBuffer().AsSpan(0, (int)bruto.Length));
        EscreverChunk(arquivo, "IDAT", comprimido.ToArray());
        EscreverChunk(arquivo, "IEND", Array.Empty<byte>());
    }

    private static void EscreverChunk(Stream destino, string tipo, byte[] dados)
    {
        Span<byte> numero = stackalloc byte[4];
        BinaryPrimitives.WriteInt32BigEndian(numero, dados.Length);
        destino.Write(numero);
        byte[] tipoBytes = Encoding.ASCII.GetBytes(tipo);
        destino.Write(tipoBytes);
        destino.Write(dados);
        uint crc = Crc32(tipoBytes, dados);
        BinaryPrimitives.WriteUInt32BigEndian(numero, crc);
        destino.Write(numero);
    }

    private static uint Crc32(byte[] tipo, byte[] dados)
    {
        uint crc = uint.MaxValue;
        foreach (byte valor in tipo) crc = Atualizar(crc, valor);
        foreach (byte valor in dados) crc = Atualizar(crc, valor);
        return ~crc;
    }

    private static uint Atualizar(uint crc, byte valor)
    {
        crc ^= valor;
        for (int i = 0; i < 8; i++) crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xEDB88320u : crc >> 1;
        return crc;
    }
}
