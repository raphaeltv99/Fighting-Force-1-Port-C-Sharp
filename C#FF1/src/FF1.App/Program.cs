// Ponto de entrada do porte de Fighting Force 1 (PS1, SLUS-00433) para C#.
// O conteúdo real é escrito na fase 8 (Boot) — por enquanto só identifica o programa.
namespace FF1.App;

public static class Program
{
    public static int Main(string[] args)
    {
        Console.WriteLine("Fighting Force 1 (SLUS-00433) - porte C#. Ainda sem boot (fase 8).");
        return 0;
    }
}
