// PS1 0x8004EC94  FUN_8004ec94
// Traduzido de: referencia/GAME/8004EC94_FUN_8004ec94.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004EC94)]
    public static void FUN_8004ec94(int param_1)
    {
        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
        {
            FUN_8004f084(param_1);
        }
        return;
    }
}
