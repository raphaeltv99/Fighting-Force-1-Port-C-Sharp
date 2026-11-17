// PS1 0x800226C4  FUN_800226c4
// Traduzido de: referencia/GAME/800226C4_FUN_800226c4.c
// Ao fim do contador de param_1+0x10 vira 0x37 e solta 8+4 estilhacos 0x38A..0x38D e doze quadros
// 0x2F6..0x301 (quatro posicoes em tres alturas) para o efeito de explosao.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800226C4)]
    public static uint FUN_800226c4(uint param_1, uint param_2, uint param_3, uint param_4)
    {
        W16(param_2 + 0x16, 8);
        FUN_8001697c(0x361, S32(param_3), S32(param_3 + 4), S32(param_3 + 2 * 4));
        FUN_80056670(0x85, 0xA0, 0x1800);
        ushort uVar1 = unchecked((ushort)(S16(param_1 + 0x10) - 1));
        W16(param_1 + 0x10, uVar1);
        if ((int)((uint)uVar1 << 0x10) < 0)
        {
            W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
            FUN_80056670(0x74, 0xFF, 0x1800);
            FUN_80056670(0x13, 0x60, 0x1800);
            W16(param_1 + 0x10, 0);
            W16(param_1 + 0xC, 0);
            int iVar8 = S32(param_2 + 4);
            int iVar9 = S32(param_2 + 0xC);
            int iVar5 = 0;
            W32(param_2, 0x37);
            W32(0x800941A8u, 8);
            W16(param_2 + 0x16, 0);
            W16(param_2 + 0x1A, 0);
            W32(0x80094190u, 4);
            do
            {
                iVar5 = iVar5 + 1;
                uint uVar2 = (uint)rand();
                uint uVar3 = (uint)rand();
                uint uVar4 = (uint)rand();
                FUN_80031da8((int)((uVar2 & 3u) + 0x38Au),
                             unchecked(iVar8 + (int)(((uVar3 & 0x1FFu) - 0x100u) * 0x10000u)),
                             unchecked((int)(0u - (uVar4 & 0x7Fu) * 0x10000u)), iVar9, 0);
            } while (iVar5 < 8);
            iVar5 = 0;
            do
            {
                iVar5 = iVar5 + 1;
                uint uVar2 = (uint)rand();
                uint uVar3 = (uint)rand();
                uint uVar4 = (uint)rand();
                FUN_80031da8((int)((uVar2 & 3u) + 0x38Au),
                             unchecked(iVar8 + (int)(((uVar3 & 0x1FFu) - 0x100u) * 0x10000u)),
                             unchecked((int)(0u - (uVar4 & 0x7Fu) * 0x10000u)), iVar9, 0x400);
            } while (iVar5 < 4);
            int iVar7 = unchecked(iVar9 + -0x2000000);
            FUN_800168bc(0x2F6, iVar8, unchecked((int)0xFE000000u), iVar7, 0);
            int iVar6 = unchecked(iVar9 + -0xC00000);
            FUN_800168bc(0x2F7, iVar8, unchecked((int)0xFE000000u), iVar6, 0);
            iVar5 = unchecked(iVar9 + 0xC00000);
            FUN_800168bc(0x2F8, iVar8, unchecked((int)0xFE000000u), iVar5, 0);
            iVar9 = unchecked(iVar9 + 0x2000000);
            FUN_800168bc(0x2F9, iVar8, unchecked((int)0xFE000000u), iVar9, 0);
            FUN_800168bc(0x2FA, iVar8, unchecked((int)0xFF000000u), iVar7, 0);
            FUN_800168bc(0x2FB, iVar8, unchecked((int)0xFF000000u), iVar6, 0);
            FUN_800168bc(0x2FC, iVar8, unchecked((int)0xFF000000u), iVar5, 0);
            FUN_800168bc(0x2FD, iVar8, unchecked((int)0xFF000000u), iVar9, 0);
            FUN_800168bc(0x2FE, iVar8, 0, iVar7, 0);
            FUN_800168bc(0x2FF, iVar8, 0, iVar6, 0);
            FUN_800168bc(0x300, iVar8, 0, iVar5, 0);
            FUN_800168bc(0x301, iVar8, 0, iVar9, 0);
        }
        return 1;
    }
}
