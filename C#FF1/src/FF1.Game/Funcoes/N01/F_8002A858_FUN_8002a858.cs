// PS1 0x8002A858  FUN_8002a858
// Traduzido de: referencia/GAME/8002A858_FUN_8002a858.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002A858)]
    public static void FUN_8002a858()
    {
        if (S32(0x80094004) < 0x10000000)
        {
            FUN_80010b18((uint)S32(0x80081CC0), 0u, 0);
        }
        return;
    }
}
