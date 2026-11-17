// PS1 0x800489F4  FUN_800489f4
// Traduzido de: referencia/GAME/800489F4_FUN_800489f4.c
// &DAT_800bf238/&DAT_800bf240 + param_1 * 0x108: o global não tem tipo, então a soma é em bytes
// (assembly 80048A00-80048A24: ((param_1 * 33) << 3) = param_1 * 0x108 bytes) e o resultado é
// tratado como int* (passo 4 no laço).
// Acesso parcial do Ghidra: os shorts/chars em &DAT_800b4340/&DAT_800b4348/&DAT_800b4394 +
// param_1 * 0xF4 + k são 0x800B4342/0x800B434A/0x800B4396/0x800B4395 (lh 0x2a(s4), lh 0x32(s4),
// lb 0x7e(s4), lb 0x7d(s4) com s4 = 0x800B4318 + param_1 * 0xF4).
// (&DAT_800b4348)[..] no primeiro laço: puVar7 = 0x800B4348 e *(short *)(puVar7 + 1) é o short
// 0x800B434C (lh 0x4(s0) com s0 = 0x800B4348 + i * 0xF4); +0x12 é 0x800B435A.
// (&DAT_800b43d0)[param_1 * 0x3d] e (&DAT_800b43cc)[param_1 * 0x3d] são undefined4 indexados em
// words: lw 0x43d0/0x43cc(0x800B4318 + param_1 * 0xF4).
// puVar7 = &DAT_8009a3d4 (g_weapons + 3 words), passo de 9 words por item; puVar7[-1] é
// 0x8009A3D0 + i * 0x24 e *(short *)((int)puVar7 + 10) é 0x8009A3DE + i * 0x24 (s3 base).
// Operador vírgula (C:85): FUN_80048844 só é chamada se todas as comparações anteriores forem
// falsas (curto-circuito do ||); virou o segundo if, com a mesma ordem.
// A divisão leva os dois trap() do compilador da PS1 (divisão por zero e INT_MIN / -1).
// conferir-ignora: 0x80048CAC o LAB_80048cac (gravar -1) virou o ramo "pular"/else
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800489F4)]
    public static void FUN_800489f4(int param_1)
    {
        byte bVar1;
        byte bVar2;
        int iVar3;
        uint pbVar4;
        int iVar5;
        int iVar6;
        uint puVar7;
        uint piVar8;
        int iVar9;

        piVar8 = 0x800BF238u + (uint)(param_1 * 0x108);
        iVar9 = 0;
        iVar3 = param_1 * 0xf4;
        if (0 < S32(0x800940B0))
        {
            puVar7 = 0x800B4348u;
            do
            {
                if ((S16(puVar7 + 1 * 4) == -1) || (S16(puVar7 + 0x12) < 1))
                {
                    W32(piVar8, 0xFFFFFFFFu);
                }
                else
                {
                    FUN_8001614c(S16(0x800B4342 + (uint)iVar3), S16(0x800B434A + (uint)iVar3),
                                 S16(puVar7 - 6), S16(puVar7 + 2));
                    W32(piVar8, (uint)(0x7FFF - S32(0x800941A0)));
                }
                iVar9 = iVar9 + 1;
                piVar8 = piVar8 + 4;
                puVar7 = puVar7 + 61 * 4;
            } while (iVar9 < S32(0x800940B0));
        }
        piVar8 = 0x800BF240u + (uint)(param_1 * 0x108);
        uint piVar10 = Enderecos.g_weapons;
        iVar9 = 0;
        pbVar4 = U32(0x800B43D0 + (uint)((param_1 * 0x3d) * 4)) * 8 + U32(0x800B43CC + (uint)((param_1 * 0x3d) * 4));
        bVar1 = U8(pbVar4);
        puVar7 = 0x8009A3D4u;
        bVar2 = U8(pbVar4 + 4);
        do
        {
            if ((S8(0x800B4396 + (uint)iVar3) == -1) && (S8(0x800B4395 + (uint)iVar3) == -1))
            {
                iVar6 = S32(piVar10);
                bool pular = (iVar6 < 0x1DD) || (0x232 < iVar6 || (S16(puVar7 + 3 * 4) != 0)) ||
                             (S32(puVar7 - 1 * 4) == 1) || (S16(puVar7 + 10) < 0) ||
                             ((U32(0x800846B8 + (uint)(iVar6 * 4)) & U32(0x80084F90 + (uint)bVar1 * 16)) !=
                              (U32(0x800846B8 + (uint)(iVar6 * 4)) & 0xFFFF));
                if (!pular)
                {
                    iVar6 = FUN_80048844(param_1, iVar9 + 2);
                    pular = iVar6 != -1;
                }
                if (pular)
                {
                    W32(piVar8, 0xFFFFFFFFu);
                }
                else
                {
                    iVar6 = FUN_8001614c(S16(0x800B4342 + (uint)iVar3), S16(0x800B434A + (uint)iVar3),
                                         S16(puVar7 - 6), S16(puVar7 + 2));
                    iVar6 = iVar6 + (int)U16(0x800B4350 + (uint)((param_1 * 0x7a) * 2)) * -0x20;
                    if (iVar6 * 0x10000 < 0)
                    {
                        iVar6 = -iVar6;
                    }
                    iVar5 = ((iVar6 << 0x10) >> 0x14) + 0x2000;
                    iVar6 = (0x7FFF - S32(0x800941A0)) * 0x2000;
                    if (iVar5 == 0)
                    {
                        trap(0x1C00u);
                    }
                    if ((iVar5 == -1) && (iVar6 == -0x80000000))
                    {
                        trap(0x1800u);
                    }
                    W32(piVar8, (uint)(iVar6 / iVar5 + (int)bVar2 * 8 + -0x400));
                    if (0x300 < S32(0x800941A0))
                    {
                        W32(piVar8, 0xFFFFFFFFu);
                    }
                }
            }
            else
            {
                W32(piVar8, 0xFFFFFFFFu);
            }
            iVar9 = iVar9 + 1;
            piVar8 = piVar8 + 4;
            puVar7 = puVar7 + 9 * 4;
            piVar10 = piVar10 + 9 * 4;
            if (0x3F < iVar9)
            {
                return;
            }
        } while (true);
    }
}
