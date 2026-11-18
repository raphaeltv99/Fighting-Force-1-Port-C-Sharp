// PS1 0x80053DD0  FUN_80053dd0
// Traduzido de: referencia/GAME/80053DD0_FUN_80053dd0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80053DD0)]
    public static void FUN_80053dd0(int param_1)
    {
        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
        {
            FUN_80053558(param_1);
        }
        return;
    }
}
