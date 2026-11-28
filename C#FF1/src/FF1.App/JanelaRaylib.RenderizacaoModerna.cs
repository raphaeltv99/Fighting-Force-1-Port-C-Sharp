#nullable enable
using FF1.Psx;
using Raylib_cs;
using static Raylib_cs.Raylib;
using Vector2 = System.Numerics.Vector2;

namespace FF1.App;

public sealed partial class JanelaRaylib
{
    private Texture2D _texturaVramNativa;
    private Shader _shaderPs1;
    private Color[]? _pixelsVramNativa;
    private int _locVram;
    private int _locTexturizado;
    private int _locCrua;
    private int _locTexpage;
    private int _locProfundidade;
    private int _locClut;
    private int _locJanela;
    private int _locTexturaHd;
    private int _locUsarHd;
    private int _origemModernaX;
    private int _origemModernaY;
    private CatalogoTexturasHd? _catalogoTexturas;

    public bool RenderizacaoModernaAtiva => _video.RenderizadorModerno
        && _video.EscalaInterna is 2 or 3 && _pixelsVramNativa != null;

    /// <summary>TEXTURAS HD ligada e com algum arquivo na pasta de substituições.</summary>
    internal static bool PacoteHdInstalado(ConfiguracaoVideo video) =>
        video.TexturasHd && Directory.Exists(video.PastaTexturasHd)
        && Directory.EnumerateFiles(video.PastaTexturasHd, "*", SearchOption.AllDirectories).Any();

    private void InicializarRenderizacaoModerna(string? pastaCatalogoTexturas)
    {
        if (_video.RenderizadorModerno && _video.EscalaInterna > 1 && pastaCatalogoTexturas != null)
        {
            _catalogoTexturas = new CatalogoTexturasHd(_video, pastaCatalogoTexturas);
            return;
        }
        // T12.6: este caminho antigo (recomposição + catálogo) fica só para as texturas HD; o desenho normal na
        // placa de vídeo é o de JanelaRaylib.Gpu.cs.
        // T12.10: as texturas HD agora vão pela placa de vídeo (ou pela CPU); este caminho fica só para o modo
        // de catálogo (--catalogar-texturas).
        if (!_video.RenderizadorModerno || _video.EscalaInterna is not (2 or 3) || pastaCatalogoTexturas == null) return;

        _pixelsVramNativa = new Color[1024 * 512];
        Image imagemVram = GenImageColor(1024, 512, Color.Black);
        _texturaVramNativa = LoadTextureFromImage(imagemVram);
        UnloadImage(imagemVram);
        SetTextureFilter(_texturaVramNativa, TextureFilter.Point);

        _shaderPs1 = LoadShaderFromMemory(null, FragmentoPs1Moderno);
        if (!IsShaderValid(_shaderPs1))
            throw new InvalidOperationException("Não foi possível inicializar o renderizador moderno da GPU.");

        _locVram = GetShaderLocation(_shaderPs1, "vram");
        _locTexturizado = GetShaderLocation(_shaderPs1, "texturizado");
        _locCrua = GetShaderLocation(_shaderPs1, "crua");
        _locTexpage = GetShaderLocation(_shaderPs1, "texpage");
        _locProfundidade = GetShaderLocation(_shaderPs1, "profundidade");
        _locClut = GetShaderLocation(_shaderPs1, "clut");
        _locJanela = GetShaderLocation(_shaderPs1, "janelaTextura");
        _locTexturaHd = GetShaderLocation(_shaderPs1, "texturaHd");
        _locUsarHd = GetShaderLocation(_shaderPs1, "usarHd");
        if (_video.TexturasHd || pastaCatalogoTexturas != null)
            _catalogoTexturas = new CatalogoTexturasHd(_video, pastaCatalogoTexturas);
    }

    public void ApresentarQuadroRenderizacaoModerna(
        ushort[] vramNativa, ushort[] vramAlta, int larguraVramAlta, int alturaVramAlta,
        int x, int y, int largura, int altura, bool exibicaoLigada,
        IReadOnlyList<TrianguloRenderizacaoModerna> triangulos)
    {
        ArgumentNullException.ThrowIfNull(vramNativa);
        ArgumentNullException.ThrowIfNull(vramAlta);
        ArgumentNullException.ThrowIfNull(triangulos);
        if (!RenderizacaoModernaAtiva)
        {
            ApresentarQuadroAltaResolucao(vramAlta, larguraVramAlta, alturaVramAlta,
                x, y, largura, altura, exibicaoLigada);
            return;
        }

        int larguraVisivel = Math.Clamp(largura, 0, _larguraTextura);
        int alturaVisivel = Math.Clamp(altura, 0, _alturaTextura);
        _origemModernaX = x;
        _origemModernaY = y;
        CopiarAltaParaTextura(vramAlta, larguraVramAlta, alturaVramAlta,
            x, y, larguraVisivel, alturaVisivel);
        UpdateTexture(_textura, _pixels);

        BeginDrawing();
        ClearBackground(Color.Black);
        if (exibicaoLigada && larguraVisivel > 0 && alturaVisivel > 0)
        {
            Rectangle destino = ApresentacaoVideo.CalcularDestino(GetScreenWidth(), GetScreenHeight(), _video);
            var fonte = new Rectangle(0, 0, larguraVisivel, alturaVisivel);
            IniciarFiltroSaida(fonte);
            DrawTexturePro(_textura, fonte,
                destino, Vector2.Zero, 0, Color.White);
            EncerrarFiltroSaida();

        }
        DesenharMensagem();
        EndDrawing();
    }

    private void DesenharTriangulosModernos(IReadOnlyList<TrianguloRenderizacaoModerna> triangulos,
        ushort[] vramNativa, Rectangle destino, int larguraVisivel, int alturaVisivel)
    {
        if (_catalogoTexturas != null)
        {
            // O catálogo inclui também primitivas semitransparentes/de máscara que permanecem no
            // fallback fiel; elas ainda podem ser úteis para criar um pacote HD futuro.
            foreach (TrianguloRenderizacaoModerna t in triangulos)
                if (t.Texturizado) _ = _catalogoTexturas.Obter(t, vramNativa);
        }
        // A sobreposição parcial de comandos não é segura em telas que preservam primitivas de quadros
        // anteriores. As substituições HD são aplicadas no rasterizador ampliado, na ordem GP0 original.
    }

    public ITexturaHdAmostravel? ObterTexturaHd(ushort[] vram, int texpage, int profundidade,
        int clutX, int clutY, bool tresD, LimitesUvHd? limites) => _catalogoTexturas?.ObterAmostravel(
            vram, texpage, profundidade, clutX, clutY, tresD, limites);

    private Rectangle CalcularRecorte(TrianguloRenderizacaoModerna t, Rectangle destino,
        int larguraVisivel, int alturaVisivel)
    {
        int s = _video.EscalaInterna;
        float x1 = Math.Clamp((t.AreaX1 * s - _origemModernaX), 0, larguraVisivel);
        float y1 = Math.Clamp((t.AreaY1 * s - _origemModernaY), 0, alturaVisivel);
        float x2 = Math.Clamp(((t.AreaX2 + 1) * s - _origemModernaX), 0, larguraVisivel);
        float y2 = Math.Clamp(((t.AreaY2 + 1) * s - _origemModernaY), 0, alturaVisivel);
        return new Rectangle(
            destino.X + x1 * destino.Width / larguraVisivel,
            destino.Y + y1 * destino.Height / alturaVisivel,
            Math.Max(0, (x2 - x1) * destino.Width / larguraVisivel),
            Math.Max(0, (y2 - y1) * destino.Height / alturaVisivel));
    }

    private void CopiarAltaParaTextura(ushort[] vram, int larguraVram, int alturaVram,
        int x, int y, int largura, int altura)
    {
        Array.Fill(_pixels, Color.Black);
        for (int linha = 0; linha < altura; linha++)
        for (int coluna = 0; coluna < largura; coluna++)
        {
            int origem = ((y + linha) % alturaVram) * larguraVram + ((x + coluna) % larguraVram);
            _pixels[linha * _larguraTextura + coluna] = Converter15Bits(vram[origem]);
        }
    }

    private static bool PodeRecompor(TrianguloRenderizacaoModerna t) =>
        !t.Semitransparente && !t.ForcarBitMascara && !t.VerificarBitMascara
        && t.ProfundidadeTextura <= 2;

    private static bool MesmoEstado(TrianguloRenderizacaoModerna a, TrianguloRenderizacaoModerna b) =>
        a.Texturizado == b.Texturizado && a.TexturaCrua == b.TexturaCrua
        && a.Texpage == b.Texpage && a.ProfundidadeTextura == b.ProfundidadeTextura
        && a.ClutX == b.ClutX && a.ClutY == b.ClutY
        && a.MascaraX == b.MascaraX && a.MascaraY == b.MascaraY
        && a.DesvioX == b.DesvioX && a.DesvioY == b.DesvioY
        && a.AreaX1 == b.AreaX1 && a.AreaY1 == b.AreaY1
        && a.AreaX2 == b.AreaX2 && a.AreaY2 == b.AreaY2;

    private void AplicarEstado(TrianguloRenderizacaoModerna t, ushort[] vramNativa)
    {
        SetShaderValue(_shaderPs1, _locTexturizado, t.Texturizado ? 1 : 0, ShaderUniformDataType.Int);
        SetShaderValue(_shaderPs1, _locCrua, t.TexturaCrua ? 1 : 0, ShaderUniformDataType.Int);
        SetShaderValue(_shaderPs1, _locTexpage, t.Texpage, ShaderUniformDataType.Int);
        SetShaderValue(_shaderPs1, _locProfundidade, t.ProfundidadeTextura, ShaderUniformDataType.Int);
        SetShaderValue(_shaderPs1, _locClut, new[] { t.ClutX, t.ClutY }, ShaderUniformDataType.IVec2);
        SetShaderValue(_shaderPs1, _locJanela,
            new[] { t.MascaraX, t.MascaraY, t.DesvioX, t.DesvioY }, ShaderUniformDataType.IVec4);
        Texture2D? texturaHd = _catalogoTexturas?.Obter(t, vramNativa);
        SetShaderValue(_shaderPs1, _locUsarHd, texturaHd.HasValue ? 1 : 0, ShaderUniformDataType.Int);
        if (texturaHd.HasValue) SetShaderValueTexture(_shaderPs1, _locTexturaHd, texturaHd.Value);
    }

    private void EmitirVertice(VerticeRenderizacaoModerna v)
    {
        Rlgl.Color4ub(v.R, v.G, v.B, 255);
        Rlgl.TexCoord2f(v.U, v.V);
        Rlgl.Vertex2f(v.X * _video.EscalaInterna - _origemModernaX,
            v.Y * _video.EscalaInterna - _origemModernaY);
    }

    private void DescartarRenderizacaoModerna()
    {
        if (_pixelsVramNativa == null) return;
        _catalogoTexturas?.Dispose();
        _catalogoTexturas = null;
        UnloadShader(_shaderPs1);
        UnloadTexture(_texturaVramNativa);
        _pixelsVramNativa = null;
    }

    private const string FragmentoPs1Moderno = """
        #version 330
        in vec2 fragTexCoord;
        in vec4 fragColor;
        uniform sampler2D vram;
        uniform sampler2D texturaHd;
        uniform int texturizado;
        uniform int crua;
        uniform int texpage;
        uniform int profundidade;
        uniform ivec2 clut;
        uniform ivec4 janelaTextura;
        uniform int usarHd;
        out vec4 finalColor;

        int palavraVram(ivec2 p) {
            p = ivec2(p.x & 1023, p.y & 511);
            vec4 bytes = texelFetch(vram, p, 0);
            return int(bytes.r * 255.0 + 0.5) + (int(bytes.g * 255.0 + 0.5) << 8);
        }

        void main() {
            if (texturizado == 0) {
                finalColor = vec4(fragColor.rgb, 1.0);
                return;
            }

            int u = int(fragTexCoord.x) & 255;
            int v = int(fragTexCoord.y) & 255;
            u = (u & ~(janelaTextura.x * 8)) | ((janelaTextura.z & janelaTextura.x) * 8);
            v = (v & ~(janelaTextura.y * 8)) | ((janelaTextura.w & janelaTextura.y) * 8);
            if (usarHd != 0) {
                vec4 hd = texture(texturaHd, (vec2(u, v) + vec2(0.5)) / 256.0);
                if (hd.a < 0.01) discard;
                vec3 cor = hd.rgb;
                if (crua == 0) cor = min(vec3(1.0), cor * fragColor.rgb * 1.9921875);
                finalColor = vec4(cor, hd.a);
                return;
            }
            int baseX = (texpage & 15) * 64;
            int baseY = ((texpage >> 4) & 1) * 256;
            int texel;
            if (profundidade == 0) {
                int palavra = palavraVram(ivec2(baseX + u / 4, baseY + v));
                int indice = (palavra >> ((u & 3) * 4)) & 15;
                texel = palavraVram(ivec2(clut.x + indice, clut.y));
            } else if (profundidade == 1) {
                int palavra = palavraVram(ivec2(baseX + u / 2, baseY + v));
                int indice = (palavra >> ((u & 1) * 8)) & 255;
                texel = palavraVram(ivec2(clut.x + indice, clut.y));
            } else {
                texel = palavraVram(ivec2(baseX + u, baseY + v));
            }
            if ((texel & 32767) == 0) discard;

            ivec3 canal = ivec3(texel & 31, (texel >> 5) & 31, (texel >> 10) & 31);
            if (crua == 0) {
                ivec3 modulacao = ivec3(fragColor.rgb * 255.0 + 0.5);
                canal = min(ivec3(31), (canal * modulacao) >> 7);
            }
            finalColor = vec4(vec3(canal * 8) / 255.0, 1.0);
        }
        """;
}
