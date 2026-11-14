// PS1 0x8006E41C  GetTPage
// Traduzido de: referencia/GAME/8006E41C_GetTPage.c
namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x8006E41C)]
    public static uint GetTPage(uint param_1, uint param_2, uint param_3, uint param_4)
    {
        int iVar1 = GetGraphType();
        uint uVar2;
        uint uVar3;

        if (iVar1 != 1)
        {
            iVar1 = GetGraphType();
            if (iVar1 != 2)
            {
                uVar3 = ((param_1 & 3) << 7)
                    | ((param_2 & 3) << 5)
                    | ((param_4 & 0x100) >> 4)
                    | ((param_3 & 0x3FF) >> 6);
                uVar2 = (param_4 & 0x200) << 2;
                goto LAB_8006e4c0;
            }
        }
        uVar3 = ((param_1 & 3) << 9)
            | ((param_2 & 3) << 7)
            | ((param_4 & 0x300) >> 3);
        uVar2 = (param_3 & 0x3FF) >> 6;
    LAB_8006e4c0:
        return uVar3 | uVar2;
    }
}
