// PS1 0x80021910  FUN_80021910
// Traduzido de: referencia/GAME/80021910_FUN_80021910.c
// Ao fim do contador de param_1+0x10 vira 0x80 e solta 8+4 estilhacos 0x38A..0x38D (velocidade
// 0x200/0x600 conforme o sinal de param_2[1]) e oito quadros 0x81..0x83 em duas fileiras.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80021910)]
    public static uint FUN_80021910(uint param_1, uint param_2, uint param_3, uint param_4)
    {
        W16(param_2 + 0x16, 8);
        FUN_8001697c(0x361, S32(param_3), S32(param_3 + 4), S32(param_3 + 2 * 4));
        FUN_80056670(0x75, 0xFF, 0x1800);
        FUN_80056670(0x85, 0xA0, 0x1800);
        ushort uVar1 = unchecked((ushort)(S16(param_1 + 0x10) - 1));
        W16(param_1 + 0x10, uVar1);
        if ((int)((uint)uVar1 << 0x10) < 0)
        {
            W16(param_1 + 0x10, 0);
            W16(param_1 + 0xC, 0);
            W32(param_2, 0x80);
            W16(param_2 + 0x16, 0);
            W16(param_2 + 0x1A, 0);
            W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
            FUN_80056670(0x74, 0xFF, 0x1800);
            FUN_80056670(0x13, 0x60, 0x1800);
            W32(0x800941A8u, 8);
            W32(0x80094190u, 4);
            uint uVar6 = 0x200;
            if (S32(param_2 + 4) < 0)
            {
                uVar6 = 0x600;
            }
            int iVar5 = 0;
            do
            {
                iVar5 = iVar5 + 1;
                uint uVar2 = (uint)rand();
                uint uVar3 = (uint)rand();
                uint uVar4 = (uint)rand();
                FUN_80031da8((int)((uVar2 & 3u) + 0x38Au), unchecked((int)U32(param_2 + 4)),
                             unchecked((int)(0u - (uVar3 & 0x7Fu) * 0x10000u)),
                             unchecked(S32(param_2 + 0xC) + (int)(((uVar4 & 0x1FFu) - 0x100u) * 0x10000u)),
                             (short)uVar6);
            } while (iVar5 < 8);
            iVar5 = 0;
            do
            {
                iVar5 = iVar5 + 1;
                uint uVar2 = (uint)rand();
                uint uVar3 = (uint)rand();
                uint uVar4 = (uint)rand();
                FUN_80031da8((int)((uVar2 & 3u) + 0x38Au), unchecked((int)U32(param_2 + 4)),
                             unchecked((int)(0u - (uVar3 & 0x7Fu) * 0x10000u)),
                             unchecked(S32(param_2 + 0xC) + (int)(((uVar4 & 0x1FFu) - 0x100u) * 0x10000u)),
                             (short)(uVar6 ^ 0x400u));
            } while (iVar5 < 4);
            FUN_800168bc(0x82, unchecked((int)U32(param_2 + 4)), unchecked(S32(param_2 + 2 * 4) + -0x5C0000), unchecked(S32(param_2 + 0xC) + -0x1200000), 0);
            FUN_800168bc(0x81, unchecked((int)U32(param_2 + 4)), unchecked(S32(param_2 + 2 * 4) + -0x5C0000), unchecked(S32(param_2 + 0xC) + -0x600000), 0);
            FUN_800168bc(0x81, unchecked((int)U32(param_2 + 4)), unchecked(S32(param_2 + 2 * 4) + -0x5C0000), unchecked(S32(param_2 + 0xC) + 0x600000), 0);
            FUN_800168bc(0x83, unchecked((int)U32(param_2 + 4)), unchecked(S32(param_2 + 2 * 4) + -0x5C0000), unchecked(S32(param_2 + 0xC) + 0x1200000), 0);
            FUN_800168bc(0x82, unchecked((int)U32(param_2 + 4)), unchecked(S32(param_2 + 2 * 4) + -0x1140000), unchecked(S32(param_2 + 0xC) + -0x1200000), 0);
            FUN_800168bc(0x81, unchecked((int)U32(param_2 + 4)), unchecked(S32(param_2 + 2 * 4) + -0x1140000), unchecked(S32(param_2 + 0xC) + -0x600000), 0);
            FUN_800168bc(0x81, unchecked((int)U32(param_2 + 4)), unchecked(S32(param_2 + 2 * 4) + -0x1140000), unchecked(S32(param_2 + 0xC) + 0x600000), 0);
            FUN_800168bc(0x83, unchecked((int)U32(param_2 + 4)), unchecked(S32(param_2 + 2 * 4) + -0x1140000), unchecked(S32(param_2 + 0xC) + 0x1200000), 0);
        }
        return 2;
    }
}
