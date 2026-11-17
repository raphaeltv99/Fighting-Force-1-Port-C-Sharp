// PS1 0x80021BF8  FUN_80021bf8
// Traduzido de: referencia/GAME/80021BF8_FUN_80021bf8.c
// Projetil com raio (8x FUN_80031894): contador em param_1+0x10, acrescido de 2 (ou 4 no estado
// 0x2A0) a cada estouro; estado 0x289 vira 0x286 e cria o item 0x20F, 0x286/0x2A2 soltam 2+2
// estilhacos 0x38A..0x38D e 0x20 pares de 0x366, 0x285 solta os estilhacos, 0x283/0x284 criam
// dois itens 0x200 com a tabela rotativa 0x8008E4F4/0x8008E4F8; no fim cria sempre o item 0x1EB.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80021BF8)]
    public static uint FUN_80021bf8(uint param_1, uint param_2, uint param_3, uint param_4)
    {
        int iVar12 = 0;
        if (param_4 != 0)
        {
            iVar12 = S16(param_4 + 0x38);
        }
        int iVar11 = S32(param_2);
        if ((iVar11 != 0x286) && (iVar11 != 0x2A2))
        {
            W16(param_2 + 0x16, 0x10);
            int iVar10 = 0;
            FUN_8001697c(0x361, S32(param_3), S32(param_3 + 4), S32(param_3 + 2 * 4));
            do
            {
                iVar10 = iVar10 + 1;
                FUN_80031894(U32(param_3), U32(param_3 + 4), U32(param_3 + 2 * 4), (short)iVar12);
            } while (iVar10 < 8);
            uint uVar8 = 0x17;
            uint uVar9;
            if (U32(param_3 + 3 * 4) == 0)
            {
                uVar8 = 0x21;
                uVar9 = 0xFF;
            }
            else
            {
                uVar9 = 0xC0;
            }
            FUN_80056670((int)uVar8, (int)uVar9, 0x1800);
            FUN_80056670(0x85, 0x60, 0x1800);
            ushort uVar3 = unchecked((ushort)(S16(param_1 + 0x10) - 1));
            W16(param_1 + 0x10, uVar3);
            if ((int)((uint)uVar3 << 0x10) < 0)
            {
                uint uVar4 = (uint)rand();
                FUN_80056670(0x72, 0xA0, unchecked((int)(((uVar4 & 0x1FFu) | 0x1A00u))));
                W32(param_2, S32(param_2) + 1);
                short sVar1 = S16(param_1 + 0x10);
                W16(param_1 + 0x10, (ushort)(sVar1 + 2));
                if (iVar11 == 0x2A0)
                {
                    W16(param_1 + 0x10, (ushort)(sVar1 + 4));
                }
                iVar12 = 0;
                if (iVar11 == 0x289)
                {
                    W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
                    W32(param_2, 0x286);
                    do
                    {
                        iVar12 = iVar12 + 1;
                        uVar4 = (uint)rand();
                        FUN_80031da8((int)((uVar4 & 3u) + 0x38Au), S32(param_2 + 4),
                                     unchecked((int)0xFFC00000u), S32(param_2 + 0xC), 0x180);
                        uVar4 = (uint)rand();
                        FUN_80031da8((int)((uVar4 & 3u) + 0x38Au), S32(param_2 + 4),
                                     unchecked((int)0xFFC00000u), S32(param_2 + 0xC), 0x280);
                    } while (iVar12 < 2);
                    uVar4 = (uint)rand();
                    iVar12 = FUN_800167c4(0x20F, S32(param_2 + 4), unchecked((int)0xFF900000u),
                                          S32(param_2 + 0xC), unchecked((ushort)((uVar4 & 0x1FFFu) + 0xB000u)));
                    ushort uVar3b = (ushort)rand();
                    W16(0x8009A3E0u + (uint)iVar12 * 0x12 * 2, unchecked((ushort)((uVar3b & 0xFu) + 0x40u)));
                    uVar3b = (ushort)rand();
                    W16(0x8009A3E8u + (uint)iVar12 * 0x24, unchecked((ushort)((uVar3b & 0xFu) + 0x60u)));
                    uVar3b = (ushort)rand();
                    W16(param_2 + 0x1A, unchecked((ushort)((uVar3b & 0x3FFu) + 0x300u)));
                    W16(0x8009A3EAu + (uint)iVar12 * 0x24, 1);
                }
                iVar12 = S32(param_2);
                iVar10 = S32(param_2 + 4);
                iVar11 = S32(param_2 + 0xC);
                if (iVar12 == 0x286)
                {
                    iVar12 = 0;
                    W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
                    W16(param_2 + 0x16, 0);
                    W16(param_2 + 0x1A, 0xF0);
                    do
                    {
                        iVar12 = iVar12 + 1;
                        uVar4 = (uint)rand();
                        FUN_80031da8((int)((uVar4 & 3u) + 0x38Au), S32(param_2 + 4),
                                     unchecked((int)0xFFC00000u), S32(param_2 + 0xC), 0x180);
                        uVar4 = (uint)rand();
                        FUN_80031da8((int)((uVar4 & 3u) + 0x38Au), S32(param_2 + 4),
                                     unchecked((int)0xFFC00000u), S32(param_2 + 0xC), 0x280);
                    } while (iVar12 < 2);
                    iVar12 = 0;
                    do
                    {
                        iVar12 = iVar12 + 1;
                        uVar4 = (uint)rand();
                        uint uVar5 = (uint)rand();
                        uint uVar6 = (uint)rand();
                        FUN_80031b20(0x366,
                                     unchecked(iVar10 + (int)(((uVar4 & 0x7Fu) - 0x40u) * 0x10000u)),
                                     unchecked((int)((0u - 0x60u - (uVar6 & 0x7Fu)) * 0x10000u)),
                                     unchecked(iVar11 + (int)(((uVar5 & 0x7Fu) - 0x40u) * 0x10000u)),
                                     0, 0, 0);
                    } while (iVar12 < 0x20);
                }
                else
                {
                    if (iVar12 != 0x2A2)
                    {
                        if (iVar12 == 0x285)
                        {
                            iVar12 = 0;
                            do
                            {
                                iVar12 = iVar12 + 1;
                                uVar4 = (uint)rand();
                                FUN_80031da8((int)((uVar4 & 3u) + 0x38Au), S32(param_2 + 4),
                                             unchecked((int)0xFF800000u), S32(param_2 + 0xC), 0x180);
                                uVar4 = (uint)rand();
                                FUN_80031da8((int)((uVar4 & 3u) + 0x38Au), S32(param_2 + 4),
                                             unchecked((int)0xFF800000u), S32(param_2 + 0xC), 0x280);
                            } while (iVar12 < 2);
                        }
                        else if (unchecked((uint)(iVar12 - 0x283)) < 2u)
                        {
                            for (; 0x282 < iVar12; iVar12 = iVar12 - 1)
                            {
                                int iVar7 = FUN_80016654(0x200, iVar10, unchecked((int)0xFFB00000u), iVar11);
                                ushort uVar3c = (ushort)rand();
                                W16(0x8009A3E0u + (uint)iVar7 * 0x12 * 2, unchecked((ushort)((uVar3c & 0xFu) + 0x30u)));
                                uVar3c = (ushort)rand();
                                W16(0x8009A3E8u + (uint)iVar7 * 0x24, unchecked((ushort)((uVar3c & 0xFu) + 0x40u)));
                                ushort uVar2 = U16(0x8008E4F8u + (uint)S32(0x8008E4F4u) * 2);
                                W32(0x8008E4F4u, (S32(0x8008E4F4u) + 1) & 3);
                                W16(0x8009A3EAu + (uint)iVar7 * 0x24, 1);
                                W16(0x8009A3D8u + (uint)iVar7 * 0x12 * 2, uVar2);
                            }
                        }
                        iVar12 = 0;
                        do
                        {
                            iVar12 = iVar12 + 1;
                            uVar4 = (uint)rand();
                            uint uVar5 = (uint)rand();
                            FUN_80031b20(0x366, unchecked(iVar10 + -0x600000),
                                         unchecked((int)((0u - 0xA0u - ((uVar5 & 0x7Fu) - 0x40u)) * 0x10000u)),
                                         unchecked(iVar11 + (int)(((uVar4 & 0x7Fu) - 0x40u) * 0x10000u)),
                                         0, 0, 0);
                            uVar4 = (uint)rand();
                            uVar5 = (uint)rand();
                            FUN_80031b20(0x366,
                                         unchecked(iVar10 + (int)(((uVar4 & 0x7Fu) - 0x40u) * 0x10000u)),
                                         unchecked((int)((0u - 0xA0u - ((uVar5 & 0x7Fu) - 0x40u)) * 0x10000u)),
                                         unchecked(iVar11 + 0x600000), 0, 0, 0);
                        } while (iVar12 < 0x10);
                        return 2;
                    }
                    iVar12 = 0;
                    W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
                    W16(param_2 + 0x16, 0);
                    W16(param_2 + 0x1A, 0xF0);
                    do
                    {
                        iVar12 = iVar12 + 1;
                        uVar4 = (uint)rand();
                        FUN_80031da8((int)((uVar4 & 3u) + 0x38Au), S32(param_2 + 4),
                                     unchecked((int)0xFFC00000u), S32(param_2 + 0xC), 0x180);
                        uVar4 = (uint)rand();
                        FUN_80031da8((int)((uVar4 & 3u) + 0x38Au), S32(param_2 + 4),
                                     unchecked((int)0xFFC00000u), S32(param_2 + 0xC), 0x280);
                    } while (iVar12 < 2);
                    iVar12 = 0;
                    do
                    {
                        iVar12 = iVar12 + 1;
                        uVar4 = (uint)rand();
                        uint uVar5 = (uint)rand();
                        uint uVar6 = (uint)rand();
                        FUN_80031b20(0x366,
                                     unchecked(iVar10 + (int)(((uVar4 & 0x7Fu) - 0x40u) * 0x10000u)),
                                     unchecked((int)((0u - 0x60u - (uVar6 & 0x7Fu)) * 0x10000u)),
                                     unchecked(iVar11 + (int)(((uVar5 & 0x7Fu) - 0x40u) * 0x10000u)),
                                     0, 0, 0);
                    } while (iVar12 < 0x20);
                }
                uVar4 = (uint)rand();
                iVar12 = FUN_800167c4(0x1EB, S32(param_2 + 4), unchecked((int)0xFFB00000u),
                                      S32(param_2 + 0xC), unchecked((ushort)((uVar4 & 0x1FFFu) + 0xB000u)));
                ushort uVar3d = (ushort)rand();
                W16(0x8009A3E0u + (uint)iVar12 * 0x12 * 2, unchecked((ushort)((uVar3d & 0xFu) + 0x46u)));
                uVar3d = (ushort)rand();
                W16(0x8009A3E8u + (uint)iVar12 * 0x24, unchecked((ushort)((uVar3d & 0xFu) + 0x60u)));
                W16(0x8009A3EAu + (uint)iVar12 * 0x24, 1);
            }
        }
        return 2;
    }
}
