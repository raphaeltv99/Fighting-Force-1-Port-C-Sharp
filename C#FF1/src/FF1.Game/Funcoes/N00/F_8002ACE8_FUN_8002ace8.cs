// PS1 0x8002ACE8  FUN_8002ace8
// Traduzido de: referencia/GAME/8002ACE8_FUN_8002ace8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002ACE8)]
    public static void FUN_8002ace8(uint param_1)   // param_1: uint*
    {
        ushort uVar1;
        short sVar2;

        if ((S16((uint)(((int)param_1) + 0x16))) == 0)
        {
            uVar1 = (ushort)rand();
            W16((uint)(((int)param_1) + 0x1A), uVar1 & 3);
        }
        sVar2 = (short)((S16((uint)(((int)param_1) + 0x16))) + 1);
        W16((uint)(((int)param_1) + 0x16), sVar2);
        if (sVar2 == 0x10)
        {
            W32(param_1, 0xFFFFFFFFu);
        }
        uVar1 = (ushort)((S16((uint)(((int)param_1) + 0x1A))) + 1);
        W16((uint)(((int)param_1) + 0x1A), uVar1);
        W32(param_1 + 2 * 4, U32(param_1 + 2 * 4) - (uint)(((int)(((uint)uVar1) << 0x10)) >> 1));
        return;
    }
}
