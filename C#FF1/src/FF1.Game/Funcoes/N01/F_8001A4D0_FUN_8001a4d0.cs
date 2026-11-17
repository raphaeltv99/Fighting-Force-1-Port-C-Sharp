// PS1 0x8001A4D0  FUN_8001a4d0
// Traduzido de: referencia/GAME/8001A4D0_FUN_8001a4d0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Rotulos do C que nao compilam como goto no C#:
//  LAB_8001a7fc e code_r0x8001a80c sao pontos de juncao de tres caminhos; aqui cada caminho
//  anota em "etapa" 2 (passa pelos dois), 1 (so pelo segundo) ou 0 (por nenhum).
//  LAB_8001ad54 (escrita de *param_2/*param_3 e retorno 0) fica fora do laco, atras de "achou".
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001A4D0)]
    public static int FUN_8001a4d0(int param_1, uint param_2, uint param_3)   // param_2: int*, param_3: int*
    {
        short sVar1;
        short sVar2;
        int uVar3;   // em C e ushort; aqui fica int porque so serve de indice nas tabelas
        bool bVar4;
        short sVar5;
        int iVar6;
        uint uVar7 = 0;   // o C so le depois de atribuir; o C# precisa do valor inicial
        int iVar8;
        uint puVar9;   // ushort*
        uint puVar10;   // ushort*
        int iVar11;
        int iVar12;
        int iVar13;
        int iVar14;
        int iVar15;
        uint psVar16;   // short*
        int iVar17;
        uint psVar18;   // short*
        int iVar19;
        int iVar20;
        int iVar21;
        int iVar22;
        int iVar23;
        uint psVar24;   // short*
        int local_90;
        int local_88;
        int local_80;
        int local_78;
        uint local_68;   // short*

        using var quadroA4 = new Quadro(184);   // moldura original (addiu sp,sp,-184): o handler chamado por 8001A3F8 le um slot da pilha acima da moldura dele (param_3[3] = sp+0x1C); sem a moldura o slot cai em outro lugar e o som/estado divergem (quadro 1742)
        local_68 = 0x8009EC70u;
        if ((S16((uint)(param_1 + 0x50))) == 0)
        {
            iVar23 = S32(param_2);
            iVar22 = S32(param_3);
            local_78 = 1;
            local_88 = iVar23 >> 0x10;
            bVar4 = false;
            local_90 = 0;
            iVar11 = (int)(S16((uint)(param_1 + 0x2A)));
            local_80 = iVar22 >> 0x10;
            iVar12 = (int)(S16((uint)(param_1 + 0x32)));
            iVar13 = iVar23 - iVar11;
            iVar14 = iVar22 - iVar11;
            if (0 < S32(0x8009479C))
            {
                psVar24 = 0x8009EC76u;
                do
                {
                    if (1 < S16(psVar24 + 3 * 2))
                    {
                        if (S16(psVar24 + 2 * 2) == 1)
                        {
                            iVar21 = S32(psVar24 + 7 * 2);
                            sVar1 = S16((uint)(iVar21 + 6));
                            uVar3 = U16((uint)(iVar21 + 0x10)) >> 5;
                            iVar8 = (iVar23 >> 0x10) - ((int)sVar1);
                            sVar2 = S16((uint)(iVar21 + 0xE));
                            iVar6 = (iVar22 >> 0x10) - ((int)sVar2);
                            iVar19 = ((iVar8 * S16(0x800806D0 + (uint)(uVar3 * 2))) + (iVar6 * S16(0x800802D0 + (uint)(uVar3 * 2)))) >> 0xF;
                            iVar20 = ((iVar6 * S16(0x800806D0 + (uint)(uVar3 * 2))) - (iVar8 * S16(0x800802D0 + (uint)(uVar3 * 2)))) >> 0xF;
                            sVar5 = (short)FUN_8001627c(iVar19, iVar20, 0, 0);
                            iVar8 = (int)sVar5;
                            iVar6 = 0;
                            puVar10 = 0x800806D0u;
                            puVar9 = 0x800802D0u;
                            do
                            {
                                iVar15 = ((int)(((uint)U16(puVar9)) << 0x10)) >> 0x19;
                                iVar17 = ((int)(((uint)U16(puVar10)) << 0x10)) >> 0x19;
                                if ((((-((int)S16(local_68))) < (iVar19 + iVar15)) && ((iVar19 + iVar15) < ((int)S16(local_68)))) && (((-((int)S16(psVar24 - 2 * 2))) < (iVar20 + iVar17)) && ((iVar20 + iVar17) < ((int)S16(psVar24 - 2 * 2)))))
                                {
                                    local_78 = 0;
                                    bVar4 = true;
                                    // O C mostra 2 argumentos; no jal (8001A718) a2 = lh 0x0(local_68)
                                    // (8001A6B8) e a3 = -psVar24[-2] (8001A6E8), os semi-eixos da elipse.
                                    sVar5 = (short)(FUN_8001627c(0, 0, (int)S16(local_68), -((int)S16(psVar24 - 2 * 2))));
                                    iVar22 = (int)sVar5;
                                    int etapa = 2;
                                    if ((iVar8 < iVar22) || ((0x800 - iVar22) < iVar8))
                                    {
                                        sVar5 = S16((uint)(iVar21 + 0x10));
                                        iVar20 = S16(psVar24 - 2 * 2) - iVar17;
                                    }
                                    else
                                    {
                                        if ((0x400 - iVar22) <= iVar8)
                                        {
                                            if (iVar8 < (iVar22 + 0x400))
                                            {
                                                sVar5 = S16((uint)(iVar21 + 0x10));
                                                iVar20 = (-iVar17) - ((int)S16(psVar24 - 2 * 2));
                                            }
                                            else
                                            {
                                                uVar7 = (uint)(((-((int)(S16((uint)(iVar21 + 0x10))))) >> 4) & 0xFFE);
                                                sVar5 = S16(0x800806D0u + uVar7);
                                                iVar19 = S16(local_68) - iVar15;
                                                etapa = 1;
                                            }
                                        }
                                        else
                                        {
                                            uVar7 = (uint)(((-((int)(S16((uint)(iVar21 + 0x10))))) >> 4) & 0xFFE);
                                            iVar6 = (int)(S16(0x800806D0u + uVar7));
                                            iVar19 = (-iVar15) - ((int)S16(local_68));
                                            sVar5 = S16(0x800802D0u + uVar7);
                                            iVar22 = iVar19 * iVar6;
                                            etapa = 0;
                                        }
                                    }
                                    // LAB_8001a7fc:
                                    if (etapa == 2)
                                    {
                                        uVar7 = (uint)(((-((int)sVar5)) >> 4) & 0xFFE);
                                        sVar5 = S16(0x800806D0u + uVar7);
                                    }
                                    // code_r0x8001a80c:
                                    if (etapa != 0)
                                    {
                                        iVar6 = (int)sVar5;
                                        iVar22 = iVar19 * iVar6;
                                        sVar5 = S16(0x800802D0u + uVar7);
                                    }
                                    iVar23 = (((int)sVar1) + ((iVar22 + (iVar20 * sVar5)) >> 0xF)) * 0x10000;
                                    iVar22 = (((int)sVar2) + (((iVar20 * iVar6) - (iVar19 * sVar5)) >> 0xF)) * 0x10000;
                                    break;
                                }
                                puVar10 = puVar10 + 256 * 2;
                                iVar6 = iVar6 + 0x100;
                                puVar9 = puVar9 + 256 * 2;
                            } while (iVar6 < 0x800);
                        }
                        else if (S16(psVar24 + 2 * 2) == 0)
                        {
                            iVar6 = S16(psVar24 - 2 * 2) + -0x20;
                            iVar8 = S16(psVar24 - 1 * 2) + 0x20;
                            iVar20 = S16(local_68) + -0x20;
                            iVar19 = S16(psVar24) + 0x20;
                            if ((((iVar8 < local_88) || (iVar19 < local_80)) || (local_88 < iVar20)) || (local_80 < iVar6))
                            {
                                goto LAB_8001ac38;
                            }
                            bVar4 = true;
                            uVar7 = 0u;
                            local_78 = 0;
                            if (iVar11 < iVar20)
                            {
                                uVar7 = 1u;
                            }
                            else if (iVar8 < iVar11)
                            {
                                uVar7 = 2u;
                            }
                            if (iVar12 < iVar6)
                            {
                                uVar7 = uVar7 | 4u;
                            }
                            else if (iVar19 < iVar12)
                            {
                                uVar7 = uVar7 | 8u;
                            }
                            if (uVar7 == 5u)
                            {
                                uVar7 = 1u;
                                if (((iVar6 - iVar12) * iVar13) < (iVar14 * (iVar20 - iVar11)))
                                {
                                    uVar7 = 4u;
                                }
                            }
                            else if (uVar7 == 6u)
                            {
                                uVar7 = 4u;
                                if (((iVar6 - iVar12) * iVar13) < (iVar14 * (iVar8 - iVar11)))
                                {
                                    uVar7 = 2u;
                                }
                            }
                            else if (uVar7 == 9u)
                            {
                                uVar7 = 8u;
                                if (((iVar19 - iVar12) * iVar13) < (iVar14 * (iVar20 - iVar11)))
                                {
                                    uVar7 = 1u;
                                }
                            }
                            else if (uVar7 == 0xAu)
                            {
                                // O C usa "uVar7 = 2" dentro da condicao (operador virgula).
                                uVar7 = 2u;
                                if (((iVar19 - iVar12) * iVar13) < (iVar14 * (iVar8 - iVar11)))
                                {
                                    uVar7 = 8u;
                                }
                            }
                            if (uVar7 == 1u)
                            {
                                local_88 = S16(local_68) + -0x21;
                            }
                            else if (uVar7 == 2u)
                            {
                                local_88 = S16(psVar24 - 1 * 2) + 0x21;
                            }
                            else if (uVar7 == 4u)
                            {
                                local_80 = S16(psVar24 - 2 * 2) + -0x21;
                            }
                            else if (uVar7 == 8u)
                            {
                                local_80 = S16(psVar24) + 0x21;
                            }
                            iVar23 = local_88 << 0x10;
                            iVar22 = local_80 << 0x10;
                        }
                        else
                        {
                            iVar6 = (int)(FUN_8001627c(iVar23 >> 0x10, iVar22 >> 0x10, (int)S16(psVar24 - 1 * 2), (int)S16(psVar24)));
                            iVar6 = (iVar6 << 0x10) >> 0xF;
                            psVar16 = (uint)((unchecked((int)0x800802D0u)) + iVar6);
                            psVar18 = (uint)((unchecked((int)0x800806D0u)) + iVar6);
                            iVar6 = FUN_800163f4((iVar23 + (S16(psVar16) * 0x100)) >> 0x10, (iVar22 + (S16(psVar18) * -0x100)) >> 0x10, (int)S16(psVar24 - 1 * 2), (int)S16(psVar24));
                            if (iVar6 < S16(local_68))
                            {
                                iVar6 = ((S16(local_68) - S32(0x800941A0)) * 2) + 0x100;
                                local_78 = 0;
                                bVar4 = true;
                                iVar23 = iVar23 - (S16(psVar16) * iVar6);
                                iVar22 = iVar22 + (S16(psVar18) * iVar6);
                            }
                        }
                        if (local_78 == 0)
                        {
                            FUN_8001a3f8((int)local_68, param_1);
                        }
                    }
                LAB_8001ac38:
                    local_90 = local_90 + 1;
                    local_68 = local_68 + 12 * 2;
                    psVar24 = psVar24 + 12 * 2;
                } while (local_90 < S32(0x8009479C));
            }
            if (bVar4)
            {
                local_68 = 0x8009EC70u;
                local_90 = 0;
                if (0 < S32(0x8009479C))
                {
                    psVar24 = 0x8009EC76u;
                    bool achou = false;
                    do
                    {
                        if (1 < S16(psVar24 + 3 * 2))
                        {
                            // O C usa "sVar1 = psVar24[2]" dentro da condicao (operador virgula).
                            sVar1 = S16(psVar24 + 2 * 2);
                            if (sVar1 != 1)
                            {
                                iVar11 = iVar23 >> 0x10;
                                iVar12 = iVar22 >> 0x10;
                                if (sVar1 == 0)
                                {
                                    if ((((iVar11 <= (S16(psVar24 - 1 * 2) + 0x20)) && (iVar12 <= (S16(psVar24) + 0x20))) && ((S16(local_68) + -0x20) <= iVar11)) && ((S16(psVar24 - 2 * 2) + -0x20) <= iVar12))
                                    {
                                        achou = true;
                                    }
                                }
                                else if (sVar1 == 2)
                                {
                                    iVar11 = (int)(FUN_8001627c(iVar11, iVar12, (int)S16(psVar24 - 1 * 2), (int)S16(psVar24)));
                                    iVar11 = (iVar11 << 0x10) >> 0xF;
                                    iVar11 = FUN_800163f4((iVar23 + ((S16(0x800802D0u + (uint)iVar11)) * 0x100)) >> 0x10, (iVar22 + ((S16(0x800806D0u + (uint)iVar11)) * -0x100)) >> 0x10, (int)S16(psVar24 - 1 * 2), (int)S16(psVar24));
                                    if (iVar11 <= S16(local_68))
                                    {
                                        achou = true;
                                    }
                                }
                            }
                        }
                        local_90 = local_90 + 1;
                        local_68 = local_68 + 12 * 2;
                        psVar24 = psVar24 + 12 * 2;
                        if (achou)
                        {
                            break;
                        }
                    } while (local_90 < S32(0x8009479C));
                    // LAB_8001ad54:
                    if (achou)
                    {
                        W32(param_2, S32((uint)(param_1 + 0x28)));
                        W32(param_3, S32((uint)(param_1 + 0x30)));
                        return 0;
                    }
                }
            }
            W32(param_2, iVar23);
            W32(param_3, iVar22);
        }
        else
        {
            local_78 = 1;
        }
        return local_78;
    }
}
