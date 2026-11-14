using FF1.Psx;
using Raylib_cs;
using static Raylib_cs.Raylib;
using Vector2 = System.Numerics.Vector2;

namespace FF1.App;

public sealed class JanelaRaylib : IJanela, IDisposable
{
    private const int LarguraTextura = 640;
    private const int AlturaTextura = 512;
    private const int QuadrosAudio = 735;
    private const int CapacidadeAudioQuadros = 44100 * 2;
    private readonly Texture2D _textura;
    private readonly Color[] _pixels = new Color[LarguraTextura * AlturaTextura];
    private readonly AudioStream _audioStream;
    private readonly short[] _filaAudio = new short[CapacidadeAudioQuadros * 2];
    private readonly short[] _blocoAudio = new short[QuadrosAudio * 2];
    private int _inicioFilaAudio;
    private int _quadrosNaFilaAudio;
    private bool _disposed;

    public JanelaRaylib()
    {
        SetConfigFlags(ConfigFlags.ResizableWindow);
        InitWindow(960, 720, "Fighting Force 1 - C#");
        InitAudioDevice();
        SetAudioStreamBufferSizeDefault(QuadrosAudio);
        _audioStream = LoadAudioStream(44100, 16, 2);
        if (!IsAudioStreamValid(_audioStream))
            throw new InvalidOperationException("Não foi possível inicializar o fluxo de áudio Raylib.");
        PlayAudioStream(_audioStream);

        Image imagem = GenImageColor(LarguraTextura, AlturaTextura, Color.Black);
        _textura = LoadTextureFromImage(imagem);
        UnloadImage(imagem);
    }

    public bool DeveFechar => WindowShouldClose();

    public void ProcessarEventos()
    {
    }

    public bool ControleConectado(int porta) =>
        porta == 0 || (porta == 1 && IsGamepadAvailable(1));

    public void ApresentarQuadro(ushort[] vram, int x, int y, int largura, int altura,
                                 bool cor24Bits, bool exibicaoLigada)
    {
        Array.Fill(_pixels, Color.Black);
        int larguraVisivel = Math.Clamp(largura, 0, LarguraTextura);
        int alturaVisivel = Math.Clamp(altura, 0, AlturaTextura);

        if (exibicaoLigada)
        {
            if (cor24Bits)
                CopiarPixels24Bits(vram, x, y, larguraVisivel, alturaVisivel);
            else
                CopiarPixels15Bits(vram, x, y, larguraVisivel, alturaVisivel);
        }

        UpdateTexture(_textura, _pixels);
        BeginDrawing();
        ClearBackground(Color.Black);

        if (exibicaoLigada && larguraVisivel > 0 && alturaVisivel > 0)
        {
            int larguraJanela = GetScreenWidth();
            int alturaJanela = GetScreenHeight();
            if (larguraJanela > 0 && alturaJanela > 0)
            {
                float proporcaoJanela = (float)larguraJanela / alturaJanela;
                float larguraDestino;
                float alturaDestino;
                float destinoX;
                float destinoY;
                if (proporcaoJanela > 4f / 3f)
                {
                    alturaDestino = alturaJanela;
                    larguraDestino = alturaDestino * 4f / 3f;
                    destinoX = (larguraJanela - larguraDestino) / 2f;
                    destinoY = 0;
                }
                else
                {
                    larguraDestino = larguraJanela;
                    alturaDestino = larguraDestino * 3f / 4f;
                    destinoX = 0;
                    destinoY = (alturaJanela - alturaDestino) / 2f;
                }

                DrawTexturePro(
                    _textura,
                    new Rectangle(0, 0, larguraVisivel, alturaVisivel),
                    new Rectangle(destinoX, destinoY, larguraDestino, alturaDestino),
                    Vector2.Zero,
                    0,
                    Color.White);
            }
        }

        EndDrawing();
    }

    public ushort LerBotoes(int porta)
    {
        if (porta is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(porta));

        ushort botoes = 0;
        if (porta == 0)
        {
            DefinirBotao(ref botoes, 3, IsKeyDown(KeyboardKey.Enter));
            DefinirBotao(ref botoes, 4, IsKeyDown(KeyboardKey.Up));
            DefinirBotao(ref botoes, 5, IsKeyDown(KeyboardKey.Right));
            DefinirBotao(ref botoes, 6, IsKeyDown(KeyboardKey.Down));
            DefinirBotao(ref botoes, 7, IsKeyDown(KeyboardKey.Left));
            DefinirBotao(ref botoes, 8, IsKeyDown(KeyboardKey.One));
            DefinirBotao(ref botoes, 9, IsKeyDown(KeyboardKey.Two));
            DefinirBotao(ref botoes, 10, IsKeyDown(KeyboardKey.Q));
            DefinirBotao(ref botoes, 11, IsKeyDown(KeyboardKey.W));
            DefinirBotao(ref botoes, 12, IsKeyDown(KeyboardKey.S));
            DefinirBotao(ref botoes, 13, IsKeyDown(KeyboardKey.X));
            DefinirBotao(ref botoes, 14, IsKeyDown(KeyboardKey.Z));
            DefinirBotao(ref botoes, 15, IsKeyDown(KeyboardKey.A));
            DefinirBotao(ref botoes, 0, IsKeyDown(KeyboardKey.Backspace));
        }

        if (IsGamepadAvailable(porta))
        {
            DefinirBotao(ref botoes, 0, IsGamepadButtonDown(porta, GamepadButton.MiddleLeft));
            DefinirBotao(ref botoes, 1, IsGamepadButtonDown(porta, GamepadButton.LeftThumb));
            DefinirBotao(ref botoes, 2, IsGamepadButtonDown(porta, GamepadButton.RightThumb));
            DefinirBotao(ref botoes, 3, IsGamepadButtonDown(porta, GamepadButton.MiddleRight));
            DefinirBotao(ref botoes, 4, IsGamepadButtonDown(porta, GamepadButton.LeftFaceUp));
            DefinirBotao(ref botoes, 5, IsGamepadButtonDown(porta, GamepadButton.LeftFaceRight));
            DefinirBotao(ref botoes, 6, IsGamepadButtonDown(porta, GamepadButton.LeftFaceDown));
            DefinirBotao(ref botoes, 7, IsGamepadButtonDown(porta, GamepadButton.LeftFaceLeft));
            DefinirBotao(ref botoes, 8, IsGamepadButtonDown(porta, GamepadButton.LeftTrigger2));
            DefinirBotao(ref botoes, 9, IsGamepadButtonDown(porta, GamepadButton.RightTrigger2));
            DefinirBotao(ref botoes, 10, IsGamepadButtonDown(porta, GamepadButton.LeftTrigger1));
            DefinirBotao(ref botoes, 11, IsGamepadButtonDown(porta, GamepadButton.RightTrigger1));
            DefinirBotao(ref botoes, 12, IsGamepadButtonDown(porta, GamepadButton.RightFaceUp));
            DefinirBotao(ref botoes, 13, IsGamepadButtonDown(porta, GamepadButton.RightFaceRight));
            DefinirBotao(ref botoes, 14, IsGamepadButtonDown(porta, GamepadButton.RightFaceDown));
            DefinirBotao(ref botoes, 15, IsGamepadButtonDown(porta, GamepadButton.RightFaceLeft));
        }

        return botoes;
    }

    public void EnviarAudio(short[] amostras, int quadros)
    {
        ArgumentNullException.ThrowIfNull(amostras);
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (quadros < 0 || quadros > amostras.Length / 2)
            throw new ArgumentOutOfRangeException(nameof(quadros));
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

    public void Dispose()
    {
        if (_disposed)
            return;

        StopAudioStream(_audioStream);
        UnloadAudioStream(_audioStream);
        UnloadTexture(_textura);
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
                _pixels[linha * LarguraTextura + coluna] = new Color(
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
                _pixels[linha * LarguraTextura + coluna] = new Color(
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

    private static void DefinirBotao(ref ushort botoes, int bit, bool pressionado)
    {
        if (pressionado)
            botoes |= (ushort)(1 << bit);
    }
}
