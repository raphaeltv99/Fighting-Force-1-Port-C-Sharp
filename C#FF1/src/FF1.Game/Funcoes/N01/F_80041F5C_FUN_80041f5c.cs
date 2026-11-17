// PS1 0x80041F5C  FUN_80041f5c
// Traduzido de: referencia/GAME/80041F5C_FUN_80041f5c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80041F5C)]
    public static void FUN_80041f5c(int param_1, uint param_2, uint param_3)
    {
        short sVar1;
        short sVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        uint uVar6;

        iVar5 = ((int)(((uint)(U16((uint)(param_1 + 0x10)))) << 0x10)) >> 0x15;
        sVar1 = S16((uint)(param_1 + 0x12));
        sVar2 = S16((uint)(param_1 + 0x14));
        iVar3 = FUN_8001614c((int)(S16((uint)(param_1 + 6))), (int)(S16((uint)(param_1 + 0xE))), (int)param_2, (int)param_3);
        iVar3 = iVar3 + (iVar5 * -0x20);
        if ((((uint)iVar3 + 0x2000u) & 0xFFFFu) < 0x4001u)
        {
            iVar4 = iVar3 * 0x10000;
            if (0x1000 < ((short)iVar3))
            {
                iVar3 = 0x1000;
                iVar4 = 0x10000000;
            }
            iVar3 = iVar3 << 0x10;
            if ((iVar4 >> 0x10) < -0x1000)
            {
                iVar3 = -0x10000000;
            }
            iVar4 = ((int)sVar2) - ((((int)sVar2) + (iVar3 >> 0x10)) >> 4);
            iVar3 = S32(0x800941A0) + -0xC00;
            uVar6 = (uint)((iVar5 - (iVar4 >> 8)) & 0x7FF);
            if (0xC00 < iVar3)
            {
                iVar3 = 0xC00;
            }
            iVar5 = ((int)sVar1) + (((iVar3 * 4) - ((int)sVar1)) >> 4);
            iVar3 = ((int)(((uint)U16(0x800802D0 + ((uint)(iVar5 >> 4) & 0xFFEu))) << 0x10)) >> 0x17;
            W32((uint)(param_1 + 4), (iVar3 * ((int)S16(0x800802D0 + uVar6 * 2))) + (S32((uint)(param_1 + 4))));
            W32((uint)(param_1 + 0xC), (S32((uint)(param_1 + 0xC))) - (iVar3 * ((int)S16(0x800806D0 + uVar6 * 2))));
            W16((uint)(param_1 + 0x10), (short)(uVar6 << 5));
            W16((uint)(param_1 + 0x12), (short)iVar5);
            W16((uint)(param_1 + 0x14), (short)iVar4);
        }
        else
        {
            W16((uint)(param_1 + 0x10), (S16((uint)(param_1 + 0x10))) + ((short)((iVar3 * 0x10000) >> 0x14)));
        }
        return;
    }
}
