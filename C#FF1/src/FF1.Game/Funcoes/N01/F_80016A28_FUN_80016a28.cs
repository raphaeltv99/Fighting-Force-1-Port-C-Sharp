// PS1 0x80016A28  FUN_80016a28
// Traduzido de: referencia/GAME/80016A28_FUN_80016a28.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80016A28)]
    public static void FUN_80016a28(uint param_1, int param_2, short param_3, int param_4, int param_5)   // param_1: short*
    {
        int iVar1;
        int iVar2;
        uint psVar3;   // short*
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        short sVar10;

        W16(param_1 + 8 * 2, param_3 + -1);
        W16(param_1 + 7 * 2, (short)param_2);
        W16(param_1 + 6 * 2, (short)param_4);
        sVar10 = (short)0;
        if ((((((uint)param_4 - 0xAu) < 2u) || (((uint)param_4 - 0xCu) < 2u)) || (param_4 == 0x15)) || (param_2 == 0x30D))
        {
            sVar10 = (short)1;
        }
        W16(param_1 + 5 * 2, sVar10);
        iVar7 = 0x7FFF;
        iVar5 = 0x7FFF;
        iVar8 = -0x8000;
        iVar6 = -0x8000;
        psVar3 = U32(U32(0x80081720 + (uint)(param_2 * 4)));
        iVar9 = S32(U32(0x80081720 + (uint)(param_2 * 4)) + 1 * 4);
        iVar4 = 0;
        if (0 < iVar9)
        {
            do
            {
                iVar1 = (int)S16(psVar3);
                iVar2 = iVar1;
                if (iVar6 < iVar1)
                {
                    iVar2 = (int)S16(psVar3);
                    iVar6 = iVar1;
                }
                if (iVar2 < iVar5)
                {
                    iVar5 = iVar2;
                }
                iVar1 = (int)S16(psVar3 + 2 * 2);
                iVar2 = iVar1;
                if (iVar8 < iVar1)
                {
                    iVar2 = (int)S16(psVar3 + 2 * 2);
                    iVar8 = iVar1;
                }
                if (iVar2 < iVar7)
                {
                    iVar7 = iVar2;
                }
                iVar4 = iVar4 + 1;
                psVar3 = psVar3 + 4 * 2;
            } while (iVar4 < iVar9);
        }
        iVar5 = iVar5 - param_5;
        iVar7 = iVar7 - param_5;
        iVar6 = iVar6 + param_5;
        iVar8 = iVar8 + param_5;
        if (iVar6 < 0x40)
        {
            iVar6 = 0x40;
        }
        if (-0x40 < iVar5)
        {
            iVar5 = -0x40;
        }
        if (iVar8 < 0x40)
        {
            iVar8 = 0x40;
        }
        if (-0x40 < iVar7)
        {
            iVar7 = -0x40;
        }
        if (sVar10 == 0)
        {
            W16(param_1, S16(param_1) + ((short)iVar5));
            W16(param_1 + 2 * 2, S16(param_1 + 2 * 2) + ((short)iVar6));
            W16(param_1 + 1 * 2, S16(param_1 + 1 * 2) + ((short)iVar7));
            W16(param_1 + 3 * 2, S16(param_1 + 3 * 2) + ((short)iVar8));
        }
        else if (sVar10 == 1)
        {
            W16(param_1, (short)((iVar6 - iVar5) >> 1));
            W16(param_1 + 1 * 2, (short)((iVar8 - iVar7) >> 1));
            if (S16(param_1) < 0)
            {
                do
                {
                    FUN_80061120();
                } while (true);
            }
        }
        W32(0x8009479C, S32(0x8009479C) + 1);
        return;
    }
}
