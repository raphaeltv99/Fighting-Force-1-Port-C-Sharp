// PS1 0x80022C60  FUN_80022c60
// Traduzido de: referencia/GAME/80022C60_FUN_80022c60.c
// Ao fim do contador de param_1+0x10 vira 0x37: troca a primeira arma 0x15C para 0x15D entre as
// S32(0x8009403C) de 0x800B89F0 (passo 0x24), solta 0xC estilhacos 0x38A..0x38D e os nove quadros
// 0x15E..0x166 em tres alturas.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80022C60)]
    public static uint FUN_80022c60(uint param_1, uint param_2, uint param_3, uint param_4)
    {
        W16(param_2 + 0x16, 8);
        FUN_8001697c(0x361, S32(param_3), S32(param_3 + 4), S32(param_3 + 2 * 4));
        FUN_80056670(0x75, 0xFF, 0x1800);
        ushort uVar1 = unchecked((ushort)(S16(param_1 + 0x10) - 1));
        W16(param_1 + 0x10, uVar1);
        int iVar7 = S32(0x8009403Cu);
        if ((int)((uint)uVar1 << 0x10) < 0)
        {
            uint piVar5 = 0x800B89F0u;
            int iVar6 = 0;
            W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
            W16(param_1 + 0x10, 0);
            W16(param_1 + 0xC, 0);
            W32(param_2, 0x37);
            W16(param_2 + 0x16, 0);
            W16(param_2 + 0x1A, 0);
            if (0 < iVar7)
            {
                do
                {
                    iVar6 = iVar6 + 1;
                    if (S32(piVar5) == 0x15C)
                    {
                        W32(piVar5, 0x15D);
                        break;
                    }
                    piVar5 = piVar5 + 9 * 4;
                } while (iVar6 < iVar7);
            }
            FUN_80056670(0x13, 0xFF, 0x1800);
            iVar7 = 0;
            W32(0x800941A8u, 8);
            W32(0x80094190u, 4);
            do
            {
                iVar7 = iVar7 + 1;
                uint uVar2 = (uint)rand();
                uint uVar3 = (uint)rand();
                uint uVar4 = (uint)rand();
                FUN_80031da8((int)((uVar2 & 3u) + 0x38Au), S32(param_2 + 4),
                             unchecked((int)(0u - (uVar3 & 0x7Fu) * 0x10000u)),
                             unchecked(S32(param_2 + 0xC) + (int)(((uVar4 & 0x1FFu) - 0x100u) * 0x10000u)),
                             0x200);
            } while (iVar7 < 0xC);
            FUN_800168bc(0x15E, S32(param_2 + 4), unchecked((int)0xFE700000u), unchecked(S32(param_2 + 0xC) + 0x1000000), 0);
            FUN_800168bc(0x15F, S32(param_2 + 4), unchecked((int)0xFE700000u), S32(param_2 + 0xC), 0);
            FUN_800168bc(0x160, S32(param_2 + 4), unchecked((int)0xFE700000u), unchecked(S32(param_2 + 0xC) + -0x1000000), 0);
            FUN_800168bc(0x161, S32(param_2 + 4), unchecked((int)0xFF100000u), unchecked(S32(param_2 + 0xC) + 0x1000000), 0);
            FUN_800168bc(0x162, S32(param_2 + 4), unchecked((int)0xFF100000u), S32(param_2 + 0xC), 0);
            FUN_800168bc(0x163, S32(param_2 + 4), unchecked((int)0xFF100000u), unchecked(S32(param_2 + 0xC) + -0x1000000), 0);
            FUN_800168bc(0x164, S32(param_2 + 4), unchecked((int)0xFFB00000u), unchecked(S32(param_2 + 0xC) + 0x1000000), 0);
            FUN_800168bc(0x165, S32(param_2 + 4), unchecked((int)0xFFB00000u), S32(param_2 + 0xC), 0);
            FUN_800168bc(0x166, S32(param_2 + 4), unchecked((int)0xFFB00000u), unchecked(S32(param_2 + 0xC) + -0x1000000), 0);
        }
        return 2;
    }
}
