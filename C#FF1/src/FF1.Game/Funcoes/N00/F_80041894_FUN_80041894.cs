// PS1 0x80041894  FUN_80041894
// Traduzido de: referencia/GAME/80041894_FUN_80041894.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80041894)]
    public static void FUN_80041894(uint param_1)   // param_1: uint*
    {
        short sVar1;
        ushort uVar2;

        sVar1 = (short)((S16((uint)(((int)param_1) + 0x16))) + 1);
        W16((uint)(((int)param_1) + 0x16), sVar1);
        if (0x1B < sVar1)
        {
            W32(param_1, 0xFFFFFFFFu);
        }
        if ((S16((uint)(((int)param_1) + 0x16))) == 0xB)
        {
            uVar2 = (ushort)rand();
            W16(param_1 + 4 * 4, (uVar2 & 0xF) - 8);
            uVar2 = (ushort)rand();
            W16(param_1 + 5 * 4, (uVar2 & 0xF) - 8);
        }
        W32(param_1 + 1 * 4, (uint)(S16(param_1 + 4 * 4) * 0x10000) + U32(param_1 + 1 * 4));
        W32(param_1 + 3 * 4, (uint)(S16(param_1 + 5 * 4) * 0x10000) + U32(param_1 + 3 * 4));
        uVar2 = (ushort)((S16((uint)(((int)param_1) + 0x1A))) - 0xD);
        W16((uint)(((int)param_1) + 0x1A), uVar2);
        W32(param_1 + 2 * 4, U32(param_1 + 2 * 4) - (uint)(((int)(((uint)uVar2) << 0x10)) >> 2));
        return;
    }
}
