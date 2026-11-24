#nullable enable
// T12.6 — Renderizador da VRAM ampliada na GPU do PC (OpenGL 3.3 via rlgl).
//
// A VRAM canônica 1024×512 continua sendo desenhada pela CPU (é a do jogo). Aqui a GPU desenha a cópia
// ampliada (1024s×512s) numa textura de renderização, no lugar do rasterizador ampliado em CPU:
//   - texturas são lidas de uma cópia da VRAM canônica na placa (enviada por blocos de 64×64 só quando
//     um bloco alterado é usado), exatamente como o rasterizador ampliado em CPU lê a canônica;
//   - envio CPU→VRAM, preenchimento, cópia VRAM→VRAM, linhas e primitivas com bit de máscara chegam como
//     "sincronizar região", que copia a canônica ampliada (igual a SincronizarRetanguloAlta em CPU);
//   - semitransparência: os 4 modos do PS1 por mistura da GPU; texturas semitransparentes em dois passes
//     (texels opacos sem mistura, texels com bit 15 com mistura);
//   - geometria precisa e perspectiva: posição com fração e W = profundidade (a GPU corrige a perspectiva).
// Os triângulos vão para um buffer de vértices próprio e são desenhados em lotes; um lote termina quando
// muda a mistura ou o recorte, quando falta espaço, ou antes de reenviar um bloco que o lote amostra.
using FF1.Psx;
using Raylib_cs;
using static Raylib_cs.Raylib;
using Vector2 = System.Numerics.Vector2;

namespace FF1.App;

public sealed partial class JanelaRaylib : IRenderizadorGpu
{
    private const int FloatsPorVertice = 12;
    private const int VerticesPorLote = 3 * 8192;
    private const int GlFloat = 0x1406;
    private const int GlOne = 1, GlSrcAlpha = 0x0302, GlOneMinusSrcAlpha = 0x0303;
    private const int GlFuncAdd = 0x8006, GlFuncReverseSubtract = 0x800B;
    private const int BitTexturizado = 1 << 9, BitCrua = 1 << 10, BitSemi = 1 << 13, BitSincronizar = 1 << 16;

    private bool _gpuAtiva;
    private int _escalaGpu;
    private RenderTexture2D _alvo;
    private uint _canonica;
    private Shader _shaderGpu;
    private int _locEscalaGpu, _locUsarHdGpu, _locOrigemGpu, _locTamanhoAlvoGpu, _locOrigemFragGpu;
    private int _locRecorteHdGpu;
    private uint _hdLote;
    private uint _vao, _vbo;
    private readonly float[] _lote = new float[VerticesPorLote * FloatsPorVertice];
    private int _verticesNoLote;
    private int _misturaLote;
    private (int X, int Y, int L, int A)? _recorteLote;
    private readonly bool[] _blocosEmUso = new bool[Gpu.BlocosX * Gpu.BlocosY];
    private readonly ushort[] _blocoTemporario = new ushort[Gpu.LadoBloco * Gpu.LadoBloco];

    public bool RenderizadorGpuAtivo => _gpuAtiva;
    private (int X, int Y, int L, int A) _fonteGpu;
    private (int L, int A) _fonteCpu;

    /// <summary>Salva a imagem interna do último quadro (área exibida, na escala interna), sem a janela:
    /// serve para comparar o desenho da placa com o da CPU no mesmo quadro.</summary>
    public unsafe void CapturarInterna(string caminho)
    {
        string completo = Path.GetFullPath(caminho);
        Directory.CreateDirectory(Path.GetDirectoryName(completo)!);
        if (_gpuAtiva)
        {
            Image imagem = LoadImageFromTexture(_fonteIntermediaria ? _alvoInterp.Texture : _alvo.Texture);
            ImageCrop(ref imagem, new Rectangle(_fonteGpu.X, _fonteGpu.Y, _fonteGpu.L, _fonteGpu.A));
            ImageFormat(ref imagem, PixelFormat.UncompressedR8G8B8);
            ExportImage(imagem, completo);
            UnloadImage(imagem);
            return;
        }
        var (l, a) = _fonteCpu;
        if (l <= 0 || a <= 0) return;
        var recorte = new Color[l * a];
        for (int linha = 0; linha < a; linha++)
            Array.Copy(_pixels, linha * _larguraTextura, recorte, linha * l, l);
        fixed (Color* dados = recorte)
        {
            var imagem = new Image { Data = dados, Width = l, Height = a, Mipmaps = 1, Format = PixelFormat.UncompressedR8G8B8A8 };
            Image copia = ImageCopy(imagem);
            ImageFormat(ref copia, PixelFormat.UncompressedR8G8B8);
            ExportImage(copia, completo);
            UnloadImage(copia);
        }
    }

    /// <summary>Desenhos enviados à GPU desde o início (diagnóstico).</summary>
    public long LotesGpu { get; private set; }

    private unsafe void InicializarGpu()
    {
        _escalaGpu = _video.EscalaInterna;
        _alvo = LoadRenderTexture(1024 * _escalaGpu, 512 * _escalaGpu);
        if (!IsRenderTextureValid(_alvo))
            throw new InvalidOperationException($"não foi possível criar a VRAM ampliada {1024 * _escalaGpu}x{512 * _escalaGpu} na placa de vídeo");
        SetTextureFilter(_alvo.Texture, _video.Filtro is FiltroVideo.Bilinear or FiltroVideo.Fxaa
            ? TextureFilter.Bilinear : TextureFilter.Point);

        fixed (ushort* zeros = new ushort[1024 * 512])
            _canonica = Rlgl.LoadTexture(zeros, 1024, 512, PixelFormat.UncompressedGrayAlpha, 1);
        if (_canonica == 0)
            throw new InvalidOperationException("Não foi possível enviar a VRAM do PS1 para a placa de vídeo.");

        _shaderGpu = LoadShaderFromMemory(VerticeGpuPs1, FragmentoGpuPs1);
        if (!IsShaderValid(_shaderGpu))
            throw new InvalidOperationException("Não foi possível compilar o renderizador da placa de vídeo.");
        _locEscalaGpu = GetShaderLocation(_shaderGpu, "escala");
        SetShaderValue(_shaderGpu, _locEscalaGpu, _escalaGpu, ShaderUniformDataType.Int);
        _locUsarHdGpu = GetShaderLocation(_shaderGpu, "usarHd");
        _locRecorteHdGpu = GetShaderLocation(_shaderGpu, "recorteHd");
        _locOrigemGpu = GetShaderLocation(_shaderGpu, "origem");
        _locTamanhoAlvoGpu = GetShaderLocation(_shaderGpu, "tamanhoAlvo");
        _locOrigemFragGpu = GetShaderLocation(_shaderGpu, "origemFrag");
        SetShaderValue(_shaderGpu, GetShaderLocation(_shaderGpu, "texturaHd"), 1, ShaderUniformDataType.Int);

        int passo = FloatsPorVertice * sizeof(float);
        _vao = Rlgl.LoadVertexArray();
        Rlgl.EnableVertexArray(_vao);
        fixed (float* dados = _lote)
            _vbo = Rlgl.LoadVertexBuffer(dados, _lote.Length * sizeof(float), true);
        Rlgl.SetVertexAttribute(0, 3, GlFloat, false, passo, 0);
        Rlgl.EnableVertexAttribute(0);
        Rlgl.SetVertexAttribute(1, 2, GlFloat, false, passo, 3 * sizeof(float));
        Rlgl.EnableVertexAttribute(1);
        Rlgl.SetVertexAttribute(2, 3, GlFloat, false, passo, 5 * sizeof(float));
        Rlgl.EnableVertexAttribute(2);
        Rlgl.SetVertexAttribute(3, 4, GlFloat, false, passo, 8 * sizeof(float));
        Rlgl.EnableVertexAttribute(3);
        Rlgl.DisableVertexArray();

        BeginTextureMode(_alvo);
        ClearBackground(Color.Black);
        EndTextureMode();
        Gpu.MarcarTudoAlteradoPublico();
        _gpuAtiva = true;
    }

    // ------------------------------------------------------------------ IRenderizadorGpu

    public void GpuSincronizarRegiao(ushort[] vram, int x, int y, int largura, int altura)
    {
        if (!_gpuAtiva || largura <= 0 || altura <= 0) return;
        if (FF1.Runtime.CamadaPc.Interpolar60) _quadroGravando.Add(ComandoQuadro.Copia(x, y, largura, altura));
        GpuSincronizarRegiaoInterno(vram, x, y, largura, altura);
    }

    private void GpuSincronizarRegiaoInterno(ushort[] vram, int x, int y, int largura, int altura)
    {
        if (largura <= 0 || altura <= 0) return;
        _vramReferencia = vram;
        largura = Math.Min(largura, 1024);
        altura = Math.Min(altura, 512);
        GarantirBlocos(vram, x, y, largura, altura);
        // Pedaços sem dar a volta na VRAM (a região pode passar da borda e continuar do outro lado).
        for (int py = 0; py < altura;)
        {
            int yy = (y + py) & 511, alturaPedaco = Math.Min(altura - py, 512 - yy);
            for (int px = 0; px < largura;)
            {
                int xx = (x + px) & 1023, larguraPedaco = Math.Min(largura - px, 1024 - xx);
                AdicionarRetanguloSincronizar(xx, yy, larguraPedaco, alturaPedaco);
                px += larguraPedaco;
            }
            py += alturaPedaco;
        }
    }

    public void GpuDesenharTriangulo(in TrianguloGpu t, ushort[] vram)
    {
        if (!_gpuAtiva) return;
        if (t.AreaX2 < t.AreaX1 || t.AreaY2 < t.AreaY1) return;
        _vramReferencia = vram;
        // T12.10: substituta HD da textura (página e CLUT na VRAM canônica), como no ampliado em CPU.
        uint hd = 0;
        if (t.Texturizado && _catalogoTexturas != null)
        {
            LimitesUvHd? limites = (t.JanelaTextura & 0x3FF) == 0
                ? LimitesUvHd.Triangulo(t.V0.U, t.V0.V, t.V1.U, t.V1.V, t.V2.U, t.V2.V) : null;
            hd = _catalogoTexturas.ObterTexturaGpu(vram, t.Texpage, t.Clut, t.TresD, limites)?.Id ?? 0u;
        }
        if (FF1.Runtime.CamadaPc.Interpolar60) _quadroGravando.Add(ComandoQuadro.Triangulo(t, hd));
        DesenharTrianguloInterno(t, hd, vram);
    }

    public void GpuPreencher(ushort[] vram, int x, int y, int largura, int altura, ushort cor)
    {
        if (!_gpuAtiva) return;
        if (FF1.Runtime.CamadaPc.Interpolar60) _quadroGravando.Add(ComandoQuadro.Preenchimento(x, y, largura, altura, cor));
        GpuSincronizarRegiaoInterno(vram, x, y, largura, altura);
    }

    private void DesenharTrianguloInterno(in TrianguloGpu t, uint hd, ushort[] vram)
    {
        int s = _escalaGpu;
        int larguraArea = t.AreaX2 - t.AreaX1 + 1, alturaArea = t.AreaY2 - t.AreaY1 + 1;
        if (larguraArea <= 0 || alturaArea <= 0) return;
        if (t.Texturizado) GarantirTextura(vram, t.Texpage, t.Clut);
        var recorte = (t.AreaX1 * s, t.AreaY1 * s, larguraArea * s, alturaArea * s);
        int estado = (t.Texpage & 0x1FF) | (t.Texturizado ? BitTexturizado : 0) | (t.Crua ? BitCrua : 0)
            | ((t.ModoSemitransparencia & 3) << 11);
        if (!t.Semitransparente)
            Adicionar(t, 0, recorte, estado, hd);
        else if (!t.Texturizado)
            Adicionar(t, t.ModoSemitransparencia + 1, recorte, estado | BitSemi, hd);
        else
        {
            Adicionar(t, 0, recorte, estado | (1 << 14), hd);                                   // texels opacos
            Adicionar(t, t.ModoSemitransparencia + 1, recorte, estado | BitSemi | (2 << 14), hd); // texels com bit 15
        }
    }

    public void GpuApresentar(int x, int y, int largura, int altura, bool exibicaoLigada)
    {
        Descarregar();
        _vblankGpu++;
        if (FF1.Runtime.CamadaPc.Interpolar60)
        {
            if (_quadroGravando.Count > 0)
            {
                // Um quadro novo foi desenhado desde o VBlank anterior.
                long intervalo = _vblankGpu - _vblankUltimoQuadro;
                _vblankUltimoQuadro = _vblankGpu;
                var origemNovo = OrigemDoQuadro(_quadroGravando);
                var origemAnterior = OrigemDoQuadro(_quadroAnterior);
                // Troca: _quadroAnterior passa a ser o quadro novo; _quadroGravando guarda o anterior até o fim deste
                // VBlank e então é esvaziado para gravar o próximo.
                (_quadroAnterior, _quadroGravando) = (_quadroGravando, _quadroAnterior);
                if (intervalo == 2 && exibicaoLigada && largura > 0 && altura > 0
                    && origemNovo is { } novo && origemAnterior is { } anterior && _vramReferencia != null)
                {
                    // Lógica a 30/s: mostra agora o intermediário e, no próximo VBlank, o quadro novo.
                    DesenharIntermediario(_quadroGravando, anterior, _quadroAnterior, novo, largura, altura);
                    ApresentarTextura(_alvoInterp.Texture, new Rectangle(0, 0, largura * _escalaGpu, altura * _escalaGpu),
                        largura, altura, true, intermediario: true);
                    _pendenteGpu = (novo.X, novo.Y, largura, altura);
                    IntermediariosGpu++;
                    _quadroGravando.Clear();
                    return;
                }
                _quadroGravando.Clear();
                _pendenteGpu = null;
            }
            else if (_pendenteGpu is { } pendente)
            {
                _pendenteGpu = null;
                int sp = _escalaGpu;
                ApresentarTextura(_alvo.Texture, new Rectangle(pendente.X * sp, pendente.Y * sp, pendente.L * sp, pendente.A * sp),
                    pendente.L, pendente.A, exibicaoLigada, intermediario: false);
                return;
            }
        }
        else
            _quadroGravando.Clear();
        int s = _escalaGpu;
        ApresentarTextura(_alvo.Texture, new Rectangle(x * s, y * s, largura * s, altura * s), largura, altura,
            exibicaoLigada, intermediario: false);
    }

    private void ApresentarTextura(Texture2D textura, Rectangle fonte, int largura, int altura, bool exibicaoLigada, bool intermediario)
    {
        _fonteGpu = ((int)fonte.X, (int)fonte.Y, (int)fonte.Width, (int)fonte.Height);
        _fonteIntermediaria = intermediario;
        BeginDrawing();
        ClearBackground(Color.Black);
        if (exibicaoLigada && largura > 0 && altura > 0)
        {
            Rectangle destino = ApresentacaoVideo.CalcularDestino(GetScreenWidth(), GetScreenHeight(), _video,
                FF1.Runtime.CamadaPc.Widescreen);
            bool reduzir = fonte.Width > destino.Width * 1.25f || fonte.Height > destino.Height * 1.25f;
            if (intermediario)
            {
                if (reduzir) { GenTextureMipmaps(ref _alvoInterp.Texture); SetTextureFilter(_alvoInterp.Texture, TextureFilter.Trilinear); }
                else SetTextureFilter(_alvoInterp.Texture, FiltroNormal());
                textura = _alvoInterp.Texture;
            }
            else
                AjustarFiltroReducao(reduzir);
            IniciarFiltroSaida();
            DrawTexturePro(intermediario ? textura : _alvo.Texture, fonte, destino, Vector2.Zero, 0, Color.White);
            EncerrarFiltroSaida();
        }
        DesenharMensagem();
        EndDrawing();
    }

    private TextureFilter FiltroNormal() =>
        _video.Filtro is FiltroVideo.Bilinear or FiltroVideo.Fxaa ? TextureFilter.Bilinear : TextureFilter.Point;

    // ------------------------------------------------------------------ T12.8: 60 FPS por interpolação
    //
    // Cada quadro desenhado é gravado como lista de comandos (triângulos, preenchimentos e cópias). Quando a lógica
    // roda a 30/s (um quadro novo a cada 2 VBlanks), o VBlank em que o quadro novo chega mostra um quadro
    // intermediário: a lista nova redesenhada numa textura à parte, com cada vértice 3D (vindo do GTE) na posição
    // média entre ele e o mesmo vértice do quadro anterior. O "mesmo" é a mesma entrada do RTPT (VX, VY, VZ do
    // modelo) mais perto; vértices compartilhados ficam iguais, sem frestas entre triângulos vizinhos. HUD e 2D ficam
    // como no quadro novo. Corte de câmera (deslocamento médio grande) não é interpolado. Nada disso toca a RAM nem
    // a VRAM canônica do jogo.

    private enum TipoComando : byte { Triangulo, Preenchimento, Copia }

    private readonly record struct ComandoQuadro(TipoComando Tipo, TrianguloGpu T, uint Hd, int X, int Y, int L, int A, ushort Cor)
    {
        public static ComandoQuadro Triangulo(in TrianguloGpu t, uint hd) => new(TipoComando.Triangulo, t, hd, 0, 0, 0, 0, 0);
        public static ComandoQuadro Preenchimento(int x, int y, int l, int a, ushort cor) =>
            new(TipoComando.Preenchimento, default, 0, x, y, l, a, cor);
        public static ComandoQuadro Copia(int x, int y, int l, int a) => new(TipoComando.Copia, default, 0, x, y, l, a, 0);
    }

    /// <summary>Maior deslocamento de um vértice (pixels do PS1) entre dois quadros de lógica ainda interpolado.
    /// Golpes rápidos movem membros bem mais que 40 px; abaixo disso a perna ficava meio interpolada (rachada).</summary>
    private const float SaltoMaximoInterpolado = 120f;
    /// <summary>Deslocamento médio dos triângulos casados acima do qual o quadro é tratado como corte de câmera.</summary>
    private const float CorteDeCamera = 48f;

    private List<ComandoQuadro> _quadroGravando = new(8192);
    private List<ComandoQuadro> _quadroAnterior = new(8192);
    private long _vblankGpu, _vblankUltimoQuadro;
    private (int X, int Y, int L, int A)? _pendenteGpu;
    private RenderTexture2D _alvoInterp;
    private bool _destinoInterp;
    private (int X, int Y) _origemInterp;
    private bool _fonteIntermediaria;
    private ushort[]? _vramReferencia;

    /// <summary>Quadros intermediários desenhados (diagnóstico).</summary>
    public long IntermediariosGpu { get; private set; }

    private static (int X, int Y)? OrigemDoQuadro(List<ComandoQuadro> quadro)
    {
        foreach (ComandoQuadro c in quadro)
        {
            if (c.Tipo == TipoComando.Preenchimento) return (c.X, c.Y);
            if (c.Tipo == TipoComando.Triangulo) return (c.T.AreaX1, c.T.AreaY1);
        }
        return null;
    }

    private void DesenharIntermediario(List<ComandoQuadro> anterior, (int X, int Y) origemAnterior,
        List<ComandoQuadro> novo, (int X, int Y) origemNovo, int largura, int altura)
    {
        int s = _escalaGpu;
        if (_alvoInterp.Id == 0 || _alvoInterp.Texture.Width < largura * s || _alvoInterp.Texture.Height < altura * s)
        {
            if (_alvoInterp.Id != 0) UnloadRenderTexture(_alvoInterp);
            _alvoInterp = LoadRenderTexture(Math.Max(largura, 320) * s, Math.Max(altura, 256) * s);
        }
        Descarregar();
        BeginTextureMode(_alvoInterp);
        ClearBackground(Color.Black);
        EndTextureMode();

        // Vértices 3D do quadro anterior por identidade no modelo (VX, VY, VZ), relativos à origem do framebuffer.
        foreach (var lista in _verticesAnteriores.Values) lista.Clear();
        foreach (ComandoQuadro c in anterior)
        {
            if (c.Tipo != TipoComando.Triangulo || !c.T.TresD) continue;
            GuardarVertice(c.T.V0, origemAnterior);
            GuardarVertice(c.T.V1, origemAnterior);
            GuardarVertice(c.T.V2, origemAnterior);
        }

        // Mede o deslocamento médio para reconhecer corte de câmera.
        double soma = 0;
        int casados = 0;
        foreach (ComandoQuadro c in novo)
        {
            if (c.Tipo != TipoComando.Triangulo || !c.T.TresD) continue;
            if (Par(c.T.V0, origemNovo, out _, out float d)) { soma += d; casados++; }
        }
        bool corte = casados == 0 || soma / casados > CorteDeCamera;

        _destinoInterp = true;
        _origemInterp = origemNovo;
        ushort[] vram = _vramReferencia!;
        foreach (ComandoQuadro c in novo)
        {
            switch (c.Tipo)
            {
                case TipoComando.Preenchimento:
                    DesenharPreenchimento(c.X, c.Y, c.L, c.A, c.Cor);
                    break;
                case TipoComando.Copia:
                    GpuSincronizarRegiaoInterno(vram, c.X, c.Y, c.L, c.A);
                    break;
                default:
                    TrianguloGpu t = c.T;
                    if (t.TresD && !corte)
                        t = t with { V0 = Medio(t.V0, origemNovo, origemAnterior), V1 = Medio(t.V1, origemNovo, origemAnterior),
                                     V2 = Medio(t.V2, origemNovo, origemAnterior) };
                    DesenharTrianguloInterno(t, c.Hd, vram);
                    break;
            }
        }
        Descarregar();
        _destinoInterp = false;
    }

    private readonly Dictionary<ulong, List<VerticeGpuPc>> _verticesAnteriores = new();

    private void GuardarVertice(in VerticeGpuPc v, (int X, int Y) origem)
    {
        if (v.Id == 0) return;
        if (!_verticesAnteriores.TryGetValue(v.Id, out var lista)) _verticesAnteriores[v.Id] = lista = new List<VerticeGpuPc>(2);
        var relativo = v with { X = v.X - origem.X, Y = v.Y - origem.Y };
        foreach (VerticeGpuPc existente in lista)
            if (existente.X == relativo.X && existente.Y == relativo.Y) return;   // vértice compartilhado
        lista.Add(relativo);
    }

    /// <summary>O vértice do quadro anterior com a mesma identidade no modelo mais perto (instâncias repetidas do
    /// mesmo modelo, como pisos e inimigos iguais, ficam separadas pela distância).</summary>
    private bool Par(in VerticeGpuPc v, (int X, int Y) origem, out VerticeGpuPc par, out float distancia)
    {
        par = default;
        distancia = float.MaxValue;
        if (v.Id == 0 || !_verticesAnteriores.TryGetValue(v.Id, out var lista)) return false;
        float x = v.X - origem.X, y = v.Y - origem.Y;
        foreach (VerticeGpuPc candidato in lista)
        {
            float d = MathF.Sqrt((candidato.X - x) * (candidato.X - x) + (candidato.Y - y) * (candidato.Y - y));
            if (d < distancia) { distancia = d; par = candidato; }
        }
        return distancia <= SaltoMaximoInterpolado;
    }

    /// <summary>Posição média entre o vértice novo e o seu par no quadro anterior (cor e profundidade também).</summary>
    private VerticeGpuPc Medio(in VerticeGpuPc v, (int X, int Y) origemNovo, (int X, int Y) origemAnterior)
    {
        if (!Par(v, origemNovo, out VerticeGpuPc a, out _)) return v;
        return v with
        {
            X = origemNovo.X + (a.X + (v.X - origemNovo.X)) * 0.5f,
            Y = origemNovo.Y + (a.Y + (v.Y - origemNovo.Y)) * 0.5f,
            W = (a.W + v.W) * 0.5f,
            R = (byte)((a.R + v.R) / 2), G = (byte)((a.G + v.G) / 2), B = (byte)((a.B + v.B) / 2),
        };
    }

    private void DesenharPreenchimento(int x, int y, int largura, int altura, ushort cor)
    {
        byte r = (byte)((cor & 31) << 3), g = (byte)(((cor >> 5) & 31) << 3), b = (byte)(((cor >> 10) & 31) << 3);
        var a0 = new VerticeGpuPc(x, y, 1, r, g, b, 0, 0);
        var a1 = new VerticeGpuPc(x + largura, y, 1, r, g, b, 0, 0);
        var a2 = new VerticeGpuPc(x + largura, y + altura, 1, r, g, b, 0, 0);
        var a3 = new VerticeGpuPc(x, y + altura, 1, r, g, b, 0, 0);
        Adicionar(new TrianguloGpu(a0, a1, a2, false, false, false, 0, 0, 0, 0, 0, 0, 1023, 511), 0, null, 0, 0);
        Adicionar(new TrianguloGpu(a0, a2, a3, false, false, false, 0, 0, 0, 0, 0, 0, 1023, 511), 0, null, 0, 0);
    }

    private bool _reducaoComMipmaps;

    /// <summary>T12.9: imagem interna bem maior que a tela (ex.: 8x em 1080p): gera os mipmaps da VRAM ampliada a
    /// cada quadro e usa filtro trilinear, em vez de pular texels (serrilhado e cintilação).</summary>
    private void AjustarFiltroReducao(bool reduzir)
    {
        if (reduzir)
        {
            Texture2D textura = _alvo.Texture;
            GenTextureMipmaps(ref textura);
            _alvo.Texture = textura;
            if (!_reducaoComMipmaps) SetTextureFilter(_alvo.Texture, TextureFilter.Trilinear);
        }
        else if (_reducaoComMipmaps)
            SetTextureFilter(_alvo.Texture, _video.Filtro is FiltroVideo.Bilinear or FiltroVideo.Fxaa
                ? TextureFilter.Bilinear : TextureFilter.Point);
        _reducaoComMipmaps = reduzir;
    }

    // ------------------------------------------------------------------ lote

    private void Adicionar(in TrianguloGpu t, int mistura, (int, int, int, int)? recorte, int estado, uint hd)
    {
        if (mistura != _misturaLote || recorte != _recorteLote || hd != _hdLote || _verticesNoLote + 3 > VerticesPorLote)
        {
            Descarregar();
            _misturaLote = mistura;
            _recorteLote = recorte;
            _hdLote = hd;
        }
        float janela = t.JanelaTextura;
        EscreverVertice(t.V0, estado, t.Clut, janela);
        EscreverVertice(t.V1, estado, t.Clut, janela);
        EscreverVertice(t.V2, estado, t.Clut, janela);
    }

    private void EscreverVertice(in VerticeGpuPc v, int estado, int clut, float janela)
    {
        int i = _verticesNoLote++ * FloatsPorVertice;
        float[] d = _lote;
        d[i] = v.X; d[i + 1] = v.Y; d[i + 2] = v.W;
        d[i + 3] = v.U; d[i + 4] = v.V;
        d[i + 5] = estado; d[i + 6] = clut; d[i + 7] = janela;
        d[i + 8] = v.R; d[i + 9] = v.G; d[i + 10] = v.B; d[i + 11] = 0;
    }

    private void AdicionarRetanguloSincronizar(int x, int y, int largura, int altura)
    {
        if (_misturaLote != 0 || _recorteLote != null || _hdLote != 0 || _verticesNoLote + 6 > VerticesPorLote)
        {
            Descarregar();
            _misturaLote = 0;
            _recorteLote = null;
            _hdLote = 0;
        }
        var a = new VerticeGpuPc(x, y, 1, 0, 0, 0, 0, 0);
        var b = new VerticeGpuPc(x + largura, y, 1, 0, 0, 0, 0, 0);
        var c = new VerticeGpuPc(x + largura, y + altura, 1, 0, 0, 0, 0, 0);
        var d = new VerticeGpuPc(x, y + altura, 1, 0, 0, 0, 0, 0);
        EscreverVertice(a, BitSincronizar, 0, 0); EscreverVertice(b, BitSincronizar, 0, 0); EscreverVertice(c, BitSincronizar, 0, 0);
        EscreverVertice(a, BitSincronizar, 0, 0); EscreverVertice(c, BitSincronizar, 0, 0); EscreverVertice(d, BitSincronizar, 0, 0);
        MarcarEmUso(x, y, largura, altura);
    }

    private unsafe void Descarregar()
    {
        if (_verticesNoLote == 0) return;
        Rlgl.DrawRenderBatchActive();
        // T12.8: o lote vai para a VRAM ampliada ou para a textura do quadro intermediário (área do framebuffer).
        int s = _escalaGpu;
        int larguraAlvo = _destinoInterp ? _alvoInterp.Texture.Width : 1024 * s;
        int alturaAlvo = _destinoInterp ? _alvoInterp.Texture.Height : 512 * s;
        var origemAlvo = _destinoInterp ? _origemInterp : (0, 0);
        SetShaderValue(_shaderGpu, _locOrigemGpu, new System.Numerics.Vector2(origemAlvo.Item1, origemAlvo.Item2), ShaderUniformDataType.Vec2);
        SetShaderValue(_shaderGpu, _locTamanhoAlvoGpu, new System.Numerics.Vector2((float)larguraAlvo / s, (float)alturaAlvo / s), ShaderUniformDataType.Vec2);
        SetShaderValue(_shaderGpu, _locOrigemFragGpu, new[] { origemAlvo.Item1, origemAlvo.Item2 }, ShaderUniformDataType.IVec2);
        Rlgl.EnableFramebuffer(_destinoInterp ? _alvoInterp.Id : _alvo.Id);
        Rlgl.Viewport(0, 0, larguraAlvo, alturaAlvo);
        if (_recorteLote is var (rx, ry, rl, ra))
        {
            Rlgl.EnableScissorTest();
            Rlgl.Scissor(rx - origemAlvo.Item1 * s, ry - origemAlvo.Item2 * s, rl, ra);
        }
        if (_misturaLote == 0)
            Rlgl.DisableColorBlend();
        else
        {
            Rlgl.EnableColorBlend();
            (int origem, int destino, int equacao) = (_misturaLote - 1) switch
            {
                0 => (GlSrcAlpha, GlOneMinusSrcAlpha, GlFuncAdd), // (B + F) / 2
                1 => (GlOne, GlOne, GlFuncAdd),                   // B + F
                2 => (GlOne, GlOne, GlFuncReverseSubtract),       // B − F
                _ => (GlOne, GlOne, GlFuncAdd),                   // B + F/4 (o shader já divide F)
            };
            Rlgl.SetBlendFactors(origem, destino, equacao);
            Rlgl.SetBlendMode(BlendMode.Custom);
        }

        var hd = _catalogoTexturas?.RecorteGpu(_hdLote) ?? new(RecorteUvHd.Pagina, false);
        SetShaderValue(_shaderGpu, _locUsarHdGpu, _hdLote == 0 ? 0 : hd.Detalhe ? 2 : 1, ShaderUniformDataType.Int);
        Rlgl.EnableShader(_shaderGpu.Id);
        if (_hdLote != 0)
        {
            var r = hd.Recorte;
            SetShaderValue(_shaderGpu, _locRecorteHdGpu,
                new System.Numerics.Vector4(r.U0, r.V0, r.Largura, r.Altura), ShaderUniformDataType.Vec4);
            Rlgl.ActiveTextureSlot(1);
            Rlgl.EnableTexture(_hdLote);
        }
        Rlgl.ActiveTextureSlot(0);
        Rlgl.EnableTexture(_canonica);
        Rlgl.EnableVertexArray(_vao);
        fixed (float* dados = _lote)
            Rlgl.UpdateVertexBuffer(_vbo, dados, _verticesNoLote * FloatsPorVertice * sizeof(float), 0);
        Rlgl.DrawVertexArray(0, _verticesNoLote);
        Rlgl.DisableVertexArray();
        Rlgl.DisableTexture();
        if (_hdLote != 0)
        {
            Rlgl.ActiveTextureSlot(1);
            Rlgl.DisableTexture();
            Rlgl.ActiveTextureSlot(0);
        }
        Rlgl.DisableShader();

        Rlgl.EnableColorBlend();
        Rlgl.SetBlendMode(BlendMode.Alpha);
        Rlgl.DisableScissorTest();
        Rlgl.DisableFramebuffer();
        Rlgl.Viewport(0, 0, GetRenderWidth(), GetRenderHeight());
        _verticesNoLote = 0;
        Array.Clear(_blocosEmUso);
        LotesGpu++;
    }

    // ------------------------------------------------------------------ cópia da VRAM canônica na placa

    private void GarantirTextura(ushort[] vram, int texpage, int clut)
    {
        int profundidade = (texpage >> 7) & 3;
        int baseX = (texpage & 0xF) * 64, baseY = ((texpage >> 4) & 1) * 256;
        int largura = profundidade == 0 ? 64 : profundidade == 1 ? 128 : 256;
        GarantirBlocos(vram, baseX, baseY, largura, 256);
        MarcarEmUso(baseX, baseY, largura, 256);
        if (profundidade < 2)
        {
            int clutX = (clut & 0x3F) * 16, clutY = (clut >> 6) & 0x1FF;
            int larguraClut = profundidade == 0 ? 16 : 256;
            GarantirBlocos(vram, clutX, clutY, larguraClut, 1);
            MarcarEmUso(clutX, clutY, larguraClut, 1);
        }
    }

    /// <summary>Envia à placa os blocos alterados da região; antes, desenha o lote se ele amostra algum deles.</summary>
    private void GarantirBlocos(ushort[] vram, int x, int y, int largura, int altura)
    {
        bool[] alterados = Gpu.BlocosAlterados;
        PercorrerBlocos(x, y, largura, altura, indice =>
        {
            if (!alterados[indice]) return;
            if (_blocosEmUso[indice]) Descarregar();
            EnviarBloco(vram, indice);
            alterados[indice] = false;
        });
    }

    private void MarcarEmUso(int x, int y, int largura, int altura) =>
        PercorrerBlocos(x, y, largura, altura, indice => _blocosEmUso[indice] = true);

    private static void PercorrerBlocos(int x, int y, int largura, int altura, Action<int> acao)
    {
        int l = Gpu.LadoBloco;
        int bx0 = (x & 1023) / l, by0 = (y & 511) / l;
        int nx = Math.Min(Gpu.BlocosX, ((x & 1023) + largura - 1) / l - bx0 + 1);
        int ny = Math.Min(Gpu.BlocosY, ((y & 511) + altura - 1) / l - by0 + 1);
        for (int j = 0; j < ny; j++)
        for (int i = 0; i < nx; i++)
            acao(((by0 + j) % Gpu.BlocosY) * Gpu.BlocosX + (bx0 + i) % Gpu.BlocosX);
    }

    private unsafe void EnviarBloco(ushort[] vram, int indice)
    {
        int l = Gpu.LadoBloco;
        int x0 = indice % Gpu.BlocosX * l, y0 = indice / Gpu.BlocosX * l;
        for (int linha = 0; linha < l; linha++)
            Array.Copy(vram, (y0 + linha) * 1024 + x0, _blocoTemporario, linha * l, l);
        fixed (ushort* dados = _blocoTemporario)
            Rlgl.UpdateTexture(_canonica, x0, y0, l, l, PixelFormat.UncompressedGrayAlpha, dados);
    }

    /// <summary>Libera o que InicializarGpu chegou a criar antes de falhar.</summary>
    private void LiberarGpuParcial()
    {
        _gpuAtiva = false;
        if (_vao != 0) { Rlgl.UnloadVertexArray(_vao); _vao = 0; }
        if (_vbo != 0) { Rlgl.UnloadVertexBuffer(_vbo); _vbo = 0; }
        if (_canonica != 0) { Rlgl.UnloadTexture(_canonica); _canonica = 0; }
        if (_shaderGpu.Id != 0) { UnloadShader(_shaderGpu); _shaderGpu = default; }
        if (_alvo.Id != 0) { UnloadRenderTexture(_alvo); _alvo = default; }
        if (_alvoInterp.Id != 0) { UnloadRenderTexture(_alvoInterp); _alvoInterp = default; }
    }

    private void DescartarGpu()
    {
        if (!_gpuAtiva) return;
        if (FF1.Runtime.CamadaPc.Interpolar60 || IntermediariosGpu > 0)
            FF1.Runtime.Log.Info($"60 FPS: {IntermediariosGpu} quadros intermediários desenhados em {_vblankGpu} VBlanks.");
        _gpuAtiva = false;
        Rlgl.UnloadVertexArray(_vao);
        Rlgl.UnloadVertexBuffer(_vbo);
        Rlgl.UnloadTexture(_canonica);
        UnloadShader(_shaderGpu);
        UnloadRenderTexture(_alvo);
        if (_alvoInterp.Id != 0) UnloadRenderTexture(_alvoInterp);
    }

    // ------------------------------------------------------------------ shaders

    private const string VerticeGpuPs1 = """
        #version 330
        in vec3 vertexPosition;   // x, y na VRAM 1x (com fração), w = profundidade (1 = linear)
        in vec2 vertexTexCoord;   // u, v do PS1
        in vec3 vertexNormal;     // estado: texpage/bits, CLUT, janela de textura
        in vec4 vertexColor;      // r, g, b em 0..255
        out vec2 fragUv;
        out vec3 fragCor;
        flat out ivec3 fragEstado;
        uniform vec2 origem;       // T12.8: canto do alvo em pixels da VRAM 1x (0,0 na VRAM ampliada)
        uniform vec2 tamanhoAlvo;  // tamanho do alvo em pixels da VRAM 1x (1024x512 na VRAM ampliada)
        void main() {
            float w = vertexPosition.z;
            vec2 ndc = (vertexPosition.xy - origem) / tamanhoAlvo * 2.0 - 1.0;
            gl_Position = vec4(ndc * w, 0.0, w);
            fragUv = vertexTexCoord;
            fragCor = vertexColor.rgb;
            fragEstado = ivec3(vertexNormal + 0.5);
        }
        """;

    private const string FragmentoGpuPs1 = """
        #version 330
        in vec2 fragUv;
        in vec3 fragCor;
        flat in ivec3 fragEstado;
        uniform sampler2D vram;
        uniform sampler2D texturaHd;  // T12.10: substituta HD da textura do lote (unidade 1)
        uniform int usarHd;
        uniform vec4 recorteHd;
        uniform int escala;
        uniform ivec2 origemFrag;     // T12.8: origem do alvo (cópia da canônica no quadro intermediário)
        out vec4 finalColor;

        int palavra(ivec2 p) {
            vec4 t = texelFetch(vram, ivec2(p.x & 1023, p.y & 511), 0);
            return int(t.r * 255.0 + 0.5) | (int(t.a * 255.0 + 0.5) << 8);
        }

        vec3 cor15(ivec3 c) { return vec3(c) * (8.0 / 255.0); }

        void main() {
            int e = fragEstado.x;
            if ((e & 65536) != 0) {          // sincronizar: copia a canônica ampliada
                int t = palavra(ivec2(gl_FragCoord.xy) / escala + origemFrag);
                finalColor = vec4(cor15(ivec3(t & 31, (t >> 5) & 31, (t >> 10) & 31)), (t & 32768) != 0 ? 1.0 : 0.0);
                return;
            }
            bool texturizado = (e & 512) != 0;
            bool crua = (e & 1024) != 0;
            int modo = (e >> 11) & 3;
            bool semi = (e & 8192) != 0;
            int passe = (e >> 14) & 3;
            ivec3 m = ivec3(clamp(floor(fragCor + 0.0001), 0.0, 255.0));
            ivec3 canal;
            if (!texturizado) {
                canal = m >> 3;
            } else {
                int u = int(floor(fragUv.x)) & 255;
                int v = int(floor(fragUv.y)) & 255;
                int j = fragEstado.z;
                int mx = j & 31, my = (j >> 5) & 31, dx = (j >> 10) & 31, dy = (j >> 15) & 31;
                u = (u & ~(mx * 8)) | ((dx & mx) * 8);
                v = (v & ~(my * 8)) | ((dy & my) * 8);
                int tp = e & 511;
                int baseX = (tp & 15) * 64, baseY = ((tp >> 4) & 1) * 256, prof = (tp >> 7) & 3;
                int clut = fragEstado.y;
                int cx = (clut & 63) * 16, cy = (clut >> 6) & 511;
                int texel;
                if (prof == 0) {
                    int w = palavra(ivec2(baseX + u / 4, baseY + v));
                    texel = palavra(ivec2(cx + ((w >> ((u & 3) * 4)) & 15), cy));
                } else if (prof == 1) {
                    int w = palavra(ivec2(baseX + u / 2, baseY + v));
                    texel = palavra(ivec2(cx + ((w >> ((u & 1) * 8)) & 255), cy));
                } else {
                    texel = palavra(ivec2(baseX + u, baseY + v));
                }
                if (texel == 0) discard;
                bool texelSemi = (texel & 32768) != 0;
                if (passe == 1 && texelSemi) discard;
                if (passe == 2 && !texelSemi) discard;
                canal = ivec3(texel & 31, (texel >> 5) & 31, (texel >> 10) & 31);
                if (usarHd != 0) {
                    // Igual ao caminho CPU: vizinho mais próximo dentro do recorte.
                    ivec2 tam = textureSize(texturaHd, 0);
                    vec2 uvHd = fragUv - floor(fragUv / 256.0) * 256.0;
                    ivec2 p = clamp(ivec2((uvHd - recorteHd.xy) * vec2(tam) / recorteHd.zw), ivec2(0), tam - 1);
                    vec4 hd = texelFetch(texturaHd, p, 0);
                    int alfa = int(hd.a * 255.0 + 0.5);
                    ivec3 novo = ivec3(hd.rgb * 255.0 + 0.5) >> 3;
                    if (usarHd == 2) {
                        canal = (canal * (255 - alfa) + novo * alfa + 127) / 255;
                    } else {
                        if (alfa == 0) discard;
                        canal = novo;
                    }
                }
                if (!crua) canal = min(ivec3(31), (canal * m) >> 7);
            }
            if (semi && modo == 3) canal = canal >> 2;
            finalColor = vec4(cor15(canal), semi && modo == 0 ? 0.5 : 1.0);
        }
        """;
}
