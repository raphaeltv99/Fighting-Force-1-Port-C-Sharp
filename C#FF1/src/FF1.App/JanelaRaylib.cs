#nullable enable
using FF1.Psx;
using Raylib_cs;
using static Raylib_cs.Raylib;
using Vector2 = System.Numerics.Vector2;

namespace FF1.App;

public sealed partial class JanelaRaylib : IJanela, IJanelaAltaResolucao, IJanelaRenderizacaoModerna,
    IProvedorTexturasHd, IDisposable
{
    private const int LarguraTexturaNativa = 640;
    private const int AlturaTexturaNativa = 512;
    private const int QuadrosAudio = 735;
    private const int CapacidadeAudioQuadros = 44100 * 2;
    private Texture2D _textura;
    private readonly Shader _shaderBicubico;
    private readonly bool _usarShaderBicubico;
    private readonly Shader _shaderFxaa;
    private readonly bool _usarShaderFxaa;
    private Color[] _pixels = Array.Empty<Color>();
    private int _larguraTextura;
    private int _alturaTextura;
    private readonly AudioStream _audioStream;
    private readonly ConfiguracaoControles _controles;
    private readonly ConfiguracaoVideo _video;
    private readonly string _pastaTrabalhoInicial;
    private readonly short[] _filaAudio = new short[CapacidadeAudioQuadros * 2];
    private readonly short[] _blocoAudio = new short[QuadrosAudio * 2];
    private int _inicioFilaAudio;
    private int _quadrosNaFilaAudio;
    private bool _disposed;

    public JanelaRaylib(ConfiguracaoUsuario? configuracao = null, string? pastaCatalogoTexturas = null)
    {
        _controles = configuracao?.Controles ?? new ConfiguracaoControles();
        _controles.Normalizar();
        _video = configuracao?.Video ?? new ConfiguracaoVideo();
        _video.Normalizar();
        _pastaTrabalhoInicial = Directory.GetCurrentDirectory();
        // T12.9: com a placa de vídeo a imagem ampliada fica na GPU; a textura de saída da CPU só precisa do
        // tamanho nativo (telas de 24 bits). Em 8x isso evita reservar 84 MB à toa.
        bool tentarGpu = _video.RenderizadorModerno && _video.EscalaInterna > 1 && pastaCatalogoTexturas == null;
        DimensionarSaidaCpu(tentarGpu ? 1 : _video.EscalaInterna);
        ConfigFlags flags = ConfigFlags.ResizableWindow;
        if (_video.RenderizadorModerno && _video.EscalaInterna is 2 or 3) flags |= ConfigFlags.Msaa4xHint;
        if (_video.VSync && !_video.SemLimiteParaMedicao) flags |= ConfigFlags.VSyncHint;
        if (_video.Modo == ModoTela.TelaCheia) flags |= ConfigFlags.FullscreenMode;
        if (_video.Modo == ModoTela.SemBorda) flags |= ConfigFlags.BorderlessWindowMode;
        SetConfigFlags(flags);
        InitWindow(_video.Largura, _video.Altura, "Fighting Force 1 - C#");
        // ESC não fecha o jogo (o padrão do Raylib fecharia): vira START do jogador 1 e abre o menu do jogo.
        // Fechar a janela pelo X continua voltando ao launcher.
        SetExitKey(KeyboardKey.Null);
        if (_video.Monitor < GetMonitorCount()) SetWindowMonitor(_video.Monitor);
        SetTargetFPS(_video.SemLimiteParaMedicao ? 0 : _video.LimiteFps);
        InitAudioDevice();
        SetAudioStreamBufferSizeDefault(QuadrosAudio);
        _audioStream = LoadAudioStream(44100, 16, 2);
        if (!IsAudioStreamValid(_audioStream))
            throw new InvalidOperationException("Não foi possível inicializar o fluxo de áudio Raylib.");
        PlayAudioStream(_audioStream);

        CriarTexturaSaida();
        _usarShaderBicubico = _video.Filtro == FiltroVideo.Bicubico;
        _usarShaderFxaa = _video.Filtro == FiltroVideo.Fxaa;
        if (_usarShaderBicubico)
        {
            _shaderBicubico = LoadShaderFromMemory(null, FragmentoBicubico);
            if (!IsShaderValid(_shaderBicubico))
                throw new InvalidOperationException("Não foi possível carregar o filtro bicúbico de vídeo.");
        }
        if (_usarShaderFxaa)
        {
            _shaderFxaa = LoadShaderFromMemory(null, FragmentoFxaa);
            if (!IsShaderValid(_shaderFxaa))
                throw new InvalidOperationException("Não foi possível carregar o filtro FXAA de vídeo.");
        }
        InicializarRenderizacaoModerna(pastaCatalogoTexturas);
        // T12.10: substituições HD para a placa de vídeo e para o ampliado em CPU.
        if (_catalogoTexturas == null && _video.TexturasHd && _video.EscalaInterna > 1)
            _catalogoTexturas = new CatalogoTexturasHd(_video, null);
        // T12.6: a placa de vídeo desenha a VRAM ampliada, exceto com um pacote de texturas HD instalado ou no
        // modo de catálogo (esses continuam no caminho antigo, com o desenho ampliado na CPU).
        if (tentarGpu)
        {
            try { InicializarGpu(); }
            catch (InvalidOperationException ex)
            {
                // T12.9: placa sem suporte (por exemplo, textura grande demais): o desenho ampliado vai para a CPU.
                FF1.Runtime.Log.Aviso($"Placa de vídeo indisponível ({ex.Message}); desenho ampliado na CPU.");
                LiberarGpuParcial();
                int escalaCpu = Math.Min(_video.EscalaInterna, ConfiguracaoVideo.EscalaMaximaCpu);
                FF1.Psx.Gpu.ConfigurarEscalaInterna(escalaCpu);
                UnloadTexture(_textura);
                DimensionarSaidaCpu(escalaCpu);
                CriarTexturaSaida();
            }
        }
        FF1.Runtime.Log.Info(_gpuAtiva ? $"Desenho ampliado {_video.EscalaInterna}x na placa de vídeo (T12.6)."
            : _video.EscalaInterna > 1 ? $"Desenho ampliado {_video.EscalaInterna}x na CPU." : "Desenho na resolução nativa (1x).");
    }

    private void DimensionarSaidaCpu(int escala)
    {
        _larguraTextura = LarguraTexturaNativa * escala;
        _alturaTextura = AlturaTexturaNativa * escala;
        _pixels = new Color[_larguraTextura * _alturaTextura];
    }

    private void CriarTexturaSaida()
    {
        Image imagem = GenImageColor(_larguraTextura, _alturaTextura, Color.Black);
        _textura = LoadTextureFromImage(imagem);
        UnloadImage(imagem);
        SetTextureFilter(_textura, _video.Filtro is FiltroVideo.Bilinear or FiltroVideo.Fxaa
            ? TextureFilter.Bilinear : TextureFilter.Point);
    }

    public bool DeveFechar => WindowShouldClose();

    public void ProcessarEventos() => ProcessarTeclasEstados();

    public bool ControleConectado(int porta)
    {
        ConfiguracaoJogador jogador = _controles.Obter(porta);
        return MapeadorControles.ControleDisponivel(jogador, IsGamepadAvailable(jogador.IndiceGamepad));
    }

    public void ApresentarQuadro(ushort[] vram, int x, int y, int largura, int altura,
                                 bool cor24Bits, bool exibicaoLigada)
    {
        Array.Fill(_pixels, Color.Black);
        int larguraVisivel = Math.Clamp(largura, 0, LarguraTexturaNativa);
        int alturaVisivel = Math.Clamp(altura, 0, AlturaTexturaNativa);

        if (exibicaoLigada)
        {
            if (cor24Bits)
                CopiarPixels24Bits(vram, x, y, larguraVisivel, alturaVisivel);
            else
                CopiarPixels15Bits(vram, x, y, larguraVisivel, alturaVisivel);
        }

        UpdateTexture(_textura, _pixels);
        _fonteCpu = (larguraVisivel, alturaVisivel);
        BeginDrawing();
        ClearBackground(Color.Black);

        if (exibicaoLigada && larguraVisivel > 0 && alturaVisivel > 0)
        {
            int larguraJanela = GetScreenWidth();
            int alturaJanela = GetScreenHeight();
            if (larguraJanela > 0 && alturaJanela > 0)
            {
                Rectangle destino = ApresentacaoVideo.CalcularDestino(larguraJanela, alturaJanela, _video);

                IniciarFiltroSaida();
                DrawTexturePro(
                    _textura,
                    new Rectangle(0, 0, larguraVisivel, alturaVisivel),
                    destino,
                    Vector2.Zero,
                    0,
                    Color.White);
                EncerrarFiltroSaida();
            }
        }

        DesenharMensagem();
        EndDrawing();
    }

    public void ApresentarQuadroAltaResolucao(ushort[] vram, int larguraVram, int alturaVram,
                                               int x, int y, int largura, int altura, bool exibicaoLigada)
    {
        ArgumentNullException.ThrowIfNull(vram);
        Array.Fill(_pixels, Color.Black);
        int larguraVisivel = Math.Clamp(largura, 0, _larguraTextura);
        int alturaVisivel = Math.Clamp(altura, 0, _alturaTextura);
        if (exibicaoLigada)
        {
            for (int linha = 0; linha < alturaVisivel; linha++)
            for (int coluna = 0; coluna < larguraVisivel; coluna++)
            {
                ushort pixel = vram[((y + linha) % alturaVram) * larguraVram + ((x + coluna) % larguraVram)];
                _pixels[linha * _larguraTextura + coluna] = Converter15Bits(pixel);
            }
        }

        UpdateTexture(_textura, _pixels);
        _fonteCpu = (larguraVisivel, alturaVisivel);
        BeginDrawing(); ClearBackground(Color.Black);
        if (exibicaoLigada && larguraVisivel > 0 && alturaVisivel > 0)
        {
            Rectangle destino = ApresentacaoVideo.CalcularDestino(GetScreenWidth(), GetScreenHeight(), _video);
            IniciarFiltroSaida();
            DrawTexturePro(_textura, new Rectangle(0, 0, larguraVisivel, alturaVisivel), destino,
                Vector2.Zero, 0, Color.White);
            EncerrarFiltroSaida();
        }
        DesenharMensagem();
        EndDrawing();
    }

    public ushort LerBotoes(int porta)
    {
        if (porta is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(porta));

        ConfiguracaoJogador jogador = _controles.Obter(porta);
        int gamepad = jogador.IndiceGamepad;
        ushort botoes = MapeadorControles.Ler(jogador, IsGamepadAvailable(gamepad),
            tecla => IsKeyDown((KeyboardKey)tecla),
            botao => IsGamepadButtonDown(gamepad, (GamepadButton)botao),
            GetGamepadAxisMovement(gamepad, GamepadAxis.LeftX),
            GetGamepadAxisMovement(gamepad, GamepadAxis.LeftY));
        return MapeadorControles.AplicarEscComoStart(botoes, porta, jogador, IsKeyDown(KeyboardKey.Escape));
    }

    public void EnviarAudio(short[] amostras, int quadros)
    {
        ArgumentNullException.ThrowIfNull(amostras);
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (quadros < 0 || quadros > amostras.Length / 2)
            throw new ArgumentOutOfRangeException(nameof(quadros));
        // Em automação acelerada, a emulação produz segundos de áudio antes que o dispositivo possa
        // consumi-los. A imagem e o estado continuam sendo processados; somente a saída de áudio é omitida.
        if (Plataforma.VelocidadeMaxima)
            return;
        if (quadros > CapacidadeAudioQuadros - _quadrosNaFilaAudio)
            throw new InvalidOperationException("A fila circular de áudio Raylib está cheia.");

        int fim = (_inicioFilaAudio + _quadrosNaFilaAudio) % CapacidadeAudioQuadros;
        for (int i = 0; i < quadros; i++)
        {
            int destino = (fim + i) % CapacidadeAudioQuadros;
            _filaAudio[destino * 2] = amostras[i * 2];
            _filaAudio[destino * 2 + 1] = amostras[i * 2 + 1];
        }
        _quadrosNaFilaAudio += quadros;

        if (IsAudioStreamProcessed(_audioStream) && _quadrosNaFilaAudio > 0)
            EnviarProximoBlocoAudio();
    }

    public void CapturarTela(string caminho)
    {
        string completo = Path.GetFullPath(caminho);
        Directory.CreateDirectory(Path.GetDirectoryName(completo)!);
        string nomeTemporario = $"ff1-captura-{Guid.NewGuid():N}.png";
        TakeScreenshot(nomeTemporario);
        string gerado = Path.Combine(_pastaTrabalhoInicial, nomeTemporario);
        File.Move(gerado, completo, true);
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        StopAudioStream(_audioStream);
        UnloadAudioStream(_audioStream);
        UnloadTexture(_textura);
        DescartarRenderizacaoModerna();
        _catalogoTexturas?.Dispose();
        _catalogoTexturas = null;
        DescartarGpu();
        if (_usarShaderBicubico) UnloadShader(_shaderBicubico);
        if (_usarShaderFxaa) UnloadShader(_shaderFxaa);
        CloseAudioDevice();
        CloseWindow();
        _disposed = true;
    }

    private void EnviarProximoBlocoAudio()
    {
        int quadros = Math.Min(QuadrosAudio, _quadrosNaFilaAudio);
        for (int i = 0; i < quadros; i++)
        {
            int origem = (_inicioFilaAudio + i) % CapacidadeAudioQuadros;
            _blocoAudio[i * 2] = _filaAudio[origem * 2];
            _blocoAudio[i * 2 + 1] = _filaAudio[origem * 2 + 1];
        }

        unsafe
        {
            fixed (short* amostras = _blocoAudio)
                UpdateAudioStream(_audioStream, amostras, quadros);
        }
        _inicioFilaAudio = (_inicioFilaAudio + quadros) % CapacidadeAudioQuadros;
        _quadrosNaFilaAudio -= quadros;
    }

    private void CopiarPixels15Bits(ushort[] vram, int x, int y, int largura, int altura)
    {
        for (int linha = 0; linha < altura; linha++)
        {
            for (int coluna = 0; coluna < largura; coluna++)
            {
                ushort pixel = vram[(y + linha) * 1024 + x + coluna];
                _pixels[linha * _larguraTextura + coluna] = new Color(
                    (byte)((pixel & 0x1F) << 3),
                    (byte)(((pixel >> 5) & 0x1F) << 3),
                    (byte)(((pixel >> 10) & 0x1F) << 3),
                    (byte)255);
            }
        }
    }

    private void CopiarPixels24Bits(ushort[] vram, int x, int y, int largura, int altura)
    {
        for (int linha = 0; linha < altura; linha++)
        {
            int inicioLinha = (y + linha) * 2048 + x * 2;
            for (int coluna = 0; coluna < largura; coluna++)
            {
                int inicioPixel = inicioLinha + coluna * 3;
                _pixels[linha * _larguraTextura + coluna] = new Color(
                    LerByteVram(vram, inicioPixel),
                    LerByteVram(vram, inicioPixel + 1),
                    LerByteVram(vram, inicioPixel + 2),
                    (byte)255);
            }
        }
    }

    private static byte LerByteVram(ushort[] vram, int deslocamento)
    {
        ushort palavra = vram[deslocamento >> 1];
        return (byte)((deslocamento & 1) == 0 ? palavra : palavra >> 8);
    }

    private static Color Converter15Bits(ushort pixel) => new(
        (byte)((pixel & 0x1F) << 3),
        (byte)(((pixel >> 5) & 0x1F) << 3),
        (byte)(((pixel >> 10) & 0x1F) << 3),
        (byte)255);

    private void IniciarFiltroSaida()
    {
        if (_usarShaderBicubico) BeginShaderMode(_shaderBicubico);
        else if (_usarShaderFxaa) BeginShaderMode(_shaderFxaa);
    }

    private void EncerrarFiltroSaida()
    {
        if (_usarShaderBicubico || _usarShaderFxaa) EndShaderMode();
    }

    private const string FragmentoBicubico = """
        #version 330
        in vec2 fragTexCoord;
        in vec4 fragColor;
        uniform sampler2D texture0;
        uniform vec4 colDiffuse;
        out vec4 finalColor;

        float pesoCubic(float x) {
            x = abs(x);
            if (x <= 1.0) return 1.5*x*x*x - 2.5*x*x + 1.0;
            if (x < 2.0) return -0.5*x*x*x + 2.5*x*x - 4.0*x + 2.0;
            return 0.0;
        }

        void main() {
            vec2 tamanho = vec2(textureSize(texture0, 0));
            vec2 pixel = fragTexCoord * tamanho - vec2(0.5);
            vec2 base = floor(pixel);
            vec2 fracao = pixel - base;
            vec4 cor = vec4(0.0);
            float soma = 0.0;
            for (int y = -1; y <= 2; y++) {
                for (int x = -1; x <= 2; x++) {
                    float peso = pesoCubic(float(x) - fracao.x) * pesoCubic(float(y) - fracao.y);
                    vec2 uv = (base + vec2(x, y) + vec2(0.5)) / tamanho;
                    cor += texture(texture0, uv) * peso;
                    soma += peso;
                }
            }
            finalColor = clamp(cor / max(soma, 0.0001), 0.0, 1.0) * colDiffuse * fragColor;
        }
        """;

    private const string FragmentoFxaa = """
        #version 330
        in vec2 fragTexCoord;
        in vec4 fragColor;
        uniform sampler2D texture0;
        uniform vec4 colDiffuse;
        out vec4 finalColor;

        float luma(vec3 cor) { return dot(cor, vec3(0.299, 0.587, 0.114)); }

        void main() {
            vec2 passo = 1.0 / vec2(textureSize(texture0, 0));
            vec3 centro = texture(texture0, fragTexCoord).rgb;
            float m = luma(centro);
            float n = luma(texture(texture0, fragTexCoord + vec2(0.0, -passo.y)).rgb);
            float s = luma(texture(texture0, fragTexCoord + vec2(0.0,  passo.y)).rgb);
            float o = luma(texture(texture0, fragTexCoord + vec2(-passo.x, 0.0)).rgb);
            float l = luma(texture(texture0, fragTexCoord + vec2( passo.x, 0.0)).rgb);
            float minimo = min(m, min(min(n, s), min(o, l)));
            float maximo = max(m, max(max(n, s), max(o, l)));
            float contraste = maximo - minimo;
            if (contraste < max(0.0312, maximo * 0.125)) {
                finalColor = vec4(centro, 1.0) * colDiffuse * fragColor;
                return;
            }
            vec2 direcao = vec2(-(n - s), o - l);
            float reducao = max((n + s + o + l) * 0.03125, 0.0078125);
            float inverso = 1.0 / (min(abs(direcao.x), abs(direcao.y)) + reducao);
            direcao = clamp(direcao * inverso, vec2(-8.0), vec2(8.0)) * passo;
            vec3 a = 0.5 * (texture(texture0, fragTexCoord + direcao * (1.0/3.0 - 0.5)).rgb
                           + texture(texture0, fragTexCoord + direcao * (2.0/3.0 - 0.5)).rgb);
            vec3 b = a * 0.5 + 0.25 * (texture(texture0, fragTexCoord + direcao * -0.5).rgb
                                      + texture(texture0, fragTexCoord + direcao * 0.5).rgb);
            float lb = luma(b);
            finalColor = vec4(lb < minimo || lb > maximo ? a : b, 1.0) * colDiffuse * fragColor;
        }
        """;

}
