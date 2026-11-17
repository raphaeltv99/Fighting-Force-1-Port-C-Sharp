// PS1 0x80011594  FUN_80011594
// Traduzido de: referencia/GAME/80011594_FUN_80011594.c
// Funcao marcada BLOQUEADA por "artefato do Ghidra: in_at"; resolvida com o desmonte (desmontar.py):
// os seis primeiros setCopReg do C usam nomes falsos de registrador (in_zero/in_at/iVar7/iVar8/
// param_1/param_2); o assembly (80011668-8001167C) mostra lwc2 gte0..gte5, ou seja
// 0, 0x800, 0x1000, 0x1800, 0x2000 e 0x2800. O aviso de instrucao sobreposta em 0x80011868 e o
// desvio para o slot de atraso do mtc2; o C ja o representa corretamente.
// param_2 vem de a1, que a funcao sobrescreve logo no inicio; o C o usa apenas como nome falso de
// registrador, entao o parametro fica na assinatura mas nao e usado.
// Diferencas quanto a 80010B18: o laco de faces calcula a cor de fade a partir de DAT_80011590
// (800117B8-800117EC), nao aplica a mascara 0xFF9FFFFF no tpage e, na saida, grava apenas
// DAT_8008D4BC (nao zera DAT_8008D4C0).
// DAT_8008d494 e ponteiro para a matriz de rotacao: o C usa *DAT_8008d494 e DAT_8008d494[n],
// entao o primeiro ctc2 le U32(U32(0x8008D494)) e os demais U32(U32(0x8008D494) + n*4).
// Os dois shorts dos UVs sao *(short *)(DAT_8008d4b0 + 7) e + 9: words 7 e 9 (offsets 28 e 36).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80011594)]
    public static void FUN_80011594(uint param_1, uint param_2, int param_3)
    {
        bool bVar1;
        short sVar2;
        uint puVar3;   // undefined4*
        uint puVar4;   // undefined2*
        uint puVar5;   // undefined*
        uint puVar6;   // undefined2*
        int iVar7;
        int iVar8;
        uint uVar9;
        uint puVar10;  // uint*
        uint puVar11;  // undefined4*
        uint puVar12;  // undefined2*
        uint puVar13;  // undefined4*
        int iVar14;
        uint uVar15;
        uint puVar16;  // uint*
        uint puVar17;  // uint*
        uint uVar18;
        uint uVar19;
        uint uVar20;
        uint uVar21;
        uint uVar22;
        int iVar23;
        uint uVar24;
        uint uVar25;
        int iVar26;
        uint uVar27;
        int iVar28;

        setCopControlWord(2, 0, U32(U32(0x8008D494)));
        setCopControlWord(2, 0x800, U32(U32(0x8008D494) + 1 * 4));
        setCopControlWord(2, 0x1000, U32(U32(0x8008D494) + 2 * 4));
        setCopControlWord(2, 0x1800, U32(U32(0x8008D494) + 3 * 4));
        setCopControlWord(2, 0x2000, U32(U32(0x8008D494) + 4 * 4));
        setCopControlWord(2, 0x2800, (uint)(S32(U32(0x8008D494) + 5 * 4) >> 0x10));
        setCopControlWord(2, 0x3000, (uint)(S32(U32(0x8008D494) + 6 * 4) >> 0x10));
        setCopControlWord(2, 0x3800, (uint)(S32(U32(0x8008D494) + 7 * 4) >> 0x10));
        iVar14 = S32(param_1 + 1 * 4);
        puVar13 = U32(param_1);
        iVar7 = iVar14 + -0x7F;
        iVar8 = iVar14 + -0xC1;
        if (iVar7 < 0)
        {
            puVar11 = 0x1F800000u;
            puVar12 = 0x1F800200u;
        }
        else
        {
            bVar1 = iVar8 < 0;
            iVar8 = iVar14 + -0x181;
            if (bVar1)
            {
                puVar12 = 0x001FE400u;
                puVar11 = 0x1F800000u;
            }
            else if (iVar8 < 0)
            {
                puVar11 = 0x001FE800u;
                puVar12 = 0x1F800000u;
            }
            else
            {
                puVar11 = 0x001FE800u;
                puVar12 = 0x001FE400u;
            }
        }
        setCopReg(2, 0, U32(puVar13 + 0 * 4));
        setCopReg(2, 0x800, U32(puVar13 + 1 * 4));
        setCopReg(2, 0x1000, U32(puVar13 + 2 * 4));
        setCopReg(2, 0x1800, U32(puVar13 + 3 * 4));
        setCopReg(2, 0x2000, U32(puVar13 + 4 * 4));
        setCopReg(2, 0x2800, U32(puVar13 + 5 * 4));
        copFunction(2, 0x280030);
        iVar14 = iVar14 + -3;
        uVar20 = getCopReg(2, 0xc);
        W32(puVar11 + 0 * 4, uVar20);
        uVar20 = getCopReg(2, 0xd);
        W32(puVar11 + 1 * 4, uVar20);
        uVar20 = getCopReg(2, 0xe);
        W32(puVar11 + 2 * 4, uVar20);
        uVar20 = getCopReg(2, 0x8800);
        uVar22 = getCopReg(2, 0x9000);
        uVar25 = getCopReg(2, 0x9800);
        puVar3 = puVar11;
        puVar6 = puVar12;
        do
        {
            puVar4 = puVar6;
            setCopReg(2, 0, U32(puVar13 + 6 * 4));
            setCopReg(2, 0x800, U32(puVar13 + 7 * 4));
            setCopReg(2, 0x1000, U32(puVar13 + 8 * 4));
            setCopReg(2, 0x1800, U32(puVar13 + 9 * 4));
            setCopReg(2, 0x2000, U32(puVar13 + 10 * 4));
            setCopReg(2, 0x2800, U32(puVar13 + 0xB * 4));
            copFunction(2, 0x280030);
            W16(puVar4 + 0 * 2, (ushort)(short)uVar20);
            W16(puVar4 + 1 * 2, (ushort)(short)uVar22);
            W16(puVar4 + 2 * 2, (ushort)(short)uVar25);
            iVar14 = iVar14 + -3;
            uVar20 = getCopReg(2, 0xc);
            W32(puVar3 + 3 * 4, uVar20);
            uVar20 = getCopReg(2, 0xd);
            W32(puVar3 + 4 * 4, uVar20);
            uVar20 = getCopReg(2, 0xe);
            W32(puVar3 + 5 * 4, uVar20);
            uVar20 = getCopReg(2, 0x8800);
            uVar22 = getCopReg(2, 0x9000);
            uVar25 = getCopReg(2, 0x9800);
            puVar13 = puVar13 + 6 * 4;
            puVar3 = puVar3 + 3 * 4;
            puVar6 = puVar4 + 3 * 2;
        } while (0 < iVar14);
        W16(puVar4 + 3 * 2, (ushort)(short)uVar20);
        W16(puVar4 + 4 * 2, (ushort)(short)uVar22);
        W16(puVar4 + 5 * 2, (ushort)(short)uVar25);
        puVar5 = U32(0x8008D4D8);
        iVar8 = S32(0x8008D4B4);
        iVar7 = S32(0x80011590);
        puVar10 = U32(param_1 + 2 * 4);
        iVar14 = S32(param_1 + 3 * 4);
        // DAT_8008d4b0 e o ponteiro corrente da lista de desenho: o C o atualiza a cada face;
        // o assembly guarda o valor em t0 e so grava a global na saida (8001196C).
        // O C salta para LAB_80011938 (fim da face: iVar14--, puVar10 += 3, saida quando iVar14 == 0)
        // em quatro pontos; aqui o trecho e repetido nos dois caminhos (3D e poligono plano).
        uint ot = U32(0x8008D4B0);
        do
        {
            bool plano = false;
            while (true)
            {
                uVar21 = U32(puVar10 + 1 * 4);
                uVar18 = U32(puVar10 + 0 * 4);
                uVar15 = uVar18 & 0xFFFF;
                if ((int)uVar21 < 0)
                {
                    plano = true;
                    break;
                }
                iVar23 = S16((uVar15 >> 1) + puVar12);
                if ((0 < iVar23) &&
                    (0 < (iVar26 = S16(((uVar21 & 0xFFFF) >> 1) + puVar12))))
                {
                    iVar23 = iVar23 + iVar26 + param_3;
                    uVar9 = 0x2D000000u;
                    iVar26 = (iVar23 >> 1) - iVar7;
                    iVar28 = iVar26 + 0x800;
                    if (iVar26 < 1)
                    {
                        if (-1 < iVar28)
                        {
                            uVar9 = (uint)(0x80 - (iVar28 >> 4));
                            uVar9 = uVar9 | 0x2C000000u | uVar9 * 0x100u | uVar9 * 0x10000u;
                        }
                        iVar23 = iVar23 >> 3;
                        if (iVar23 + -0x2000 < 1)
                        {
                            uVar15 = U32(uVar15 + puVar11);
                            uVar18 = U32((uVar18 >> 0x10) + puVar11);
                            uVar19 = U32((uVar21 & 0xFFFF) + puVar11);
                            uVar21 = U32((uVar21 >> 0x10) + puVar11);
                            if (((((uVar15 & 0xFFFF) < 0x140) || ((uVar18 & 0xFFFF) < 0x140)) ||
                                ((uVar19 & 0xFFFF) < 0x140)) || ((uVar21 & 0xFFFF) < 0x140))
                            {
                                setCopReg(2, 0x6000, uVar15);
                                bool sair = false;
                                if ((((int)uVar15 < 1) && ((int)uVar18 < 1)) && ((int)uVar19 < 1))
                                {
                                    setCopReg(2, 0x7000, uVar19);
                                    if ((int)uVar21 < 0)
                                    {
                                        sair = true;
                                    }
                                }
                                else
                                {
                                    setCopReg(2, 0x7000, uVar19);
                                }
                                if (!sair)
                                {
                                    setCopReg(2, 0x6800, uVar18);
                                    sVar2 = S16(puVar5 + (uint)(iVar23 * 2));
                                    copFunction(2, 0x140006);
                                    uVar27 = U32(puVar10 + 2 * 4);
                                    uVar24 = uVar27 >> 0x10;
                                    iVar23 = (int)getCopReg(2, 0xc000);
                                    if (((uVar27 & 1) != 0) || (-1 < iVar23))
                                    {
                                        if ((uVar27 & 2) == 0)
                                        {
                                            W32(ot + 2 * 4, uVar15);
                                            W32(ot + 4 * 4, uVar18);
                                            W32(ot + 6 * 4, uVar21);
                                            W32(ot + 8 * 4, uVar19);
                                        }
                                        else
                                        {
                                            W32(ot + 2 * 4, uVar18);
                                            W32(ot + 4 * 4, uVar15);
                                            W32(ot + 6 * 4, uVar19);
                                            W32(ot + 8 * 4, uVar21);
                                        }
                                        uVar15 = U32(0x800A876C + uVar24);
                                        uVar20 = U32(0x800A8770 + uVar24);
                                        uVar18 = U32(0x800A8768 + uVar24) & 1;
                                        W32(ot + 3 * 4, U32(0x800A8768 + uVar24) - uVar18);
                                        W32(ot + 5 * 4, uVar15);
                                        W16(ot + 7 * 4, (ushort)uVar20);
                                        W16(ot + 9 * 4, (ushort)(uVar20 >> 0x10));
                                        W32(ot + 1 * 4, (uVar18 << 0x19) | uVar9);
                                        puVar16 = (uint)(iVar8 + (int)sVar2);
                                        W32(ot + 0 * 4, U32(puVar16) | 0x9000000u);
                                        uVar15 = ot & 0xFFFFFFu;
                                        ot = ot + 10 * 4;
                                        W32(puVar16, uVar15);
                                    }
                                }
                            }
                        }
                    }
                }
                break;
            }
            if (plano)
            {
                // Poligono plano: dois indices por palavra; a segunda palavra com sinal negativo.
                iVar23 = iVar14 + -1;
                iVar26 = S16((uVar15 >> 1) + puVar12) + S16((uVar18 >> 0x11) + puVar12) >> 3;
                if (!((0 < iVar26 + -0x1FFC) || (iVar26 < 1)))
                {
                    uVar15 = U32(uVar15 + puVar11);
                    uVar18 = U32((uVar18 >> 0x10) + puVar11);
                    sVar2 = S16(puVar5 + (uint)(iVar26 * 2));
                    W32(ot + 1 * 4, U32(puVar10 + 2 * 4));
                    W32(ot + 2 * 4, uVar15);
                    W32(ot + 3 * 4, uVar18);
                    puVar17 = (uint)(iVar8 + (int)sVar2);
                    puVar10 = puVar10 + 3 * 4;
                    W32(ot + 0 * 4, U32(puVar17) | 0x3000000u);
                    puVar16 = ot + 4 * 4;
                    W32(puVar17, ot);
                    iVar14 = iVar23;
                    ot = puVar16;
                    if (iVar23 == 0)
                    {
                        W32(0x8008D4BC, 0x2D000000u);
                        W32(0x8008D4B0, ot);
                        return;
                    }
                    continue;
                }
            }
            // LAB_80011938
            iVar14 = iVar14 + -1;
            puVar10 = puVar10 + 3 * 4;
            if (iVar14 == 0)
            {
                W32(0x8008D4BC, 0x2D000000u);
                W32(0x8008D4B0, ot);
                return;
            }
        } while (true);
    }
}
