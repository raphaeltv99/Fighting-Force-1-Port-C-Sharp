// PS1 0x80021628  FUN_80021628
// Traduzido de: referencia/GAME/80021628_FUN_80021628.c
// Morto da caderneta: em modo 1 (S32 0x80093D60) espera o contador de param_1+0x10 zerar e
// explode em 0x37 com 8+4 estilhacos 0x38A..0x38D e oito quadros de 0x7E/0x7D; fora do modo 1
// apenas mantem a trilha 0x362 e recarrega o contador com 4.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80021628)]
    public static uint FUN_80021628(uint param_1, uint param_2, uint param_3, uint param_4)
    {
        int iVar5 = S32(0x80093D60u);
        W16(param_2 + 0x16, 8);
        if (iVar5 == 1)
        {
            FUN_8001697c(0x361, S32(param_3), S32(param_3 + 4), S32(param_3 + 2 * 4));
            FUN_80056670(0x75, 0xFF, 0x1800);
            FUN_80056670(0x85, 0xA0, 0x1800);
            ushort uVar1 = unchecked((ushort)(S16(param_1 + 0x10) - 1));
            W16(param_1 + 0x10, uVar1);
            if ((int)((uint)uVar1 << 0x10) < 0)
            {
                W16(param_1 + 0x10, 0);
                W16(param_1 + 0xC, 0);
                int iVar7 = S32(param_2 + 4);
                W32(param_2, 0x37);
                W16(param_2 + 0x16, 0);
                W16(param_2 + 0x1A, 0);
                uint uVar6 = U32(param_2 + 0xC);
                iVar5 = 0;
                W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
                FUN_80056670(0x74, 0xFF, 0x1800);
                FUN_80056670(0x13, 0x60, 0x1800);
                W32(0x800941A8u, 8);
                W32(0x80094190u, 4);
                do
                {
                    iVar5 = iVar5 + 1;
                    uint uVar2 = (uint)rand();
                    uint uVar3 = (uint)rand();
                    uint uVar4 = (uint)rand();
                    FUN_80031da8((int)((uVar2 & 3u) + 0x38Au),
                                 unchecked(iVar7 + (int)(((uVar3 & 0x1FFu) - 0x100u) * 0x10000u)),
                                 unchecked((int)(0u - (uVar4 & 0x7Fu) * 0x10000u)),
                                 unchecked((int)uVar6), 0);
                } while (iVar5 < 8);
                iVar5 = 0;
                do
                {
                    iVar5 = iVar5 + 1;
                    uint uVar2 = (uint)rand();
                    uint uVar3 = (uint)rand();
                    uint uVar4 = (uint)rand();
                    FUN_80031da8((int)((uVar2 & 3u) + 0x38Au),
                                 unchecked(iVar7 + (int)(((uVar3 & 0x1FFu) - 0x100u) * 0x10000u)),
                                 unchecked((int)(0u - (uVar4 & 0x7Fu) * 0x10000u)),
                                 unchecked((int)uVar6), 0x400);
                } while (iVar5 < 4);
                FUN_800168bc(0x7E, unchecked(iVar7 + -0x12C0000), unchecked((int)0xFFA40000u), unchecked((int)uVar6), 0);
                FUN_800168bc(0x7E, unchecked(iVar7 + -0x640000), unchecked((int)0xFFA40000u), unchecked((int)uVar6), 0);
                FUN_800168bc(0x7E, unchecked(iVar7 + 0x640000), unchecked((int)0xFFA40000u), unchecked((int)uVar6), 0);
                FUN_800168bc(0x7E, unchecked(iVar7 + 0x12C0000), unchecked((int)0xFFA40000u), unchecked((int)uVar6), 0);
                FUN_800168bc(0x7D, unchecked(iVar7 + -0x12C0000), unchecked((int)0xFEEC0000u), unchecked((int)uVar6), 0);
                FUN_800168bc(0x7D, unchecked(iVar7 + -0x640000), unchecked((int)0xFEEC0000u), unchecked((int)uVar6), 0);
                FUN_800168bc(0x7D, unchecked(iVar7 + 0x640000), unchecked((int)0xFEEC0000u), unchecked((int)uVar6), 0);
                FUN_800168bc(0x7D, unchecked(iVar7 + 0x12C0000), unchecked((int)0xFEEC0000u), unchecked((int)uVar6), 0);
            }
        }
        else
        {
            W16(param_1 + 0x10, 4);
            FUN_8001697c(0x362, S32(param_3), S32(param_3 + 4), S32(param_3 + 2 * 4));
        }
        return 1;
    }
}
