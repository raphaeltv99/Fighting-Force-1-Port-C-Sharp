// PS1 0x8004160C  FUN_8004160c
// Traduzido de: referencia/GAME/8004160C_FUN_8004160c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004160C)]
    public static void FUN_8004160c(uint param_1)   // param_1: uint*
    {
        short sVar1;
        int iVar2;

        sVar1 = S16(param_1 + 6 * 4);
        W16(param_1 + 6 * 4, sVar1 + 1);
        if (4 < ((short)(sVar1 + 1)))
        {
            W32(param_1, 0xFFFFFFFFu);
        }
        W32(param_1 + 1 * 4, (uint)(S16(param_1 + 4 * 4) * 0x4000) + U32(param_1 + 1 * 4));
        W32(param_1 + 2 * 4, (uint)((S16((uint)(((int)param_1) + 0x12))) * 0x4000) + U32(param_1 + 2 * 4));
        iVar2 = (int)((uint)(S16(param_1 + 5 * 4) * 0x4000) + U32(param_1 + 3 * 4));
        W32(param_1 + 3 * 4, iVar2);
        if (3 < S16(param_1 + 6 * 4))
        {
            FUN_800322c8((int)U32(param_1 + 1 * 4), iVar2, param_1);
        }
        if (0 < ((int)U32(param_1 + 2 * 4)))
        {
            W32(param_1, 0xFFFFFFFFu);
        }
        return;
    }
}
