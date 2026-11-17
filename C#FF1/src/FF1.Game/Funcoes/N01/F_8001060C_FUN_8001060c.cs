// PS1 0x8001060C  FUN_8001060c
// Traduzido de: referencia/GAME/8001060C_FUN_8001060c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Aviso do Ghidra: Instruction at (ram,0x80010dd8) overlaps instruction at (ram,0x80010dd4)
// Correções pós-comparação de quadros (80010B18 tinha deslocamento errado de campos do pacote):
// - caso 2 do seletor copia 8 palavras (asm 800108BC "addi a0, s7, 4" cai em 800108C0);
// - v1 do bloco de flush de raízes é acumulado entre pacotes (ver comentário antes do loop).
// DAT_8008d494 é um ponteiro para a matriz: o valor lido é o word no endereço U32(0x8008D494),
// por isso S32(U32(0x8008D494)) e S32(U32(0x8008D494) + n*4) para as oito palavras do ctc2.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001060C)]
    public static void FUN_8001060c(uint param_1, uint param_2)   // param_1: int*, param_2: int*
    {
        short sVar1;
        uint piVar2;   // int*
        uint puVar3;   // byte*
        int iVar4;
        uint piVar5;   // int*
        uint piVar6;   // int*
        uint puVar7;   // uint*
        uint puVar8;   // byte*
        uint puVar9;   // byte*
        uint puVar10;   // uint*
        uint uVar11;
        uint puVar12;   // uint*
        uint puVar13;   // uint*
        uint puVar14;   // uint*
        uint uVar15;
        uint puVar16;   // ushort*
        uint uVar17;
        uint uVar18;
        uint uVar19;
        int iVar20;
        uint uVar21;
        uint uVar22;
        int iVar23;
        uint uVar24;
        uint uVar25;
        int iVar26;
        int iVar27;
        int iVar28;
        uint piVar29;   // int*
        int iVar30;
        int iVar31;
        uint piVar32;   // int*
        uint piVar33;   // int*

        // DAT_8008d494 (0x8008D494) guarda um PONTEIRO para 8 palavras de controle da GTE:
        // o assembly faz "lui/addiu gp; lw t8, 0x0(t8)" e depois "lw t0, 0x0(t8)".
        // DAT_8008d4b0 também é ponteiro (pacote), avançado de 40 bytes por "addi t0, t0, 40".
        // 0x800A8768/6C/70 + índice: escala 1 confirmada em "add v0, t9, t5" (t9 = 0x800A8768,
        // t5 = índice sem deslocamento); cada entrada do trio tem 4 bytes.
        iVar30 = S32(param_1);
        iVar31 = S32(param_1 + 6 * 4);
        puVar8 = 0x001FE800u;
        puVar9 = 0x001FE400u;
        piVar29 = param_1 + 8 * 4;
        piVar5 = param_1;
        piVar6 = param_2;
        FUN_80010040();
        if (((int)((short)S32(param_2 + 55 * 4))) != 0)
        {
            piVar5 = ((uint)((int)((short)S32(param_2 + 55 * 4))) & 0xFFFu) << 2;
            FUN_800101e0((int)piVar5);
        }
        if (((int)(S16((uint)(((int)param_2) + 0xDA)))) != 0)
        {
            piVar5 = ((uint)((int)(S16((uint)(((int)param_2) + 0xDA)))) & 0xFFFu) << 2;
            FUN_80010350((int)piVar5);
        }
        if (((int)((short)S32(param_2 + 54 * 4))) != 0)
        {
            piVar5 = ((uint)((int)((short)S32(param_2 + 54 * 4))) & 0xFFFu) << 2;
            FUN_800104b4((int)piVar5);
        }
        iVar4 = S32((uint)(iVar31 + ((int)param_1)));
        piVar32 = (uint)(iVar31 + ((int)param_1));
        // v1 (índice base do bloco de flush de raízes em 0x800109DC) só é zerado em 0x800106CC,
        // antes do primeiro pacote; o salto de retorno em 0x80010AB4 vai para 0x800106D0 (depois
        // desse zeramento) e o índice acumula com "add v1, v1, t9" em 0x800109F4.
        int v1 = 0;
        do
        {
            piVar2 = U32(0x8008D494);
            piVar33 = piVar32 + 1 * 4;
            if (iVar4 == 1)
            {
                FUN_80010040();
            }
            else if (iVar4 == 2)
            {
                FUN_80010028();
            }
            else
            {
                iVar28 = S32(piVar33);
                setCopControlWord(2, 0u, S32(U32(0x8008D494)));
                setCopControlWord(2, 0x800u, S32(U32(0x8008D494) + 1 * 4));
                setCopControlWord(2, 0x1000u, S32(U32(0x8008D494) + 2 * 4));
                setCopControlWord(2, 0x1800u, S32(U32(0x8008D494) + 3 * 4));
                setCopControlWord(2, 0x2000u, S32(U32(0x8008D494) + 4 * 4));
                setCopControlWord(2, 0x2800u, (S32(U32(0x8008D494) + 5 * 4)) >> 0x10);
                setCopControlWord(2, 0x3000u, (S32(U32(0x8008D494) + 6 * 4)) >> 0x10);
                setCopControlWord(2, 0x3800u, (S32(U32(0x8008D494) + 7 * 4)) >> 0x10);
                setCopReg(2, 0u, (uint)((S32(piVar32 + 3 * 4) >> 0x10) << 0x10) | ((uint)(S32(piVar32 + 2 * 4) >> 0x10) & 0xFFFFu));
                setCopReg(2, 0x800u, S32(piVar32 + 4 * 4) >> 0x10);
                copFunction(2, 0x480012u);
                iVar31 = (int)getCopReg(2, 0xC800u);
                iVar4 = (int)getCopReg(2, 0xD000u);
                iVar27 = (int)getCopReg(2, 0xD800u);
                W32(U32(0x8008D494) + 5 * 4, iVar31 << 0x10);
                W32(piVar2 + 6 * 4, iVar4 << 0x10);
                W32(piVar2 + 7 * 4, iVar27 << 0x10);
                if (S32(piVar32 + 5 * 4) != 0)
                {
                    piVar5 = (uint)(S32(piVar32 + 5 * 4) << 2);
                    FUN_800104b4((int)piVar5);
                }
                if (S32(piVar32 + 6 * 4) != 0)
                {
                    piVar5 = ((uint)(-S32(piVar32 + 6 * 4)) & 0xFFFu) << 2;
                    FUN_80010350((int)piVar5);
                }
                if (S32(piVar32 + 7 * 4) != 0)
                {
                    piVar5 = ((uint)(-S32(piVar32 + 7 * 4)) & 0xFFFu) << 2;
                    FUN_800101e0((int)piVar5);
                }
                iVar31 = S32(piVar32 + 8 * 4);
                iVar4 = (int)(S16((uint)((((int)param_2) + (iVar31 * 6)) + 0xD8)));
                if (iVar4 != 0)
                {
                    piVar5 = (uint)(iVar4 << 2);
                    FUN_800104b4((int)piVar5);
                }
                iVar4 = (int)(S16((uint)((((int)param_2) + (iVar31 * 6)) + 0xDA)));
                if (iVar4 != 0)
                {
                    piVar5 = ((uint)(-iVar4) & 0xFFFu) << 2;
                    FUN_80010350((int)piVar5);
                }
                iVar31 = (int)(S16((uint)((((int)param_2) + (iVar31 * 6)) + 0xDC)));
                if (iVar31 != 0)
                {
                    piVar5 = ((uint)(-iVar31) & 0xFFFu) << 2;
                    FUN_800101e0((int)piVar5);
                }
                if (iVar28 != 0)
                {
                    // O C salta com goto para labels dentro dos ramos (LAB_8001092c/LAB_800108c0),
                    // e o C# não permite saltar para dentro de um bloco: a escolha virou bool.
                    bool tresPalavras = false;
                    bool oitoPalavras = false;
                    if (iVar28 == 1)
                    {
                        FUN_80010350(S32(param_2) << 2);
                        piVar5 = param_2 + 51 * 4;
                        tresPalavras = true;
                    }
                    else
                    {
                        if (iVar28 == 2)
                        {
                            piVar5 = param_2 + 1 * 4;
                            oitoPalavras = true;
                        }
                        else if (iVar28 != 3)
                        {
                            if (iVar28 == 4)
                            {
                                piVar5 = param_2 + 33 * 4;
                            }
                            else if (iVar28 == 5)
                            {
                                piVar5 = param_2 + 36 * 4;
                            }
                            else if (iVar28 == 6)
                            {
                                piVar5 = param_2 + 39 * 4;
                            }
                            else if (iVar28 == 7)
                            {
                                piVar5 = param_2 + 42 * 4;
                            }
                            else if (iVar28 == 8)
                            {
                                piVar5 = param_2 + 45 * 4;
                            }
                            else
                            {
                                if (iVar28 != 9)
                                {
                                    if (iVar28 == 0xA)
                                    {
                                        piVar5 = param_2 + 17 * 4;
                                    }
                                    else
                                    {
                                        if (iVar28 != 0xB)
                                        {
                                            goto LAB_800109c4;
                                        }
                                        piVar5 = param_2 + 25 * 4;
                                    }
                                    oitoPalavras = true;
                                }
                                else
                                {
                                    piVar5 = param_2 + 48 * 4;
                                    tresPalavras = true;
                                }
                            }
                            if (!oitoPalavras)
                            {
                                tresPalavras = true;
                            }
                        }
                        else
                        {
                            piVar5 = param_2 + 9 * 4;
                            oitoPalavras = true;
                        }
                    }
                    if (tresPalavras)
                    {
                        iVar31 = S32(U32(0x8008D494) + 6 * 4);
                        iVar4 = S32(U32(0x8008D494) + 7 * 4);
                        W32(piVar5, S32(U32(0x8008D494) + 5 * 4));
                        W32(piVar5 + 1 * 4, iVar31);
                        W32(piVar5 + 2 * 4, iVar4);
                    }
                    else if (oitoPalavras)
                    {
                        iVar31 = S32(U32(0x8008D494) + 1 * 4);
                        iVar4 = S32(U32(0x8008D494) + 2 * 4);
                        iVar27 = S32(U32(0x8008D494) + 3 * 4);
                        iVar28 = S32(U32(0x8008D494) + 4 * 4);
                        iVar20 = S32(U32(0x8008D494) + 5 * 4);
                        iVar23 = S32(U32(0x8008D494) + 6 * 4);
                        iVar26 = S32(U32(0x8008D494) + 7 * 4);
                        W32(piVar5, S32(U32(0x8008D494)));
                        W32(piVar5 + 1 * 4, iVar31);
                        W32(piVar5 + 2 * 4, iVar4);
                        W32(piVar5 + 3 * 4, iVar27);
                        W32(piVar5 + 4 * 4, iVar28);
                        W32(piVar5 + 5 * 4, iVar20);
                        W32(piVar5 + 6 * 4, iVar23);
                        W32(piVar5 + 7 * 4, iVar26);
                    }
                }
            LAB_800109c4:
                iVar31 = S32(piVar29);
                piVar29 = piVar29 + 1 * 4;
                if (iVar31 != 0)
                {
                    FUN_80010170();
                    // O C lê o índice (metade alta, uVar34 >> 0x20, do "retorno" undefined8 que o
                    // Ghidra perdeu) de v1; FUN_80010170 é void e não escreve v1.
                    iVar4 = v1;
                    puVar10 = (uint)((iVar4 * 8) + iVar30);
                    puVar14 = puVar8 + (uint)(iVar4 * 4);
                    puVar16 = puVar9 + (uint)(iVar4 * 2);
                    v1 = v1 + iVar31;
                    do
                    {
                        // O C mostra variáveis-lixo (in_zero, extraout_at, uVar34, piVar5, piVar6)
                        // no 2º argumento de setCopReg; o assembly faz lwc2 gte0..gte5, ou seja,
                        // os registradores são 0, 1, 2, 3, 4 e 5.
                        setCopReg(2, 0u, U32(puVar10));
                        setCopReg(2, 1u, U32(puVar10 + 1 * 4));
                        setCopReg(2, 2u, U32(puVar10 + 2 * 4));
                        setCopReg(2, 3u, U32(puVar10 + 3 * 4));
                        setCopReg(2, 4u, U32(puVar10 + 4 * 4));
                        setCopReg(2, 5u, U32(puVar10 + 5 * 4));
                        copFunction(2, 0x280030u);
                        puVar10 = puVar10 + 6 * 4;
                        iVar31 = iVar31 + -3;
                        uVar18 = getCopReg(2, 0xCu);
                        W32(puVar14, uVar18);
                        uVar18 = getCopReg(2, 0xDu);
                        W32(puVar14 + 1 * 4, uVar18);
                        uVar18 = getCopReg(2, 0xEu);
                        W32(puVar14 + 2 * 4, uVar18);
                        uVar18 = getCopReg(2, 0x8800u);
                        uVar21 = getCopReg(2, 0x9000u);
                        uVar24 = getCopReg(2, 0x9800u);
                        W16(puVar16, (short)uVar18);
                        W16(puVar16 + 1 * 2, (short)uVar21);
                        W16(puVar16 + 2 * 2, (short)uVar24);
                        puVar14 = puVar14 + 3 * 4;
                        puVar16 = puVar16 + 3 * 2;
                    } while (0 < iVar31);
                }
                if (S32(piVar32 + 9 * 4) != 0)
                {
                    piVar5 = (uint)(S32(piVar32 + 9 * 4) << 2);
                    FUN_800104b4((int)piVar5);
                }
                if (S32(piVar32 + 10 * 4) != 0)
                {
                    piVar5 = ((uint)(-S32(piVar32 + 10 * 4)) & 0xFFFu) << 2;
                    FUN_80010350((int)piVar5);
                }
                piVar33 = piVar32 + 12 * 4;
                if (S32(piVar32 + 11 * 4) != 0)
                {
                    piVar5 = ((uint)(-S32(piVar32 + 11 * 4)) & 0xFFFu) << 2;
                    FUN_800101e0((int)piVar5);
                }
            }
            iVar4 = S32(piVar33);
            piVar32 = piVar33;
        } while (iVar4 != 0);
        FUN_80010028();
        puVar3 = U32(0x8008D4D8);
        iVar30 = (int)U32(0x8008D4B4);
        puVar7 = (uint)S32(param_1 + 2 * 4);
        iVar31 = S32(param_1 + 3 * 4);
        // LAB_80010eb0 (rodapé do while) é alvo de um goto vindo de fora do while, o que o C#
        // proíbe; essa entrada usa o bool e o rótulo limpa o bool.
        bool irParaRodape = false;
        do
        {
            while (true)
            {
                if (!irParaRodape)
                {
                    uVar19 = U32(puVar7 + 1 * 4);
                    uVar15 = U32(puVar7);
                    uVar11 = uVar15 & 0xFFFFu;
                    if (((int)uVar19) < 0)
                    {
                        break;
                    }
                    if ((0 < S16(puVar9 + (uVar11 >> 1))) && (0 < (S16(puVar9 + ((uVar19 & 0xFFFFu) >> 1)))))
                    {
                        iVar4 = (((int)S16(puVar9 + (uVar11 >> 1))) + ((int)(S16(puVar9 + ((uVar19 & 0xFFFFu) >> 1))))) >> 3;
                        if ((iVar4 + -0x2000) < 1)
                        {
                            uVar11 = U32(puVar8 + uVar11);
                            uVar15 = U32(puVar8 + (uVar15 >> 0x10));
                            uVar17 = U32(puVar8 + (uVar19 & 0xFFFFu));
                            uVar19 = U32(puVar8 + (uVar19 >> 0x10));
                            if (((((uVar11 & 0xFFFFu) < 0x140u) || ((uVar15 & 0xFFFFu) < 0x140u)) || ((uVar17 & 0xFFFFu) < 0x140u)) || ((uVar19 & 0xFFFFu) < 0x140u))
                            {
                                setCopReg(2, 0x6000u, uVar11);
                                if (((((int)uVar11) < 1) && (((int)uVar15) < 1)) && (((int)uVar17) < 1))
                                {
                                    setCopReg(2, 0x7000u, uVar17);
                                    if (((int)uVar19) < 0)
                                    {
                                        goto LAB_80010eb0;
                                    }
                                }
                                else
                                {
                                    setCopReg(2, 0x7000u, uVar17);
                                }
                                setCopReg(2, 0x6800u, uVar15);
                                sVar1 = S16(puVar3 + (uint)(iVar4 * 2));
                                copFunction(2, 0x140006u);
                                uVar25 = U32(puVar7 + 2 * 4);
                                uVar22 = uVar25 >> 0x10;
                                iVar4 = (int)getCopReg(2, 0xC000u);
                                if (((uVar25 & 1u) != 0u) || (-1 < iVar4))
                                {
                                    if ((uVar25 & 2u) == 0u)
                                    {
                                        W32(U32(0x8008D4B0) + 2 * 4, uVar11);
                                        W32(U32(0x8008D4B0) + 4 * 4, uVar15);
                                        W32(U32(0x8008D4B0) + 6 * 4, uVar19);
                                        W32(U32(0x8008D4B0) + 8 * 4, uVar17);
                                    }
                                    else
                                    {
                                        W32(U32(0x8008D4B0) + 2 * 4, uVar15);
                                        W32(U32(0x8008D4B0) + 4 * 4, uVar11);
                                        W32(U32(0x8008D4B0) + 6 * 4, uVar17);
                                        W32(U32(0x8008D4B0) + 8 * 4, uVar19);
                                    }
                                    uVar11 = U32(0x800A876C + uVar22);
                                    uVar18 = U32(0x800A8770 + uVar22);
                                    uVar15 = U32(0x800A8768 + uVar22) & 1u;
                                    if (U32(0x8008D4C0) != 0u)
                                    {
                                        uVar11 = (uVar11 & 0xFF9FFFFFu) | ((U32(0x8008D4C0) + 0xFFFFFFFFu) * 0x200000u);
                                    }
                                    W32(U32(0x8008D4B0) + 3 * 4, U32(0x800A8768 + uVar22) - uVar15);
                                    W32(U32(0x8008D4B0) + 5 * 4, uVar11);
                                    W16(U32(0x8008D4B0) + 7 * 4, (short)uVar18);
                                    W16(U32(0x8008D4B0) + 9 * 4, (short)(uVar18 >> 0x10));
                                    W32(U32(0x8008D4B0) + 1 * 4, (uVar15 << 0x19) | U32(0x8008D4BC));
                                    puVar12 = (uint)(iVar30 + sVar1);
                                    W32(U32(0x8008D4B0), U32(puVar12) | 0x9000000u);
                                    uVar11 = U32(0x8008D4B0) & 0xFFFFFFu;
                                    W32(0x8008D4B0, U32(0x8008D4B0) + 10 * 4);
                                    W32(puVar12, uVar11);
                                }
                            }
                        }
                    }
                }
            LAB_80010eb0:
                irParaRodape = false;
                iVar31 = iVar31 + -1;
                puVar7 = puVar7 + 3 * 4;
                if (iVar31 == 0)
                {
                    W32(0x8008D4BC, 0x2D000000u);
                    W32(0x8008D4C0, 0u);
                    return;
                }
            }
            iVar4 = iVar31 + -1;
            iVar27 = (((int)S16(puVar9 + (uVar11 >> 1))) + ((int)S16(puVar9 + (uVar15 >> 0x11)))) >> 3;
            if ((0 < (iVar27 + -0x1FFC)) || (iVar27 < 1))
            {
                irParaRodape = true;
                continue;
            }
            uVar11 = U32(puVar8 + uVar11);
            uVar15 = U32(puVar8 + (uVar15 >> 0x10));
            sVar1 = S16(puVar3 + (uint)(iVar27 * 2));
            W32(U32(0x8008D4B0) + 1 * 4, U32(puVar7 + 2 * 4));
            W32(U32(0x8008D4B0) + 2 * 4, uVar11);
            W32(U32(0x8008D4B0) + 3 * 4, uVar15);
            puVar13 = (uint)(iVar30 + sVar1);
            puVar7 = puVar7 + 3 * 4;
            W32(U32(0x8008D4B0), U32(puVar13) | 0x3000000u);
            puVar12 = U32(0x8008D4B0) + 4 * 4;
            W32(puVar13, U32(0x8008D4B0));
            iVar31 = iVar4;
            W32(0x8008D4B0, puVar12);
            if (iVar4 == 0)
            {
                W32(0x8008D4BC, 0x2D000000u);
                W32(0x8008D4C0, 0u);
                return;
            }
        } while (true);
    }
}
