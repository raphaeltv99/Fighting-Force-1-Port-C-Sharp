// PS1 0x800205C4  FUN_800205c4
// Traduzido de: referencia/GAME/800205C4_FUN_800205c4.c
// Projetil 0x2D2: contador em param_1+0x10; ao estourar libera a voz de 0x800944B8, avanca o
// estado e, com 0x2D1 gera a nuvem (0x18+0x10 particulas 0x366) ou, com 0x2D2, os quatro
// estilhacos 0x2D4 e volta ao estado 0x37 de param_2[9]. local_38[2]/local_30 em Quadro(0x18).
// Offsets de param_2/param_3 escritos como "N * 4" quando o C indexa o int*.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800205C4)]
    public static uint FUN_800205c4(uint param_1, uint param_2, uint param_3, uint param_4)
    {
        using var quadro = new Quadro(0x18);
        uint local38 = quadro.Endereco;
        uint local30 = quadro.Endereco + 8;

        int iVar8 = 0;
        if (param_4 != 0)
        {
            iVar8 = S16(param_4 + 0x38);
        }
        int iVar9 = 0;
        FUN_8001697c(0x361, S32(param_3), S32(param_3 + 4), S32(param_3 + 8));
        do
        {
            iVar9 = iVar9 + 1;
            FUN_80031894(U32(param_3), U32(param_3 + 4), U32(param_3 + 8), (short)iVar8);
        } while (iVar9 < 8);
        iVar8 = S32(param_2);
        uint uVar5 = 0x17;
        uint uVar7;
        if (S32(param_3 + 3 * 4) == 0)
        {
            uVar5 = 0x21;
            uVar7 = 0xFF;
        }
        else
        {
            uVar7 = 0xC0;
        }
        FUN_80056670((int)uVar5, (int)uVar7, 0x1800);
        short sVar4 = 0x180;
        if (iVar8 == 0x2D2)
        {
            W32(0x8009411Cu, 4);
            W16(param_1 + 0x10, 1);
        }
        short sVar6 = 0x300;
        if (iVar8 == 0x2D1)
        {
            sVar4 = 0x300;
            sVar6 = 0x600;
        }
        if (S32(0x8009411Cu) == 0)
        {
            W16(param_2 + 0x1A, (ushort)sVar4);
        }
        if (S32(0x8009411Cu) == 1)
        {
            W16(param_2 + 0x16, (ushort)sVar6);
        }
        if (S32(0x8009411Cu) == 2)
        {
            W16(param_2 + 0x1A, unchecked((ushort)(-sVar4)));
        }
        if (S32(0x8009411Cu) == 3)
        {
            W16(param_2 + 0x16, unchecked((ushort)(-sVar6)));
        }
        ushort uVar1 = unchecked((ushort)(S16(param_1 + 0x10) - 1));
        W16(param_1 + 0x10, uVar1);
        if ((int)((uint)uVar1 << 0x10) < 0)
        {
            if (S32(0x800944B8u) != 0)
            {
                FUN_800567f8(unchecked((uint)(S32(0x800944B8u) - 1)));
                W32(0x800944B8u, 0);
            }
            W32(param_2, S32(param_2) + 1);
            W16(param_1 + 0x10, S16(param_1 + 0x10) + 4);
            iVar8 = (short)S32(param_2 + 4 * 4);
            if (S32(param_2) == 0x2D1)
            {
                FUN_80056670(0x72, 0xFF, 0x1800);
                int iVar11 = S32(param_2 + 4);
                int iVar10 = S32(param_2 + 0xC);
                iVar9 = 0;
                FUN_80010040();
                FUN_80011d20();
                FUN_800101cc(0x8000);
                FUN_8001033c(iVar8);
                do
                {
                    iVar9 = iVar9 + 1;
                    uint uVar2 = (uint)rand();
                    uint uVar3 = (uint)rand();
                    FUN_800614f4(unchecked(((uVar2 & 0xFFu) + unchecked((uint)((int)(uVar2 & 0xFF) >> 3)) - 0x90u) * 0x10000u),
                                 0, unchecked(((uVar3 & 0x7Fu) - 0x13Cu) * 0x10000u), param_3);
                    FUN_80031b20(0x366, iVar11 + (int)U32(param_3), unchecked((int)0xFF600000u),
                                 iVar10 + S32(param_3 + 2 * 4), 0, 0, 0);
                } while (iVar9 < 0x18);
                iVar9 = 0;
                do
                {
                    iVar9 = iVar9 + 1;
                    uint uVar2 = (uint)rand();
                    uint uVar3 = (uint)rand();
                    FUN_800614f4(unchecked(((uVar2 & 0xFFu) + unchecked((uint)((int)(uVar2 & 0xFF) >> 3)) - 0x90u) * 0x10000u),
                                 0, unchecked(((uVar3 & 0x7Fu) + 0xD8u) * 0x10000u), param_3);
                    FUN_80031b20(0x366, iVar11 + (int)U32(param_3), unchecked((int)0xFF600000u),
                                 iVar10 + S32(param_3 + 2 * 4), 0, 0, 0);
                } while (iVar9 < 0x10);
                FUN_80010028();
            }
            if (S32(param_2) == 0x2D2)
            {
                W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
                FUN_80056670(0x73, 0xFF, 0x1800);
                int iVar11 = S32(param_2 + 10 * 4);
                int iVar10 = S32(param_2 + 0xC * 4);
                W32(param_2 + 9 * 4, 0x37);
                FUN_80010040();
                FUN_80011d20();
                FUN_800101cc(0x8000);
                FUN_8001033c(iVar8);
                FUN_800614f4(0x900000, 0, 0xE80000, local38);
                iVar9 = FUN_800168bc(0x2D4, unchecked((int)(iVar11 + S32(local38))), 0,
                                     unchecked((int)(iVar10 + S32(local30))),
                                     unchecked((ushort)(iVar8 - 0x4000)));
                W16(0x8009A3DAu + (uint)(iVar9 * 0x24), 0x4000);
                FUN_800614f4(0x900000, 0, 0xFF140000, local38);
                iVar9 = FUN_800168bc(0x2D4, unchecked((int)(iVar11 + S32(local38))), 0,
                                     unchecked((int)(iVar10 + S32(local30))),
                                     unchecked((ushort)(iVar8 - 0x4000)));
                W16(0x8009A3DAu + (uint)(iVar9 * 0x24), 0x4000);
                FUN_800614f4(0xFF700000, 0, 0xE80000, local38);
                iVar9 = FUN_800168bc(0x2D4, unchecked((int)(iVar11 + S32(local38))), 0,
                                     unchecked((int)(iVar10 + S32(local30))),
                                     unchecked((ushort)(iVar8 + 0x4000)));
                W16(0x8009A3DAu + (uint)(iVar9 * 0x24), 0x4000);
                FUN_800614f4(0xFF700000, 0, 0xFF140000, local38);
                iVar8 = FUN_800168bc(0x2D4, unchecked((int)(iVar11 + S32(local38))), 0,
                                     unchecked((int)(iVar10 + S32(local30))),
                                     unchecked((ushort)(iVar8 + 0x4000)));
                W16(0x8009A3DAu + (uint)(iVar8 * 0x24), 0x4000);
                FUN_80010028();
            }
        }
        return 2;
    }
}
