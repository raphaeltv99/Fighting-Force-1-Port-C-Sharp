// PS1 0x80020C84  FUN_80020c84
// Traduzido de: referencia/GAME/80020C84_FUN_80020c84.c
// Projetil 0x43: ao estourar libera a voz de param_2+0x42, vira 0x43 com 0x37C/0x25B e 0x10
// estilhacos 0x386..0x389. No estado vivo 0x3F/0x40 empurra pelo eixo de 0x8009411C; ao fim gera
// 0x18 pares de 0x367 (nuvem em dois lados) ou os quatro estilhacos 0x45 e volta a 0x37.
// local_38[2]/local_30 em Quadro(0x18). Offsets de param_2/param_3 como "N * 4" quando o C indexa
// o int*.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80020C84)]
    public static uint FUN_80020c84(uint param_1, uint param_2, uint param_3, uint param_4)
    {
        using var quadro = new Quadro(0x18);
        uint local38 = quadro.Endereco;
        uint local30 = quadro.Endereco + 8;

        int iVar8 = 0;
        if (param_4 != 0)
        {
            iVar8 = S16(param_4 + 0x38);
        }
        if (S16(param_1 + 0x10) < 0)
        {
            W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
            W16(param_1 + 0xC, 3);
            W32(param_2, 0x43);
            W16(param_2 + 8 * 4, 0xFF80);
            W16(param_2 + 0x16, 1);
            W32(param_2 + 9 * 4, 0x35D);
            FUN_800567f8(unchecked((uint)S16(param_2 + 0x42)));
            FUN_80056670(0x13, 0xFF, 0x1800);
            FUN_80031c50(0x37C, U32(param_2 + 10 * 4), U32(param_3 + 4), U32(param_2 + 0xC * 4));
            iVar8 = 0;
            FUN_80031c50(0x25B, U32(param_2 + 10 * 4), 0, U32(param_2 + 0xC * 4));
            do
            {
                iVar8 = iVar8 + 1;
                uint uVar2 = (uint)rand();
                FUN_80031cd8(unchecked((uVar2 & 3u) + 0x386u), U32(param_2 + 10 * 4),
                             U32(param_2 + 0xB * 4), U32(param_2 + 0xC * 4));
            } while (iVar8 < 0x10);
            W32(0x800941A8u, 0x10);
            W32(0x80094190u, 8);
        }
        else
        {
            int iVar10 = 0;
            FUN_8001697c(0x361, S32(param_3), S32(param_3 + 4), S32(param_3 + 8));
            do
            {
                iVar10 = iVar10 + 1;
                FUN_80031894(U32(param_3), U32(param_3 + 4), U32(param_3 + 8), (short)iVar8);
            } while (iVar10 < 8);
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
            if (iVar8 == 0x40)
            {
                W32(0x8009411Cu, 4);
                W16(param_1 + 0x10, 1);
            }
            short sVar6 = 0x300;
            if (iVar8 == 0x3F)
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
                if ((S32(param_2) == 0x3E) || (S32(param_2) == 0x42))
                {
                    W32(param_2, 0x3F);
                }
                else
                {
                    W32(param_2, 0x40);
                }
                W16(param_1 + 0x10, S16(param_1 + 0x10) + 4);
                iVar8 = S32(param_2);
                iVar10 = (short)S32(param_2 + 4 * 4);
                if (iVar8 == 0x3F)
                {
                    FUN_80056670(0x72, 0xFF, 0x1800);
                    int iVar12 = S32(param_2 + 4);
                    int iVar11 = S32(param_2 + 0xC);
                    iVar8 = 0;
                    FUN_80010040();
                    FUN_80011d20();
                    FUN_800101cc(0x8000);
                    FUN_8001033c(iVar10);
                    do
                    {
                        iVar8 = iVar8 + 1;
                        uint uVar2 = (uint)rand();
                        int iVar9 = (int)(uVar2 & 0x1FFu) - 0x100;
                        uVar2 = (uint)rand();
                        FUN_800614f4(unchecked((0u - 0xA0u - (uVar2 & 0x1Fu)) * 0x10000u), 0,
                                     unchecked((uint)((iVar9 + (iVar9 >> 2)) * 0x10000)), param_3);
                        uVar2 = (uint)rand();
                        uint uVar3 = (uint)rand();
                        FUN_80031b20(0x367, iVar12 + (int)U32(param_3),
                                     unchecked((int)((0u - 0x90u - (uVar2 & 0x7Fu)) * 0x10000u)),
                                     iVar11 + S32(param_3 + 2 * 4), (short)(uVar3 & 3u), 0, 0);
                        uVar2 = (uint)rand();
                        uVar3 = (uint)rand();
                        FUN_800614f4(unchecked(((uVar3 & 0x1Fu) + 0xA0u) * 0x10000u), 0,
                                     unchecked(((uVar2 & 0x1FFu) - 0x100u) * 0x10000u), param_3);
                        uVar2 = (uint)rand();
                        uVar3 = (uint)rand();
                        FUN_80031b20(0x367, iVar12 + (int)U32(param_3),
                                     unchecked((int)((0u - 0x90u - (uVar2 & 0x7Fu)) * 0x10000u)),
                                     iVar11 + S32(param_3 + 2 * 4), (short)(uVar3 & 3u), 0, 0);
                    } while (iVar8 < 0x18);
                    FUN_80010028();
                    iVar8 = S32(param_2);
                }
                if (iVar8 == 0x40)
                {
                    W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
                    FUN_80056670(0x73, 0xFF, 0x1800);
                    int iVar12 = S32(param_2 + 10 * 4);
                    int iVar11 = S32(param_2 + 0xC * 4);
                    W32(param_2 + 9 * 4, 0x37);
                    FUN_80010040();
                    FUN_80011d20();
                    FUN_800101cc(0x8000);
                    FUN_8001033c(iVar10);
                    FUN_800614f4(0xAC0000, 0, 0x1200000, local38);
                    iVar8 = FUN_800168bc(0x45, unchecked((int)(iVar12 + S32(local38))), 0,
                                         unchecked((int)(iVar11 + S32(local30))),
                                         unchecked((ushort)(iVar10 - 0x4000)));
                    W16(0x8009A3DAu + (uint)(iVar8 * 0x24), 0x4000);
                    FUN_800614f4(0xAC0000, 0, 0xFEF00000, local38);
                    iVar8 = FUN_800168bc(0x45, unchecked((int)(iVar12 + S32(local38))), 0,
                                         unchecked((int)(iVar11 + S32(local30))),
                                         unchecked((ushort)(iVar10 - 0x4000)));
                    W16(0x8009A3DAu + (uint)(iVar8 * 0x24), 0x4000);
                    FUN_800614f4(0xFF540000, 0, 0x1200000, local38);
                    iVar8 = FUN_800168bc(0x45, unchecked((int)(iVar12 + S32(local38))), 0,
                                         unchecked((int)(iVar11 + S32(local30))),
                                         unchecked((ushort)(iVar10 + 0x4000)));
                    W16(0x8009A3DAu + (uint)(iVar8 * 0x24), 0x4000);
                    FUN_800614f4(0xFF540000, 0, 0xFEF00000, local38);
                    iVar8 = FUN_800168bc(0x45, unchecked((int)(iVar12 + S32(local38))), 0,
                                         unchecked((int)(iVar11 + S32(local30))),
                                         unchecked((ushort)(iVar10 + 0x4000)));
                    W16(0x8009A3DAu + (uint)(iVar8 * 0x24), 0x4000);
                    FUN_80010028();
                }
            }
        }
        return 2;
    }
}
