// PS1 0x8002EE60  FUN_8002ee60
// Traduzido de: referencia/GAME/8002EE60_FUN_8002ee60.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002EE60)]
    public static void FUN_8002ee60(int param_1)
    {
        ushort uVar1;
        int iVar2;
        ushort uVar3;

        uVar3 = (ushort)((U16((uint)(param_1 + 0x10))) >> 5);
        if (((U16((uint)(param_1 + 0x16))) & 0x3F) == 0)
        {
            FUN_80016654(0x23F, (int)(U32((uint)(param_1 + 4))), (int)(U32((uint)(param_1 + 8))), (int)(U32((uint)(param_1 + 0xC))));
        }
        if ((S16((uint)(param_1 + 0x16))) == 0)
        {
            uVar1 = (ushort)rand();
            W16((uint)(param_1 + 0x1A), (uVar1 & 0x1F) + 0x100);
        }
        W32((uint)(param_1 + 4), ((((int)((short)(U16(0x800802D0 + (uint)(uVar3 * 2))))) * ((int)(S16((uint)(param_1 + 0x1A))))) >> 3) + (S32((uint)(param_1 + 4))));
        W32((uint)(param_1 + 0xC), (S32((uint)(param_1 + 0xC))) - ((((int)((short)(U16(0x800806D0 + (uint)(uVar3 * 2))))) * ((int)(S16((uint)(param_1 + 0x1A))))) >> 3));
        uVar3 = (ushort)((S16((uint)(param_1 + 0x16))) + 0x20);
        W16((uint)(param_1 + 0x16), uVar3);
        iVar2 = (int)(((uint)(U16((uint)(param_1 + 0x12)))) + (uint)(((int)(((uint)uVar3) << 0x10)) >> 0x11));
        W16((uint)(param_1 + 0x12), (short)iVar2);
        if (0x5000 < ((iVar2 * 0x10000) >> 0x10))
        {
            W16((uint)(param_1 + 0x12), (ushort)0x5000);
        }
        iVar2 = ((S16((uint)(param_1 + 0x16))) * 0x200) + (S32((uint)(param_1 + 8)));
        W32((uint)(param_1 + 8), iVar2);
        if (-0x2600000 < iVar2)
        {
            W32((uint)(param_1 + 8), 0xFDA00000u);
            W16((uint)(param_1 + 0x12), (ushort)0x5000);
        }
        uVar3 = (ushort)((S16((uint)(param_1 + 0x1A))) - 0x10);
        W16((uint)(param_1 + 0x1A), uVar3);
        if (((int)(((uint)uVar3) << 0x10)) < 0)
        {
            W16((uint)(param_1 + 0x1A), (ushort)0);
        }
        return;
    }
}
