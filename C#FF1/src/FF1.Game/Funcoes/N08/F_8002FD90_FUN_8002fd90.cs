// PS1 0x8002FD90  FUN_8002fd90
// Traduzido de: referencia/GAME/8002FD90_FUN_8002fd90.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002FD90)]
    public static uint FUN_8002fd90(uint param_1, int param_2)   // param_1: int*
    {
        short sVar1;
        short sVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;

        sVar1 = (short)(U16(0x800802D0 + (uint)((U16(param_1 + 4 * 4) >> 5) * 2)));
        sVar2 = (short)(U16(0x800806D0 + (uint)((U16(param_1 + 4 * 4) >> 5) * 2)));
        iVar4 = S32(param_1 + 1 * 4);
        iVar5 = S32(param_1 + 3 * 4);
        iVar6 = 0;
        while (true)
        {
            iVar3 = FUN_800199ac(iVar4, iVar5);
            if (-1 < iVar3)
            {
                if ((4u < ((uint)S32(param_1) - 0x1F3u)) && (1u < ((uint)S32(param_1) - 0x1F8u)))
                {
                    FUN_80031c50(0x37Eu, (uint)S32(param_1 + 1 * 4), (uint)S32(param_1 + 2 * 4), (uint)S32(param_1 + 3 * 4));
                }
                FUN_8001f004(iVar3, param_1);
                return 1u;
            }
            iVar3 = weap_enemy(iVar4, iVar5, (int)param_1);
            if ((-1 < iVar3) && (iVar3 != param_2))
            {
                break;
            }
            iVar4 = iVar4 + (sVar1 * 0x80);
            iVar5 = iVar5 + (sVar2 * -0x80);
            W32(param_1 + 1 * 4, iVar4);
            iVar6 = iVar6 + 1;
            W32(param_1 + 3 * 4, iVar5);
            if (0x3F < iVar6)
            {
                return 0u;
            }
        }
        if ((4u < ((uint)S32(param_1) - 0x1F3u)) && (1u < ((uint)S32(param_1) - 0x1F8u)))
        {
            FUN_80031c50(0x37Eu, (uint)iVar4, (uint)S32(param_1 + 2 * 4), (uint)iVar5);
        }
        FUN_800322c8(iVar4, iVar5, param_1);
        return 1u;
    }
}
