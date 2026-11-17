// PS1 0x80010B18  FUN_80010b18
// Traduzido de: referencia/GAME/80010B18_FUN_80010b18.c
// Funcao marcada BLOQUEADA por "artefato do Ghidra: in_at"; resolvida com o desmonte (desmontar.py):
// os seis primeiros setCopReg do C usam nomes falsos de registrador (in_zero/in_at/iVar7/iVar8/
// param_1/param_2); o assembly (80010BEC-80010C00) mostra lwc2 gte0..gte5, ou seja
// 0, 0x800, 0x1000, 0x1800, 0x2000 e 0x2800. O aviso de instrucao sobreposta em 0x80010DD8 e o
// desvio para o slot de atraso do mtc2; o C ja o representa corretamente.
// param_2 vem de a1, que a funcao sobrescreve logo no inicio; o C o usa apenas como nome falso de
// registrador, entao o parametro fica na assinatura mas nao e usado.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80010B18)]
    public static void FUN_80010b18(uint param_1, uint param_2, int param_3)
    {
        bool bVar1;
        short sVar2;
        uint puVar3;   // undefined4*
        uint puVar4;   // undefined2*
        uint puVar5;   // undefined*
        uint puVar6;   // undefined2*
        int iVar7;
        int iVar8;
        uint puVar9;   // uint*
        uint puVar10;  // undefined4*
        uint puVar11;  // undefined2*
        uint puVar12;  // undefined4*
        int iVar13;
        uint uVar14;
        uint puVar15;  // uint*
        uint puVar16;  // uint*
        uint uVar17;
        uint uVar18;
        uint uVar19;
        uint uVar20;
        uint uVar21;
        uint uVar22;
        uint uVar23;
        int iVar24;
        uint uVar25;

        setCopControlWord(2, 0, U32(U32(0x8008D494)));
        setCopControlWord(2, 0x800, U32(U32(0x8008D494) + 1 * 4));
        setCopControlWord(2, 0x1000, U32(U32(0x8008D494) + 2 * 4));
        setCopControlWord(2, 0x1800, U32(U32(0x8008D494) + 3 * 4));
        setCopControlWord(2, 0x2000, U32(U32(0x8008D494) + 4 * 4));
        setCopControlWord(2, 0x2800, (uint)(S32(U32(0x8008D494) + 5 * 4) >> 0x10));
        setCopControlWord(2, 0x3000, (uint)(S32(U32(0x8008D494) + 6 * 4) >> 0x10));
        setCopControlWord(2, 0x3800, (uint)(S32(U32(0x8008D494) + 7 * 4) >> 0x10));
        iVar13 = S32(param_1 + 1 * 4);
        puVar12 = U32(param_1);
        iVar7 = iVar13 + -0x7F;
        iVar8 = iVar13 + -0xC1;
        if (iVar7 < 0)
        {
            puVar10 = 0x1F800000u;
            puVar11 = 0x1F800200u;
        }
        else
        {
            bVar1 = iVar8 < 0;
            iVar8 = iVar13 + -0x181;
            if (bVar1)
            {
                puVar11 = 0x001FE400u;
                puVar10 = 0x1F800000u;
            }
            else if (iVar8 < 0)
            {
                puVar10 = 0x001FE800u;
                puVar11 = 0x1F800000u;
            }
            else
            {
                puVar10 = 0x001FE800u;
                puVar11 = 0x001FE400u;
            }
        }
        setCopReg(2, 0, U32(puVar12 + 0 * 4));
        setCopReg(2, 0x800, U32(puVar12 + 1 * 4));
        setCopReg(2, 0x1000, U32(puVar12 + 2 * 4));
        setCopReg(2, 0x1800, U32(puVar12 + 3 * 4));
        setCopReg(2, 0x2000, U32(puVar12 + 4 * 4));
        setCopReg(2, 0x2800, U32(puVar12 + 5 * 4));
        copFunction(2, 0x280030);
        iVar13 = iVar13 + -3;
        uVar19 = getCopReg(2, 0xc);
        W32(puVar10 + 0 * 4, uVar19);
        uVar19 = getCopReg(2, 0xd);
        W32(puVar10 + 1 * 4, uVar19);
        uVar19 = getCopReg(2, 0xe);
        W32(puVar10 + 2 * 4, uVar19);
        uVar19 = getCopReg(2, 0x8800);
        uVar21 = getCopReg(2, 0x9000);
        uVar23 = getCopReg(2, 0x9800);
        puVar3 = puVar10;
        puVar6 = puVar11;
        do
        {
            puVar4 = puVar6;
            setCopReg(2, 0, U32(puVar12 + 6 * 4));
            setCopReg(2, 0x800, U32(puVar12 + 7 * 4));
            setCopReg(2, 0x1000, U32(puVar12 + 8 * 4));
            setCopReg(2, 0x1800, U32(puVar12 + 9 * 4));
            setCopReg(2, 0x2000, U32(puVar12 + 10 * 4));
            setCopReg(2, 0x2800, U32(puVar12 + 0xB * 4));
            copFunction(2, 0x280030);
            W16(puVar4 + 0 * 2, (ushort)(short)uVar19);
            W16(puVar4 + 1 * 2, (ushort)(short)uVar21);
            W16(puVar4 + 2 * 2, (ushort)(short)uVar23);
            iVar13 = iVar13 + -3;
            uVar19 = getCopReg(2, 0xc);
            W32(puVar3 + 3 * 4, uVar19);
            uVar19 = getCopReg(2, 0xd);
            W32(puVar3 + 4 * 4, uVar19);
            uVar19 = getCopReg(2, 0xe);
            W32(puVar3 + 5 * 4, uVar19);
            uVar19 = getCopReg(2, 0x8800);
            uVar21 = getCopReg(2, 0x9000);
            uVar23 = getCopReg(2, 0x9800);
            puVar12 = puVar12 + 6 * 4;
            puVar3 = puVar3 + 3 * 4;
            puVar6 = puVar4 + 3 * 2;
        } while (0 < iVar13);
        W16(puVar4 + 3 * 2, (ushort)(short)uVar19);
        W16(puVar4 + 4 * 2, (ushort)(short)uVar21);
        W16(puVar4 + 5 * 2, (ushort)(short)uVar23);
        puVar5 = U32(0x8008D4D8);
        iVar7 = S32(0x8008D4B4);
        puVar9 = U32(param_1 + 2 * 4);
        iVar8 = S32(param_1 + 3 * 4);
        // DAT_8008d4b0 e o ponteiro corrente da lista de desenho: o C o atualiza a cada face;
        // o assembly guarda o valor em t0 e so grava a global no fim (80010EFC).
        // O C salta para LAB_80010eb0 (fim da face: iVar8--, puVar9 += 3, saida quando iVar8 == 0)
        // em quatro pontos; aqui o trecho e repetido nos dois caminhos (3D e poligono plano).
        uint ot = U32(0x8008D4B0);
        do
        {
            bool plano = false;
            while (true)
            {
                uVar20 = U32(puVar9 + 1 * 4);
                uVar17 = U32(puVar9 + 0 * 4);
                uVar14 = uVar17 & 0xFFFF;
                if ((int)uVar20 < 0)
                {
                    plano = true;
                    break;
                }
                iVar13 = S16((uVar14 >> 1) + puVar11);
                if ((0 < iVar13) &&
                    (0 < (iVar24 = S16(((uVar20 & 0xFFFF) >> 1) + puVar11))))
                {
                    iVar13 = iVar13 + iVar24 + param_3 >> 3;
                    if (iVar13 + -0x2000 < 1)
                    {
                        uVar14 = U32(uVar14 + puVar10);
                        uVar17 = U32((uVar17 >> 0x10) + puVar10);
                        uVar18 = U32((uVar20 & 0xFFFF) + puVar10);
                        uVar20 = U32((uVar20 >> 0x10) + puVar10);
                        if (((((uVar14 & 0xFFFF) < 0x140) || ((uVar17 & 0xFFFF) < 0x140)) ||
                            ((uVar18 & 0xFFFF) < 0x140)) || ((uVar20 & 0xFFFF) < 0x140))
                        {
                            setCopReg(2, 0x6000, uVar14);
                            bool sair = false;
                            if ((((int)uVar14 < 1) && ((int)uVar17 < 1)) && ((int)uVar18 < 1))
                            {
                                setCopReg(2, 0x7000, uVar18);
                                if ((int)uVar20 < 0)
                                {
                                    sair = true;
                                }
                            }
                            else
                            {
                                setCopReg(2, 0x7000, uVar18);
                            }
                            if (!sair)
                            {
                                setCopReg(2, 0x6800, uVar17);
                                sVar2 = S16(puVar5 + (uint)(iVar13 * 2));
                                copFunction(2, 0x140006);
                                uVar25 = U32(puVar9 + 2 * 4);
                                uVar22 = uVar25 >> 0x10;
                                iVar13 = (int)getCopReg(2, 0xc000);
                                if (((uVar25 & 1) != 0) || (-1 < iVar13))
                                {
                                    if ((uVar25 & 2) == 0)
                                    {
                                        W32(ot + 2 * 4, uVar14);
                                        W32(ot + 4 * 4, uVar17);
                                        W32(ot + 6 * 4, uVar20);
                                        W32(ot + 8 * 4, uVar18);
                                    }
                                    else
                                    {
                                        W32(ot + 2 * 4, uVar17);
                                        W32(ot + 4 * 4, uVar14);
                                        W32(ot + 6 * 4, uVar18);
                                        W32(ot + 8 * 4, uVar20);
                                    }
                                    uVar14 = U32(0x800A876C + uVar22);
                                    uVar19 = U32(0x800A8770 + uVar22);
                                    uVar17 = U32(0x800A8768 + uVar22) & 1;
                                    if (U32(0x8008D4C0) != 0u)
                                    {
                                        uVar14 = uVar14 & 0xFF9FFFFFu | (U32(0x8008D4C0) + 0xFFFFFFFFu) * 0x200000u;
                                    }
                                    W32(ot + 3 * 4, U32(0x800A8768 + uVar22) - uVar17);
                                    W32(ot + 5 * 4, uVar14);
                                    W16(ot + 7 * 4, (ushort)(short)uVar19);
                                    W16(ot + 9 * 4, (ushort)((uint)uVar19 >> 0x10));
                                    W32(ot + 1 * 4, (uVar17 << 0x19) | U32(0x8008D4BC));
                                    puVar15 = (uint)(iVar7 + (int)sVar2);
                                    W32(ot + 0 * 4, U32(puVar15) | 0x9000000u);
                                    uVar14 = ot & 0xFFFFFFu;
                                    ot = ot + 10 * 4;
                                    W32(puVar15, uVar14);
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
                iVar13 = iVar8 + -1;
                iVar24 = S16((uVar14 >> 1) + puVar11) + S16((uVar17 >> 0x11) + puVar11) >> 3;
                if (!((0 < iVar24 + -0x1FFC) || (iVar24 < 1)))
                {
                    uVar14 = U32(uVar14 + puVar10);
                    uVar17 = U32((uVar17 >> 0x10) + puVar10);
                    sVar2 = S16(puVar5 + (uint)(iVar24 * 2));
                    W32(ot + 1 * 4, U32(puVar9 + 2 * 4));
                    W32(ot + 2 * 4, uVar14);
                    W32(ot + 3 * 4, uVar17);
                    puVar16 = (uint)(iVar7 + (int)sVar2);
                    puVar9 = puVar9 + 3 * 4;
                    W32(ot + 0 * 4, U32(puVar16) | 0x3000000u);
                    puVar15 = ot + 4 * 4;
                    W32(puVar16, ot);
                    iVar8 = iVar13;
                    ot = puVar15;
                    if (iVar13 == 0)
                    {
                        W32(0x8008D4BC, 0x2D000000u);
                        W32(0x8008D4C0, 0u);
                        W32(0x8008D4B0, ot);
                        return;
                    }
                    continue;
                }
            }
            // LAB_80010eb0
            iVar8 = iVar8 + -1;
            puVar9 = puVar9 + 3 * 4;
            if (iVar8 == 0)
            {
                W32(0x8008D4BC, 0x2D000000u);
                W32(0x8008D4C0, 0u);
                W32(0x8008D4B0, ot);
                return;
            }
        } while (true);
    }
}
