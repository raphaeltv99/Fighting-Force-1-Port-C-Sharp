// PS1 0x80062C0C  FUN_80062c0c
// Traduzido de: referencia/GAME/80062C0C_FUN_80062c0c.c
// Desenha a string param_1 como quads GT4 degradê (SetPolyGT4 = 0x8006E7D4), um por caractere
// não-espaço; param_4 aponta para 12 bytes de cores (cantos TL, TR, BR, BL em RGB).
// Espaço só avança 6 no acumulador iVar28; o degradê interpola de um canto ao outro da cor
// correspondente usando iVar28/largura (FUN_8005efb8(param_1)); a largura do caractere vem de
// 0x800800D0 (lb, com sinal). Caracteres são lidos com sinal (lbu + sll 24/sra 24 no original).
// Divisões: o pool MIPS insere break (trap) para divisor 0 e para -1/0x80000000; aqui iVar23 != 0
// é garantido pelo desvio anterior e |iVar15| é pequeno, então os traps nunca disparam (omitidos).
// conferir-ignora: chamada aritmética (os trap(...) são código morto do pool de divisão MIPS; o
// conferidor lê o literal '\b' do C como o caractere 'b' e não como o valor de tabulação/backspace,
// por isso os "* 8" equivalentes não casam com a conta dele).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80062C0C)]
    public static int FUN_80062c0c(uint param_1, int param_2, uint param_3, uint param_4)
    {
        int iVar23 = FUN_8005efb8(param_1);
        int iVar28 = 0;

        if (iVar23 == 0)
        {
            iVar28 = 0;
        }
        else
        {
            sbyte cVar2 = S8(param_4 + 3);
            sbyte cVar3 = S8(param_4);
            sbyte cVar4 = S8(param_4 + 4);
            sbyte cVar5 = S8(param_4 + 1);
            sbyte cVar6 = S8(param_4 + 5);
            sbyte cVar7 = S8(param_4 + 2);
            sbyte cVar8 = S8(param_4 + 9);
            sbyte cVar9 = S8(param_4 + 6);
            sbyte cVar10 = S8(param_4 + 10);
            sbyte cVar11 = S8(param_4 + 7);
            sbyte cVar12 = S8(param_4 + 0xB);
            sbyte cVar13 = S8(param_4 + 8);
            sbyte cVar14 = S8(param_1);
            sbyte cVar16 = cVar3;
            sbyte cVar17 = cVar5;
            sbyte cVar18 = cVar7;
            sbyte cVar19 = cVar9;
            sbyte cVar20 = cVar11;
            sbyte cVar21 = cVar13;
            sbyte cVar1 = cVar14;
            sbyte cVar27 = 0, cVar26 = 0, cVar25 = 0;
            sbyte local_48 = 0, local_40 = 0, local_38 = 0;

            while (cVar1 != 0)
            {
                param_1 = param_1 + 1;
                if (cVar14 == 0x20)
                {
                    iVar28 = iVar28 + 6;
                    cVar27 = cVar16;
                    cVar26 = cVar17;
                    cVar25 = cVar18;
                    local_48 = cVar19;
                    local_40 = cVar20;
                    local_38 = cVar21;
                }
                else
                {
                    int iVar24 = FUN_80018670((int)cVar14);
                    int iVar22 = S32(0x8008D4B0);
                    W32(0x8008D4B0, S32(0x8008D4B0) + 0x34);
                    SetPolyGT4((uint)iVar22);
                    int iVar15 = (sbyte)(cVar2 - cVar3) * iVar28;
                    cVar27 = (sbyte)(S8(param_4) + (sbyte)(iVar15 / iVar23));
                    iVar15 = (sbyte)(cVar4 - cVar5) * iVar28;
                    cVar26 = (sbyte)(S8(param_4 + 1) + (sbyte)(iVar15 / iVar23));
                    iVar15 = (sbyte)(cVar6 - cVar7) * iVar28;
                    cVar25 = (sbyte)(S8(param_4 + 2) + (sbyte)(iVar15 / iVar23));
                    iVar15 = (sbyte)(cVar8 - cVar9) * iVar28;
                    local_48 = (sbyte)(S8(param_4 + 6) + (sbyte)(iVar15 / iVar23));
                    iVar15 = (sbyte)(cVar10 - cVar11) * iVar28;
                    local_40 = (sbyte)(S8(param_4 + 7) + (sbyte)(iVar15 / iVar23));
                    iVar15 = (sbyte)(cVar12 - cVar13) * iVar28;
                    local_38 = (sbyte)(S8(param_4 + 8) + (sbyte)(iVar15 / iVar23));
                    W8((uint)(iVar22 + 4), cVar16 * 8 + -0x80);
                    W8((uint)(iVar22 + 5), cVar17 * 8 + -0x80);
                    W8((uint)(iVar22 + 6), cVar18 * 8 + -0x80);
                    W8((uint)(iVar22 + 0x10), cVar27 * 8 + -0x80);
                    W8((uint)(iVar22 + 0x11), cVar26 * 8 + -0x80);
                    W8((uint)(iVar22 + 0x12), cVar25 * 8 + -0x80);
                    W8((uint)(iVar22 + 0x1C), local_48 * 8 + -0x80);
                    W8((uint)(iVar22 + 0x1D), local_40 * 8 + -0x80);
                    W8((uint)(iVar22 + 0x1E), local_38 * 8 + -0x80);
                    W8((uint)(iVar22 + 0x28), cVar19 * 8 + -0x80);
                    W8((uint)(iVar22 + 0x29), cVar20 * 8 + -0x80);
                    W8((uint)(iVar22 + 0x2A), cVar21 * 8 + -0x80);
                    FUN_80012a00(iVar22, iVar24 + S16(0x8009ACC8u + (uint)(S16(0x800AF4A8) * 2)),
                                 (short)(param_2 + iVar28), (short)param_3);
                    iVar28 = iVar28 + S8(0x800800D0u + (uint)iVar24);
                    FUN_80011e40((uint)(S32(0x8008D4B4) + 0x1FFC), (uint)iVar22);
                }
                cVar14 = S8(param_1);
                cVar16 = cVar27;
                cVar17 = cVar26;
                cVar18 = cVar25;
                cVar19 = local_48;
                cVar20 = local_40;
                cVar21 = local_38;
                cVar1 = S8(param_1);
            }
            iVar28 = iVar28 + param_2 + 0xaa;
        }
        return iVar28;
    }
}
