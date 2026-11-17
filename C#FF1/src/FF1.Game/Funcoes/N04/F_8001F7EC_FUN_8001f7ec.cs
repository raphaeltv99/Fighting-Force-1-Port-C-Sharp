// PS1 0x8001F7EC  FUN_8001f7ec
// Traduzido de: referencia/GAME/8001F7EC_FUN_8001f7ec.c
// Projetil com raio (8x FUN_80031894): contador em +0x10; ao estourar, dispara o impacto
// (som 0x13, FUN_80031c50/FUN_80031cd8) e, conforme o estado original (0x260..0x265), cria um
// fragmento FUN_800167c4.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001F7EC)]
    public static uint FUN_8001f7ec(uint param_1, uint param_2, uint param_3, uint param_4)
    {
        int iVar5 = 0;
        if (param_4 != 0)
        {
            iVar5 = S16(param_4 + 0x38);
        }
        int iVar8 = S32(param_2);
        int iVar6 = S32(param_2 + 4);
        int iVar3 = S32(param_2 + 2 * 4);
        int iVar7 = S32(param_2 + 0xC);
        int iVar4 = 0;
        FUN_8001697c(0x361, S32(param_3), S32(param_3 + 4), S32(param_3 + 2 * 4));
        FUN_80056670(0x70, 0xFF, 0x1800);
        do
        {
            iVar4 = iVar4 + 1;
            FUN_80031894(U32(param_3), U32(param_3 + 4), U32(param_3 + 2 * 4), (short)iVar5);
        } while (iVar4 < 8);
        ushort uVar1 = unchecked((ushort)(S16(param_1 + 0x10) - 1));
        W16(param_1 + 0x10, uVar1);
        if ((int)((uint)uVar1 << 0x10) < 0)
        {
            W16(param_1 + 0xC, 0);
            W32(param_2, 0x37);
            iVar5 = 0;
            W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
            FUN_80056670(0x13, 0xFF, 0x1800);
            FUN_80031c50(0x37D, (uint)iVar6, 0xFFE00000u, (uint)iVar7);
            W32(0x800941A8u, 0x10);
            W32(0x80094190u, 4);
            do
            {
                iVar5 = iVar5 + 1;
                uint uVar2 = (uint)rand();
                FUN_80031cd8(unchecked((uVar2 & 3u) + 0x386u), (uint)iVar6, (uint)iVar3,
                             (uint)iVar7);
            } while (iVar5 < 8);
            if (iVar8 == 0x260)
            {
                iVar5 = (int)rand();
                FUN_800167c4(iVar5 % 3 + 0x24B, iVar6, 0, iVar7, 0);
            }
            if (iVar8 == 0x261)
            {
                FUN_800167c4(499, iVar6, 0, iVar7, 0);
            }
            if (iVar8 == 0x262)
            {
                FUN_800167c4(0x1F8, iVar6, 0, iVar7, 0);
            }
            if (iVar8 == 0x263)
            {
                FUN_800167c4(0x1F0, iVar6, 0, iVar7, 0);
            }
            if (iVar8 == 0x264)
            {
                FUN_800167c4(0x1F1, iVar6, 0, iVar7, 0);
            }
            if (iVar8 == 0x265)
            {
                FUN_800167c4(0x1F9, iVar6, 0, iVar7, 0);
            }
        }
        else
        {
            W16(param_2 + 0x16, 0x10);
        }
        return 1;
    }
}
