// Ponto de entrada do porte de Fighting Force 1 (PS1, SLUS-00433) para C#.
// O conteúdo real é escrito na fase 8 (Boot) — por enquanto só identifica o programa.
using FF1.Psx;

namespace FF1.App;

public static class Program
{
    public static int Main(string[] args)
    {
        if (args.Contains("--teste-janela", StringComparer.Ordinal))
        {
            using var janela = new JanelaRaylib();
            var vram = new ushort[1024 * 512];
            for (int y = 0; y < 512; y++)
            {
                ushort cor = y < 512 / 3 ? (ushort)0x001F
                    : y < 2 * 512 / 3 ? (ushort)0x03E0
                    : (ushort)0x7C00;
                for (int x = 0; x < 1024; x++)
                    vram[y * 1024 + x] = cor;
            }

            while (!janela.DeveFechar)
            {
                janela.ProcessarEventos();
                if (!janela.DeveFechar)
                    janela.ApresentarQuadro(vram, 0, 0, 640, 512, false, true);
            }
            return 0;
        }

        Console.WriteLine("Fighting Force 1 (SLUS-00433) - porte C#. Ainda sem boot (fase 8).");
        return 0;
    }
}
