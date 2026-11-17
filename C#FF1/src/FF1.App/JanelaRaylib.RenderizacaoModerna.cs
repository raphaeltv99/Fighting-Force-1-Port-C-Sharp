#nullable enable
using FF1.Psx;
using Raylib_cs;
using static Raylib_cs.Raylib;
using Vector2 = System.Numerics.Vector2;

namespace FF1.App;

public sealed partial class JanelaRaylib
{
    private RenderTexture2D _alvoModerno;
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
    private int _locArea;
    private int _locEscala;
    private int _locAlturaAlvo;
    private int _origemModernaX;
    private int _origemModernaY;

    public bool RenderizacaoModernaAtiva => _video.RenderizadorModerno
        && _video.EscalaInterna is 2 or 3 && _pixelsVramNativa != null;

    private void InicializarRenderizacaoModerna()
    {
        if (!_video.RenderizadorModerno || _video.EscalaInterna is not (2 or 3)) return;

        _pixelsVramNativa = new Color[1024 * 512];
        Image imagemVram = GenImageColor(1024, 512, Color.Black);
        _texturaVramNativa = LoadTextureFromImage(imagemVram);
        UnloadImage(imagemVram);
        SetTextureFilter(_texturaVramNativa, TextureFilter.Point);

        _alvoModerno = LoadRenderTexture(_larguraTextura, _alturaTextura);
        SetTextureFilter(_alvoModerno.Texture, TextureFilter.Point);
        _shaderPs1 = LoadShaderFromMemory(null, FragmentoPs1Moderno);
        if (!IsShaderValid(_shaderPs1) || !IsRenderTextureValid(_alvoModerno))
            throw new InvalidOperationException("Não foi possível inicializar o renderizador moderno da GPU.");

        _locVram = GetShaderLocation(_shaderPs1, "vram");
        _locTexturizado = GetShaderLocation(_shaderPs1, "texturizado");
        _locCrua = GetShaderLocation(_shaderPs1, "crua");
        _locTexpage = GetShaderLocation(_shaderPs1, "texpage");
        _locProfundidade = GetShaderLocation(_shaderPs1, "profundidade");
        _locClut = GetShaderLocation(_shaderPs1, "clut");
        _locJanela = GetShaderLocation(_shaderPs1, "janelaTextura");
        _locArea = GetShaderLocation(_shaderPs1, "areaDesenho");
        _locEscala = GetShaderLocation(_shaderPs1, "escala");
        _locAlturaAlvo = GetShaderLocation(_shaderPs1, "alturaAlvo");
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
        CopiarVramNativa(vramNativa);
        UpdateTexture(_textura, _pixels);
        UpdateTexture(_texturaVramNativa, _pixelsVramNativa!);

        BeginTextureMode(_alvoModerno);
        ClearBackground(Color.Black);
        DrawTexture(_textura, 0, 0, Color.White);
        SetShaderValueTexture(_shaderPs1, _locVram, _texturaVramNativa);
        SetShaderValue(_shaderPs1, _locEscala, _video.EscalaInterna, ShaderUniformDataType.Int);
        SetShaderValue(_shaderPs1, _locAlturaAlvo, _alturaTextura, ShaderUniformDataType.Int);
        Rlgl.DisableBackfaceCulling();
        BeginShaderMode(_shaderPs1);
        int indice = 0;
        while (indice < triangulos.Count)
        {
            // A base fiel já contém transparência e máscaras. A recomposição moderna repete toda a
            // sequência opaca (sólidos e texturas) para preservar a ordem do pintor do PS1.
            TrianguloRenderizacaoModerna triangulo = triangulos[indice];
            if (!PodeRecompor(triangulo))
            {
                indice++;
                continue;
            }

            AplicarEstado(triangulo);
            Rlgl.Begin((int)DrawMode.Triangles);
            do
            {
                EmitirVertice(triangulos[indice].V0);
                EmitirVertice(triangulos[indice].V1);
                EmitirVertice(triangulos[indice].V2);
                indice++;
            }
            while (indice < triangulos.Count && PodeRecompor(triangulos[indice])
                && MesmoEstado(triangulo, triangulos[indice]));
            Rlgl.End();
            // Os uniforms pertencem a este lote. O flush impede que uma alteração posterior de CLUT
            // ou texpage afete vértices que já foram registrados pelo rlgl.
            Rlgl.DrawRenderBatchActive();
        }
        EndShaderMode();
        Rlgl.EnableBackfaceCulling();
        EndTextureMode();

        BeginDrawing();
        ClearBackground(Color.Black);
        if (exibicaoLigada && larguraVisivel > 0 && alturaVisivel > 0)
        {
            Rectangle destino = ApresentacaoVideo.CalcularDestino(GetScreenWidth(), GetScreenHeight(), _video);
            Rectangle origem = new(0, _alturaTextura, larguraVisivel, -alturaVisivel);
            if (_usarShaderBicubico) BeginShaderMode(_shaderBicubico);
            DrawTexturePro(_alvoModerno.Texture, origem, destino, Vector2.Zero, 0, Color.White);
            if (_usarShaderBicubico) EndShaderMode();
        }
        EndDrawing();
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

    private void CopiarVramNativa(ushort[] vram)
    {
        Color[] destino = _pixelsVramNativa!;
        for (int i = 0; i < destino.Length; i++)
        {
            ushort palavra = vram[i];
            destino[i] = new Color((byte)palavra, (byte)(palavra >> 8), (byte)0, (byte)255);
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

    private void AplicarEstado(TrianguloRenderizacaoModerna t)
    {
        SetShaderValue(_shaderPs1, _locTexturizado, t.Texturizado ? 1 : 0, ShaderUniformDataType.Int);
        SetShaderValue(_shaderPs1, _locCrua, t.TexturaCrua ? 1 : 0, ShaderUniformDataType.Int);
        SetShaderValue(_shaderPs1, _locTexpage, t.Texpage, ShaderUniformDataType.Int);
        SetShaderValue(_shaderPs1, _locProfundidade, t.ProfundidadeTextura, ShaderUniformDataType.Int);
        SetShaderValue(_shaderPs1, _locClut, new[] { t.ClutX, t.ClutY }, ShaderUniformDataType.IVec2);
        SetShaderValue(_shaderPs1, _locJanela,
            new[] { t.MascaraX, t.MascaraY, t.DesvioX, t.DesvioY }, ShaderUniformDataType.IVec4);
        SetShaderValue(_shaderPs1, _locArea,
            new[]
            {
                t.AreaX1 - _origemModernaX / _video.EscalaInterna,
                t.AreaY1 - _origemModernaY / _video.EscalaInterna,
                t.AreaX2 - _origemModernaX / _video.EscalaInterna,
                t.AreaY2 - _origemModernaY / _video.EscalaInterna
            }, ShaderUniformDataType.IVec4);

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
        UnloadShader(_shaderPs1);
        UnloadRenderTexture(_alvoModerno);
        UnloadTexture(_texturaVramNativa);
        _pixelsVramNativa = null;
    }

    private const string FragmentoPs1Moderno = """
        #version 330
        in vec2 fragTexCoord;
        in vec4 fragColor;
        uniform sampler2D vram;
        uniform int texturizado;
        uniform int crua;
        uniform int texpage;
        uniform int profundidade;
        uniform ivec2 clut;
        uniform ivec4 janelaTextura;
        uniform ivec4 areaDesenho;
        uniform int escala;
        uniform int alturaAlvo;
        out vec4 finalColor;

        int palavraVram(ivec2 p) {
            p = ivec2(p.x & 1023, p.y & 511);
            vec4 bytes = texelFetch(vram, p, 0);
            return int(bytes.r * 255.0 + 0.5) + (int(bytes.g * 255.0 + 0.5) << 8);
        }

        void main() {
            int px = int(gl_FragCoord.x) / escala;
            int py = (alturaAlvo - int(gl_FragCoord.y)) / escala;
            if (px < areaDesenho.x || py < areaDesenho.y || px > areaDesenho.z || py > areaDesenho.w)
                discard;
            if (texturizado == 0) {
                finalColor = vec4(fragColor.rgb, 1.0);
                return;
            }

            int u = int(fragTexCoord.x) & 255;
            int v = int(fragTexCoord.y) & 255;
            u = (u & ~(janelaTextura.x * 8)) | ((janelaTextura.z & janelaTextura.x) * 8);
            v = (v & ~(janelaTextura.y * 8)) | ((janelaTextura.w & janelaTextura.y) * 8);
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
