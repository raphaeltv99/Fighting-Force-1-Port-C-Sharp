// PS1 0x8002B2E4  FUN_8002b2e4
// Traduzido de: referencia/GAME/8002B2E4_FUN_8002b2e4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002B2E4)]
    public static void FUN_8002b2e4(uint param_1)   // param_1: int*
    {
        using var quadro = new Quadro(16);   // locais com endereço: local_60 +0x0, local_5c +0x4, local_58 +0x8, local_54 +0xC
        ushort uVar1;
        short sVar2;
        int iVar3;
        uint uVar4;
        uint uVar5;
        int iVar6;
        uint uVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        int iVar12;
        int iVar13;
        int local_50;
        int local_48;

        iVar9 = S32(param_1);
        iVar6 = (int)((short)S32(param_1 + 6 * 4));
        if (iVar6 < 1)
        {
            if (S32(param_1 + 2 * 4) != 1)
            {
                W16((uint)(((int)param_1) + 0x1E), (ushort)0);
                W16((uint)(((int)param_1) + 0x12), (ushort)0);
                W32(param_1 + 2 * 4, 0u);
                if (((S16((uint)(((int)param_1) + 0x16))) == 0) && ((((iVar9 == 0x1FA) || (iVar9 == 0x203)) || (((uint)iVar9 - 0x1F3u) < 5u)) || (((uint)iVar9 - 0x1F8u) < 2u)))
                {
                    W16((uint)(((int)param_1) + 0x16), (ushort)0xFFFF);
                }
            }
        }
        else
        {
            local_50 = ((int)(((uint)(U16(0x800802D0 + (uint)((U16(param_1 + 4 * 4) >> 5) * 2)))) << 0x10)) >> 9;
            local_48 = ((int)(((uint)(U16(0x800806D0 + (uint)((U16(param_1 + 4 * 4) >> 5) * 2)))) << 0x10)) >> 9;
            iVar10 = (iVar6 * (((int)(((uint)(U16(0x800802D0 + (uint)((U16(param_1 + 4 * 4) >> 5) * 2)))) << 0x10)) >> 0x10)) >> 1;
            iVar11 = S32(param_1 + 1 * 4);
            iVar12 = S32(param_1 + 3 * 4);
            iVar6 = (iVar6 * (((int)(((uint)(U16(0x800806D0 + (uint)((U16(param_1 + 4 * 4) >> 5) * 2)))) << 0x10)) >> 0x10)) >> 1;
            if (((U16((uint)(((int)param_1) + 0x22))) & 1) != 0)
            {
                iVar3 = (int)FUN_80019718(iVar11, iVar12);
                if (iVar3 == 0)
                {
                    W16((uint)(((int)param_1) + 0x22), (S16((uint)(((int)param_1) + 0x22))) + -1);
                    goto LAB_8002b3cc;
                }
            }
        LAB_8002b3cc:
            iVar13 = 0;
            do
            {
                if (((U16((uint)(((int)param_1) + 0x22))) & 1) == 0)
                {
                    if ((0xC < ((short)S32(param_1 + 6 * 4))) && (0xBu < ((uint)iVar9 - 0x24Au)))
                    {
                        W32(quadro.Endereco, iVar11 + local_50);
                        W32(quadro.Endereco + 0x4, S32(param_1 + 2 * 4));
                        W32(quadro.Endereco + 0x8, iVar12 - local_48);
                        W32(quadro.Endereco + 0xC, 1u);
                        iVar3 = (int)(FUN_8001bfa0((int)((short)S32(param_1 + 7 * 4)), quadro.Endereco, S32(param_1)));
                        if (iVar3 != 0)
                        {
                            if (iVar9 == 0x20E)
                            {
                                FUN_80056670(0x1E, 0xFF, 0x1800);
                            }
                            if (iVar9 == 0x1DE)
                            {
                                W32(param_1, 0x1DFu);
                                FUN_80056670(0x71, 0xFF, 0x1900);
                                iVar8 = 0;
                                do
                                {
                                    FUN_800315a4(0x257u, (uint)S32(param_1 + 1 * 4), (uint)S32(param_1 + 2 * 4), (uint)S32(param_1 + 3 * 4), (short)(U16(param_1 + 4 * 4) >> 5));
                                    iVar8 = iVar8 + 1;
                                } while (iVar8 < 0xC);
                            }
                            if (iVar9 == 0x1E0)
                            {
                                W32(param_1, 0x1E1u);
                                FUN_80056670(0x71, 0xFF, 0x1900);
                                iVar8 = 0;
                                do
                                {
                                    FUN_800315a4(0x258u, (uint)S32(param_1 + 1 * 4), (uint)S32(param_1 + 2 * 4), (uint)S32(param_1 + 3 * 4), (short)(U16(param_1 + 4 * 4) >> 5));
                                    iVar8 = iVar8 + 1;
                                } while (iVar8 < 0xC);
                            }
                            if (iVar9 == 0x1E2)
                            {
                                W32(param_1, 0x1E3u);
                                FUN_80056670(0x71, 0xFF, 0x1900);
                                iVar8 = 0;
                                do
                                {
                                    FUN_800315a4(0x259u, (uint)S32(param_1 + 1 * 4), (uint)S32(param_1 + 2 * 4), (uint)S32(param_1 + 3 * 4), (short)(U16(param_1 + 4 * 4) >> 5));
                                    iVar8 = iVar8 + 1;
                                } while (iVar8 < 0xC);
                            }
                            if (((4u < ((uint)iVar9 - 0x1F3u)) && (iVar9 != 0x1F8)) && ((iVar9 != 0x1FA) && (((iVar9 != 0x203) && (1u < ((uint)iVar9 - 0x1F0u))) && (iVar9 != 0x1F9))))
                            {
                                uVar1 = (ushort)(S16(param_1 + 0x16) - 1);
                                W16(param_1 + 0x16, uVar1);
                                if ((int)((uint)uVar1 << 0x10) < 1)
                                {
                                    W16(param_1 + 0x16, (ushort)0xFFFF);
                                }
                            }
                            if (iVar3 == 2)
                            {
                                iVar6 = 0;
                                iVar10 = 0;
                                W16(param_1 + 6 * 4, (ushort)1);
                            }
                            else
                            {
                                W16(param_1 + 6 * 4, ((short)S32(param_1 + 6 * 4)) >> 1);
                            }
                        }
                    }
                    if (((U16((uint)(((int)param_1) + 0x22))) & 1) == 0)
                    {
                        uVar4 = FUN_80019718(iVar11 + local_50, iVar12 - local_48);
                        if ((uVar4 & 1u) != 0u)
                        {
                            iVar6 = 0;
                            iVar10 = 0;
                            W16(param_1 + 6 * 4, (ushort)1);
                        }
                        if ((((U16((uint)(((int)param_1) + 0x22))) & 1) == 0) && (((uVar4 = FUN_80019718(iVar11 + iVar10 * 2, iVar12 + iVar6 * -2)) & 1u) != 0))
                        {
                            iVar6 = 0;
                            iVar10 = 0;
                            W16(param_1 + 6 * 4, (ushort)1);
                        }
                    }
                }
                iVar11 = iVar11 + iVar10;
                iVar13 = iVar13 + 1;
                iVar12 = iVar12 - iVar6;
            } while (iVar13 < 2);
            W32(param_1 + 1 * 4, iVar11);
            W32(param_1 + 3 * 4, iVar12);
            uVar1 = (ushort)(((short)S32(param_1 + 8 * 4)) - 0x10);
            W16(param_1 + 8 * 4, uVar1);
            W32(param_1 + 2 * 4, S32(param_1 + 2 * 4) - (((int)(((uint)uVar1) << 0x10)) >> 1));
            W16((uint)(((int)param_1) + 0x12), (S16((uint)(((int)param_1) + 0x12))) + ((S16((uint)(((int)param_1) + 0x1A))) >> 1));
            if (0 < S32(param_1 + 2 * 4))
            {
                if (0x60000 < S32(param_1 + 2 * 4))
                {
                    iVar6 = 0xFF >> (int)((uint)((int)(S16((uint)(((int)param_1) + 0x1E)))) & 0x1Fu);
                    W16((uint)(((int)param_1) + 0x1E), (S16((uint)(((int)param_1) + 0x1E))) + 1);
                    if (iVar9 == 0x20E)
                    {
                        goto LAB_8002b8a0;
                    }
                    else
                    {
                        if (((iVar9 == 0x20D) || (iVar9 == 0x1FA)) || ((iVar9 == 0x203) || (((iVar9 == 0x21C) || (iVar9 == 0x214)) || (iVar9 == 0x20C))))
                        {
                            uVar5 = 0xDBu;
                            uVar7 = 0x1000u;
                        }
                        else
                        {
                            uVar5 = 0xDDu;
                            if (((1u < ((uint)iVar9 - 0x21Fu)) && (1u < ((uint)iVar9 - 0x229u))) && ((1u < ((uint)iVar9 - 0x22Bu)) && (iVar9 != 0x217)))
                            {
                                if (((uint)iVar9 - 0x20Au) < 2u)
                                {
                                    uVar7 = 0x1800u;
                                    goto LAB_8002b8c8;
                                }
                                if (((iVar9 == 0x1E4) || (iVar9 == 0x1EC)) || (iVar9 == 0x1EF))
                                {
                                    uVar5 = 0xDAu;
                                }
                                else
                                {
                                    if ((((uint)iVar9 - 0x1F3u) < 5u) || (iVar9 == 0x1F9))
                                    {
                                        uVar5 = 0xDCu;
                                        uVar7 = 0x1C00u;
                                        goto LAB_8002b8c8;
                                    }
                                    if (iVar9 == 0x1F1)
                                    {
                                        uVar5 = 0x34u;
                                    }
                                    else if (iVar9 == 0x1F8)
                                    {
                                        uVar5 = 0xDCu;
                                    }
                                    else if ((((iVar9 == 0x1DD) || (iVar9 == 0x1E5)) || (iVar9 == 0x1E7)) || (iVar9 == 0x1E9))
                                    {
                                        uVar5 = 0xDBu;
                                    }
                                    else
                                    {
                                        uVar5 = 0xDBu;
                                        if (((1u < ((uint)iVar9 - 0x1EDu)) && (iVar9 != 0x1EB)) && (iVar9 != 0x1FF))
                                        {
                                            if (iVar9 == 0x208)
                                            {
                                                goto LAB_8002b860;
                                            }
                                            if ((((uint)iVar9 - 0x1D9u) < 3u) || (((uint)iVar9 - 0x1DEu) < 6u))
                                            {
                                                sVar2 = S16((uint)(((int)param_1) + 0x1A));
                                                uVar5 = 0xDEu;
                                                goto joined_r0x8002b888;
                                            }
                                            uVar5 = 0x1Du;
                                            if (0x209 < iVar9)
                                            {
                                                goto LAB_8002b8a0;
                                            }
                                        }
                                    }
                                }
                            }
                            uVar7 = 0x1800u;
                        }
                        goto LAB_8002b8c8;
                    }
                LAB_8002b8a0:
                    sVar2 = S16((uint)(((int)param_1) + 0x1A));
                    uVar5 = 0x1Fu;
                joined_r0x8002b888:
                    if (sVar2 != 0)
                    {
                        FUN_80056670((int)uVar5, iVar6, 0x1800);
                    }
                    W16((uint)(((int)param_1) + 0x1A), (ushort)0);
                    W16(param_1 + 8 * 4, (ushort)0);
                    goto SomConcluido;
                LAB_8002b860:
                    uVar5 = 0xDBu;
                    uVar7 = 0x1800u;
                LAB_8002b8c8:
                    FUN_80056670((int)uVar5, iVar6, (int)uVar7);
                }
            SomConcluido:
                W16((uint)(((int)param_1) + 0x22), (U16((uint)(((int)param_1) + 0x22))) & 0xFFFE);
                W16((uint)(((int)param_1) + 0x12), (ushort)0);
                W32(param_1 + 2 * 4, 0u);
                W16(param_1 + 8 * 4, (short)((-((int)((short)S32(param_1 + 8 * 4)))) >> 1));
            }
            uVar1 = (ushort)(((short)S32(param_1 + 6 * 4)) - 3);
            W16(param_1 + 6 * 4, uVar1);
            if (((int)(((uint)uVar1) << 0x10)) < 0)
            {
                W16(param_1 + 6 * 4, (ushort)0);
            }
            if (((S32(param_1 + 2 * 4) == 1) || (S32(param_1 + 2 * 4) < 0)) && (((short)S32(param_1 + 6 * 4)) == 0))
            {
                W16(param_1 + 6 * 4, (ushort)3);
            }
        }
        if (((uint)S32(param_1) - 0x24Bu) < 0xBu)
        {
            if ((S16((uint)(((int)param_1) + 0x16))) < 0)
            {
                goto LAB_8002b9ec;
            }
            W16((uint)(((int)param_1) + 0x16), (S16((uint)(((int)param_1) + 0x16))) + -1);
        }
        if (-1 < (S16((uint)(((int)param_1) + 0x16))))
        {
            return;
        }
    LAB_8002b9ec:
        sVar2 = (short)((S16((uint)(((int)param_1) + 0x16))) + -1);
        W16((uint)(((int)param_1) + 0x16), sVar2);
        if (sVar2 < -0x3C)
        {
            W32(param_1, 0xFFFFFFFFu);
        }
        return;
    }
}
