// PS1 0x800544E4  FUN_800544e4
// Traduzido de: referencia/GAME/800544E4_FUN_800544e4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800544E4)]
    public static void FUN_800544e4(int param_1)
    {
        int iVar1;

        if ((S32(0x800B43BC + (uint)(param_1 * 0xF4)) == 1) && ((iVar1 = S32(0x800B43C0 + (uint)(param_1 * 0xF4))) != -1))
        {
            FUN_800483bc(param_1, (int)(U32(0x800B4340 + (uint)((iVar1 * 0x3D) * 4))), (int)(U32(0x800B4348 + (uint)((iVar1 * 0x3D) * 4))));
        }
        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
        {
            FUN_80053558(param_1);
        }
        return;
    }
}
