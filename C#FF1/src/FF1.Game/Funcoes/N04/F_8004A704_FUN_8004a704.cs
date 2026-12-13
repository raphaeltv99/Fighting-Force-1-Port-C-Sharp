// PS1 0x8004A704  FUN_8004a704
// Traduzido de: referencia/GAME/8004A704_FUN_8004a704.c
// Revisado conforme docs/05_TRADUTOR.md (funcao grande: trechos comentados).
// Globais do cabecalho do .c nao usadas no corpo: 0x8007F358 0x8007F35C 0x8007F360 0x8007F36C
// 0x8007F378 0x80093D20 0x80093D24 0x80093D58 0x80093D60 0x80093DD0 0x80093E18 0x800940B0
// 0x800940B8 0x800940BC 0x800941A4 0x800942DC 0x800944DC 0x800945D0 0x80094674 0x80094798
// 0x800947D8 0x800B4348 0x800B443C 0x800B452A 0x800B4532 0x800B4534 0x800B4550 0x800B4577
// 0x800B45B8 0x800B45BC 0x800B461E 0x800B4626 0x800B4628 0x800B466B 0x800B46AC 0x800B7060.
// Os offsets psVar6[-0xe]=0x800B4534, psVar6[-0x13]=0x800B452A e psVar6[-0xf]=0x800B4532
// entram como deslocamentos de ponteiro (passo 0x7a shorts = 0xF4 bytes).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004A704)]
    public static void FUN_8004a704()
    {
        short sVar1;
        bool bVar2;
        int iVar3;
        short sVar4;
        int iVar5;
        uint psVar6;   // short*
        int iVar7;
        int iVar8;
        uint uVar9;
        uint piVar10;   // int*
        int iVar11;
        short sVar12;

        sVar12 = 0;
        if ((S32(0x80094798) == S32(0x80093DD0)) && (S32(0x800944DC) < S32(0x80093E18)))
        {
            W32(0x80094798, S32(0x80094798) + 0x1E);
            W32(0x800947D8, 0u);
            W32(0x80093E18, S32(0x80093E18) + -1);
        }
        if ((S32(0x80093DD0) & 0xF) == 0)
        {
            W32(0x80093D24, S32(0x80093D24) + 1);
        }
        bVar2 = 0x30 < S32(0x80093D24);
        if (bVar2)
        {
            W32(0x80093D24, S32(0x80093D24) + -0x30);
        }
        W32(0x80093D20, (uint)(bVar2 ? 1 : 0));
        iVar11 = 2;
        FUN_8004a4cc();
        iVar5 = 0x1E8;
        do
        {
            if (S16((uint)(unchecked((int)0x800B434Cu) + (uint)iVar5)) != -1)
            {
                if (S8(0x800B438F + (uint)iVar5) != 0)
                {
                    W32(0x80093D24, S32(0x80093D24) + 1);
                }
                if ((S32(0x80093D20) != 0) && (S32((uint)(unchecked((int)0x800B43D0u) + (uint)iVar5)) < 4))
                {
                    W32((uint)(unchecked((int)0x800B43D0u) + (uint)iVar5), S32((uint)(unchecked((int)0x800B43D0u) + (uint)iVar5)) + 1);
                    W32(0x800B43D4u + (uint)iVar5, 0u);
                }
                if (U32(0x800B7060u + (uint)(S16((uint)(unchecked((int)0x800B434Cu) + (uint)iVar5)) * 4)) != 0u)
                {
                    // MIPS 0x8004A8A8: jalr com apenas a0 = iVar11 (a1-a3 sao lixo dos chamadores)
                    Despacho.Chamar(U32(0x800B7060u + (uint)(S16((uint)(unchecked((int)0x800B434Cu) + (uint)iVar5)) * 4)), (uint)iVar11);
                }
            }
            iVar11 = iVar11 + 1;
            iVar5 = iVar5 + 0xF4;
        } while (iVar11 < 8);
        // C: if ((g_level < 2 || g_level == 3 || g_level == 0x11) && (iVar5 = 0, 0 < DAT_800942dc))
        // sltiu em 0x8004A8CC: comparação sem sinal.
        if (((U32(Enderecos.g_level) < 2u) || (S32(Enderecos.g_level) == 3)) || (S32(Enderecos.g_level) == 0x11))
        {
            iVar5 = 0;
            if (0 < S32(0x800942DC))
            {
                piVar10 = 0x800940B8u;
                iVar11 = 0;
                do
                {
                    iVar8 = 0x7FFF;
                    iVar7 = 2;
                    psVar6 = 0x800B4550u;
                    do
                    {
                        // C: psVar6[-0xe] (0x800B4534), psVar6[-0x13] (0x800B452A), psVar6[-0xf] (0x800B4532)
                        if (S16(psVar6 - 0x1Cu) != -1)
                        {
                            iVar3 = FUN_800163f4(S16(U32(piVar10) + 6u), S16(U32(piVar10) + 0xEu), S16(psVar6 - 0x26u), S16(psVar6 - 0x1Eu));
                            if ((iVar3 < iVar8) && (0 < S16(psVar6)))
                            {
                                iVar8 = iVar3;
                            }
                        }
                        iVar7 = iVar7 + 1;
                        psVar6 = psVar6 + 0xF4u;   // C: psVar6 + 0x7a
                    } while (iVar7 < 8);
                    // C: if ((DAT_800941a4 == 1) && (iVar7 = 0, 0 < DAT_800940b0))
                    if ((S8(0x800941A4) == 1) && (0 < S32(0x800940B0)))
                    {
                        iVar7 = 0;
                        iVar3 = 0;
                        do
                        {
                            if (S32(Enderecos.g_level) == 0)
                            {
                                // conferir-ignora: LAB_8004a9f4 — o rótulo comum virou os dois testes estruturados.
                                // 8004A9AC–8004A9B0: lui 0x0A5F + ori 0xFFFF = 0x0A5FFFFF.
                                if (!(0x0A5FFFFF < S32(0x800B4348u + (uint)iVar3)))
                                {
                                    iVar8 = 0;
                                }
                            }
                            else if (S32(Enderecos.g_level) == 1)
                            {
                                // 8004A9B4–8004A9C0: 0x02FFFFFE e 0x077FFFFF.
                                if (!(0x02FFFFFEu < (U32(0x800B4348u + (uint)iVar3) + 0x077FFFFFu)))
                                {
                                    iVar8 = 0;
                                }
                            }
                            iVar7 = iVar7 + 1;
                            iVar3 = iVar3 + 0xF4;
                        } while (iVar7 < S32(0x800940B0));
                    }
                    // C: LAB_8004aa60 (bVar2 = uVar9 < 0x180)
                    if ((S32(Enderecos.g_level) == 3) && (0 < S32(0x80093D60)))
                    {
                        uVar9 = 0x200u;
                        bVar2 = uVar9 < 0x180u;
                    }
                    else
                    {
                        bVar2 = iVar8 < 0x180;
                        // C: && (bVar2 = iVar8 < 0x180, 0 < DAT_80093d60)
                        if ((S32(Enderecos.g_level) == 0x11) && (0 < S32(0x80093D60)))
                        {
                            uVar9 = 0u;
                            bVar2 = uVar9 < 0x180u;
                        }
                    }
                    if (bVar2)
                    {
                        if (S32(Enderecos.g_level) == 0)
                        {
                            sVar12 = S16(0x8007F358u + (uint)iVar11);
                        }
                        else if (S32(Enderecos.g_level) == 1)
                        {
                            sVar12 = S16(0x8007F360u + (uint)iVar11);
                            if (iVar5 == 4)
                            {
                                W32(0x800945D0, 0x3Cu);
                                if (S32(0x80094674) == 0)
                                {
                                    FUN_80056670(0x7C, 0xFF, 0x1900);
                                }
                                if (S32(0x80094674) < 0x20)
                                {
                                    // C: LAB_8004ad38
                                    W32(0x80094674, S32(0x80094674) + 2);
                                }
                            }
                            else if (S16(U32(piVar10) + 0x1Eu) == 0)
                            {
                                FUN_80056670(0x6C, 0x7F, 0x1B00);
                                W16(U32(piVar10) + 0x1Eu, (ushort)1);
                            }
                        }
                        else if (S32(Enderecos.g_level) == 3)
                        {
                            if (S16(U32(piVar10) + 0x1Eu) == 0)
                            {
                                FUN_80056670(0x6C, 0x7F, 0x1B00);
                                W16(U32(piVar10) + 0x1Eu, (ushort)1);
                            }
                            sVar12 = S16(0x8007F378u + (uint)iVar11);
                        }
                        else if (S32(Enderecos.g_level) == 0x11)
                        {
                            W32(0x800945D0, 0x3Cu);
                            if (S32(0x80094674) < 0x40)
                            {
                                // C: LAB_8004ad38
                                W32(0x80094674, S32(0x80094674) + 8);
                            }
                        }
                    }
                    else if (S32(Enderecos.g_level) == 0)
                    {
                        sVar12 = S16(0x8007F35Cu + (uint)iVar11);
                    }
                    else if (S32(Enderecos.g_level) == 1)
                    {
                        sVar12 = S16(0x8007F36Cu + (uint)iVar11);
                        // MIPS 0x8004ABE0: lhu + subu (mesmo resultado de 16 bits)
                        sVar4 = (short)(sVar12 - S16(U32(piVar10) + 0x10u));
                        if (iVar5 == 4)
                        {
                            if (0 < S32(0x800945D0))
                            {
                                W32(0x800945D0, S32(0x800945D0) + -1);
                            }
                            if (S32(0x800945D0) == 0)
                            {
                                if (S32(0x80094674) == 0x20)
                                {
                                    uVar9 = rand();
                                    FUN_80056670(0x7C, 0xFF, (int)((uVar9 & 0x1FFu) | 0x1800u));
                                }
                                if (0 < S32(0x80094674))
                                {
                                    // C: LAB_8004ad38 (iVar8 = DAT + -2)
                                    W32(0x80094674, S32(0x80094674) + -2);
                                }
                            }
                        }
                        else if ((S16(U32(piVar10) + 0x1Eu) == 1) && ((ushort)((uint)sVar4 + 0x1FFu) < 0x3FF))
                        {
                            // C: joined_r0x8004aca8
                            uVar9 = rand();
                            FUN_80056670(0x6D, 0x4F, (int)((uVar9 & 0x1FFu) | 0x1A00u));
                            W16(U32(piVar10) + 0x1Eu, (ushort)0);
                        }
                    }
                    else
                    {
                        if (S32(Enderecos.g_level) == 3)
                        {
                            sVar1 = S16(U32(piVar10) + 0x1Eu);
                            sVar12 = 0;
                            sVar4 = (short)(-(S16(U32(piVar10) + 0x10u)));
                            // C: joined_r0x8004aca8
                            if ((sVar1 == 1) && ((ushort)((uint)sVar4 + 0x1FFu) < 0x3FF))
                            {
                                uVar9 = rand();
                                FUN_80056670(0x6D, 0x4F, (int)((uVar9 & 0x1FFu) | 0x1A00u));
                                W16(U32(piVar10) + 0x1Eu, (ushort)0);
                            }
                        }
                        if (S32(Enderecos.g_level) == 0x11)
                        {
                            if (0 < S32(0x800945D0))
                            {
                                W32(0x800945D0, S32(0x800945D0) + -1);
                            }
                            if (S32(0x800945D0) == 0)
                            {
                                if (0 < S32(0x80094674))
                                {
                                    // C: LAB_8004ad38 (iVar8 = DAT + -8)
                                    W32(0x80094674, S32(0x80094674) + -8);
                                }
                            }
                        }
                    }
                    iVar8 = S32(piVar10);
                    piVar10 = piVar10 + 4u;
                    sVar1 = S16((uint)(iVar8 + 0x10));
                    iVar11 = iVar11 + 2;
                    iVar5 = iVar5 + 1;
                    bVar2 = iVar5 < S32(0x800942DC);
                    W16((uint)(iVar8 + 0x10), (ushort)(sVar1 + (((short)(sVar12 - sVar1)) >> 2)));
                } while (bVar2);
            }
        }
        return;
    }
}
