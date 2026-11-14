using FF1.Psx;
using Raylib_cs;
using static Raylib_cs.Raylib;
using Vector2 = System.Numerics.Vector2;

namespace FF1.App;

public sealed class JanelaRaylib : IJanela, IDisposable
{
    private const int LarguraTextura = 640;
    private const int AlturaTextura = 512;
    private readonly Texture2D _textura;
    private readonly Color[] _pixels = new Color[LarguraTextura * AlturaTextura];
    private bool _disposed;

    public JanelaRaylib()
    {
        SetConfigFlags(ConfigFlags.ResizableWindow);
        InitWindow(960, 720, "Fighting Force 1 - C#");
        InitAudioDevice();

        Image imagem = GenImageColor(LarguraTextura, AlturaTextura, Color.Black);
        _textura = LoadTextureFromImage(imagem);
        UnloadImage(imagem);
    }

    public bool DeveFechar => WindowShouldClose();

    public void ProcessarEventos()
    {
    }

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

    public ushort LerBotoes(int porta) => 0;

    public void EnviarAudio(short[] amostras, int quadros)
    {
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        UnloadTexture(_textura);
        CloseAudioDevice();
        CloseWindow();
        _disposed = true;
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
}
