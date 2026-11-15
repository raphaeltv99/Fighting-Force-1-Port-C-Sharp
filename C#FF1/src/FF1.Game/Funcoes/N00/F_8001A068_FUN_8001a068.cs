// PS1 0x8001A068  FUN_8001a068
// Traduzido de: referencia/GAME/8001A068_FUN_8001a068.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001A068)]
    public static uint FUN_8001a068(int param_1, int param_2)
    {
        return U32((uint)((param_2 * 4) + param_1));
    }
}
