// PS1 0x800164CC  FUN_800164cc
// Traduzido de: referencia/GAME/800164CC_FUN_800164cc.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800164CC)]
    public static int FUN_800164cc(uint param_1)
    {
        int iVar1;
        uint uVar2;
        uint uVar3;

        uVar3 = 0x80000000u;
        if (param_1 == 0u)
        {
            iVar1 = 0;
        }
        else
        {
            iVar1 = 0x1F;
            do
            {
                uVar2 = uVar3 & param_1;
                uVar3 = (uint)(((int)uVar3) >> 1);
                if (uVar2 != 0u)
                {
                    break;
                }
                iVar1 = iVar1 + -1;
            } while (uVar3 != 0u);
            uVar3 = (uint)((iVar1 >> 1) | (1 << (int)((uint)(iVar1 >> 1) & 0x1Fu)));
            if (uVar3 == 0u)
            {
                trap(0x1C00u);
            }
            if ((uVar3 == 0xFFFFFFFFu) && (param_1 == 0x80000000u))
            {
                trap(0x1800u);
            }
            iVar1 = ((int)(uVar3 + (uint)(((int)param_1) / ((int)uVar3)))) >> 1;
            if (iVar1 == 0)
            {
                trap(0x1C00u);
            }
            if ((iVar1 == -1) && (param_1 == 0x80000000u))
            {
                trap(0x1800u);
            }
            iVar1 = (iVar1 + (((int)param_1) / iVar1)) >> 1;
            if (iVar1 == 0)
            {
                trap(0x1C00u);
            }
            if ((iVar1 == -1) && (param_1 == 0x80000000u))
            {
                trap(0x1800u);
            }
            iVar1 = (iVar1 + (((int)param_1) / iVar1)) >> 1;
            if (iVar1 == 0)
            {
                trap(0x1C00u);
            }
            if ((iVar1 == -1) && (param_1 == 0x80000000u))
            {
                trap(0x1800u);
            }
            iVar1 = (iVar1 + (((int)param_1) / iVar1)) >> 1;
        }
        return iVar1;
    }
}
