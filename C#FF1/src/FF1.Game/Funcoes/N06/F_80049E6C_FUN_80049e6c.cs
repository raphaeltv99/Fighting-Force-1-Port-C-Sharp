// PS1 0x80049E6C  FUN_80049e6c
// Traduzido de: referencia/GAME/80049E6C_FUN_80049e6c.c
// Especial de um chefe/personagem: atualiza o giro (+0x38) pela tabela de seno/cosseno
// (0x800802D0/0x800806D0 indexadas por (S16(+0x4E) * 2), ou 0x800 quando +0xC == 0, caso em que o
// angulo vira 0x400), desloca x (+0x28) e z (+0x30) pela velocidade S16(+0x4C) >> 1, libera o ultimo
// registro ativo de 0x8009EC70 (0x18 bytes por registro, indice DAT_8009479C: FUN_8003b77c com 0x42,
// DAT_8009479C-- e FUN_80029afc com um pseudo-registro na pilha contendo x em +4, z em +0xC e o angulo
// em +0x10). Vivo (+0xC != 0): cria/reinicia o som 0x84/0x1900 quando a velocidade e 0, atualiza
// FUN_80046884/FUN_800568c8 com a posicao, som 0x6E/0x1700 em velocidade 0xF0, acelera +0x10 ate 0x100
// e, com x < 0x6000000, termina o giro (angulo 0x400 e z > -0x6000000 => +0xC = 0, +0x4 = 0, +0x0 = 1)
// ou decresce o angulo em 0x20 mod 0x7FF. Morto (+0xC == 0): aproxima o giro de 0x181 com +0x36 (+4
// abaixo de 0x181, -2 acima, zerando +0x3A = 0x600), soma +0x36 ao angulo, move +0x3A rumo a -+0x3C
// (>> 3) e +0x3C pela metade do desvio (clamp +-0x600 = 64000), desacelera S16(+0x4C) de 8 em 8 ate 0;
// em velocidade 0 incrementa +0x4 e ajusta DAT_80094674 (+1 ate 0x1C/0x27, -4 acima disso). Com +0x4 > 1
// chama FUN_80010040/FUN_80011d20(0)/FUN_800101cc(0x8000)/FUN_8001033c(angulo << 5) e, conforme +0x4:
// 0xD -> make_baddie(5, x+off[0], z+off[8], (ang+0x200)&0x7FF, 0,0,1) + FUN_80049db0(...,1);
// 0x10 -> make_baddie(6, ..., (ang-0x200)&0x7FF, 0,0,0) + FUN_80049db0(...,0) + DAT_80093DBC++;
// 0x1C -> make_baddie(7, ..., (ang+0x200)&0x7FF, 0,0,1) + FUN_80049db0(...,0) + DAT_80093DBC++;
// 0x1F -> make_baddie(5, ..., (ang-0x200)&0x7FF, 0,0,0) + FUN_80049db0(...,0) + DAT_80093DBC++ e
// byte +0x75 = 0; 0x2F -> +0x34 = 0xFFFF, cria dois projeteis em 0x800B89F0 + DAT_8009403C*0x24
// (tipo 0x42 e 0x41, x, 0, z, angulo<<5 e som em +0x1E), registra o primeiro em 0x8009EC70 +
// DAT_8009479C*0x18 (+0x14 = ponteiro, +0/+2/+4/+6 = x>>16/z>>16), DAT_8009479C++, DAT_80093D60++,
// FUN_8003b77c(registro,0x42) e DAT_8009403C += 2. Sempre termina gravando +0x4E = angulo & 0x7FF e
// +0x4C = velocidade.
// Globais (C): 0x800802D0 0x800806D0 (tabelas seno/cosseno); 0x80080AD0 0x80080ED0 (listadas pelo
//   Ghidra, nao usadas no corpo de 0x80049E6C); 0x80093D60 0x80093DBC 0x8009403C 0x80094674 0x8009479C;
//   0x8009EC70 (registro +0/+2 x, +4/+6 z, +0xA estado, +0x14 objeto), 0x8009EC72 0x8009EC74 0x8009EC76
//   0x8009EC84 (+0x14); 0x800B4318 g_chars, 0x800B431C +0x4, 0x800B4324 +0xC, 0x800B4340 +0x28,
//   0x800B4348 +0x30, 0x800B434C +0x34 (passo 0x7A shorts), 0x800B434E +0x36, 0x800B4350 +0x38,
//   0x800B4352 +0x3A, 0x800B4354 +0x3C, 0x800B4364 +0x4C, 0x800B4366 +0x4E, 0x800B438D +0x75,
//   0x800B43F0 +0xD8; projeteis 0x800B89F0 (passo 0x24): 0x800B89F4 +4, 0x800B89F8 +8, 0x800B89FC +0xC,
//   0x800B8A00 +0x10, 0x800B8A0E +0x1E, 0x800B8A14 +0x24, 0x800B8A18 +0x28, 0x800B8A1C +0x2C,
//   0x800B8A20 +0x30, 0x800B8A24 +0x34.
// Constantes do C: 0xf4, 0x3d, 0x7a, 0x2, 0xc, 0x42, 0x400, 0x800, 0xf0, 0x6e, 0xff, 0x1700, 0x84,
//   0x1900, 0x100, 0x10, 0x6000000, 0x20, 0x7ff, 0x181, 0x4, 0x2, 0x600, 0x8, 0x3, 0x10000, 0x12,
//   0x27, 0x1c, 0x8000, 0xd, 0x10, 0x1c, 0x1f, 0x2f, 0xffff, 0x24, 0x18, 0x14, 0x1e, 0x41, 0x500000,
//   0x80000, 0x200, 0xffb00000, 0xff980000, 64000, -0x600, 5, 6, 7, 1, 0, 9 (registros de 9 words em
//   0x800B89F0), 0xb (local_54[11]).
//   // C: goto LAB_8004a494 (0x8004A494) = cauda que grava +0x4E/+0x4C; o goto LAB_8004a198
//   // (0x8004A198) do C equivale ao store de DAT_80094674 no bloco da velocidade.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80049E6C)]
    public static void FUN_80049e6c(int param_1)
    {
        using var quadro = new Quadro(0x40);
        uint q3 = quadro.Endereco;         // C: local_90 (saida de FUN_800614f4, x/+0 e z/+8)
        uint q2 = quadro.Endereco + 0x10u; // C: local_58 (FUN_80046884) e local_54[0] (+4)
        uint est = quadro.Endereco + 0x20u; // C: auStack_80: local_7c (+4), local_74 (+0xC), local_70 (+0x10)
        uint slot = 0x800B4318u + unchecked((uint)param_1) * 0xF4u; // C: iVar1 = param_1 * 0xf4

        int s5 = S16(slot + 0x4Cu);        // C: iVar9 = S16(+0x4C), velocidade
        int s6 = S16(slot + 0x4Eu);        // C: iVar10 = S16(+0x4E), angulo
        uint idx = unchecked((uint)(s6 * 2)); // C: iVar3 = iVar10 << 1
        if (S32(slot + 0xCu) == 0)
        {
            s6 = 0x400;
            idx = 0x800u;
        }
        W32(slot + 0x28u, unchecked((uint)(S32(slot + 0x28u) + (S16(0x800802D0u + idx) * s5 >> 1)))); // C: +0x4340
        W32(slot + 0x30u, unchecked((uint)(S32(slot + 0x30u) - (S16(0x800806D0u + idx) * s5 >> 1)))); // C: +0x4348

        // --- trecho 1/4 (linhas 77-114 do .c): libera o ultimo registro de 0x8009EC70 ---
        uint rec = 0x8009EC70u + unchecked((uint)(S32(0x8009479Cu) * 0x18)); // C: &DAT_8009ec70 + iVar5
        FUN_8003b77c(unchecked((int)rec), 0x42);
        W16(est + 0x10u, unchecked((ushort)s6)); // C: local_70
        W32(est + 4u, U32(slot + 0x28u));        // C: local_7c = x
        W32(est + 0xCu, U32(slot + 0x30u));      // C: local_74 = z
        W32(0x8009479Cu, unchecked((uint)(S32(0x8009479Cu) - 1)));
        FUN_80029afc(rec, unchecked((int)est));
        if (s6 != S16(slot + 0x38u))
        {
            s6 -= 0x10;
        }
        if (S32(slot + 0xCu) != 0)
        {
            // --- trecho 2/4 (linhas 89-115 do .c): personagem vivo ---
            if (s5 == 0)
            {
                W32(slot + 0xD8u, unchecked(FUN_80056670(0x84, 0, 0x1900) + 1u)); // C: +0xB43f0
            }
            FUN_80046884(unchecked((int)(slot + 0x28u)), q2, q2 + 4u);
            FUN_800568c8(unchecked(U32(slot + 0xD8u) - 1u), S32(q2), S32(q2 + 4u));
            if (s5 == 0xF0)
            {
                FUN_80056670(0x6E, 0xFF, 0x1700);
            }
            if (s5 < 0x100)
            {
                s5 += 0x10;
            }
            if (S32(slot + 0x28u) < 0x6000000)
            {
                if (S16(slot + 0x38u) == 0x400)
                {
                    if (-0x6000000 < S32(slot + 0x30u))
                    {
                        W32(slot + 0xCu, 0u);  // C: +0x4324
                        W32(slot + 4u, 0u);    // C: +0x431C
                        W32(slot, 1u);         // C: g_chars[param_1*0x3d] = 1
                    }
                }
                else
                {
                    W16(slot + 0x38u, unchecked((ushort)((S16(slot + 0x38u) - 0x20) & 0x7FF)));
                }
            }
        }
        else
        {
            // --- trecho 3/4 (linhas 116-226 do .c): personagem morto/parado ---
            if (S16(slot + 0x38u) < 0x181)
            {
                if (S16(slot + 0x36u) < 0)
                {
                    W16(slot + 0x36u, unchecked((ushort)(S16(slot + 0x36u) + 4)));
                }
            }
            else
            {
                if (-0x20 < S16(slot + 0x36u))
                {
                    W16(slot + 0x36u, unchecked((ushort)(S16(slot + 0x36u) - 2)));
                }
                W16(slot + 0x3Au, 0x600);
            }
            W16(slot + 0x38u, unchecked((ushort)(U16(slot + 0x38u) + U16(slot + 0x36u))));
            int iVar3 = S16(slot + 0x3Au) + ((unchecked(-S16(slot + 0x3Cu) - S16(slot + 0x3Au)) >> 3));
            W16(slot + 0x3Au, unchecked((ushort)iVar3));
            int passo = unchecked((short)iVar3) >> 2; // C: iVar3 * 0x10000 >> 0x12
            int novo = unchecked(U16(slot + 0x3Cu) + passo);
            W16(slot + 0x3Cu, unchecked((ushort)novo));
            if (unchecked((short)novo) >= 0x601) // C: 0x600 < (iVar3 * 0x10000 >> 0x10)
            {
                W16(slot + 0x3Cu, 0x600);
            }
            if (S16(slot + 0x3Cu) < -0x600)
            {
                W16(slot + 0x3Cu, 64000);
            }
            s5 -= 8;
            if (s5 < 0)
            {
                s5 = 0;
            }
            if (s5 == 0)
            {
                int c = S32(slot + 4u);
                W32(slot + 4u, unchecked((uint)(c + 1)));
                if (c + 1 < 0x27)
                {
                    if (S32(0x80094674u) < 0x1C) // C: goto LAB_8004a198
                    {
                        W32(0x80094674u, unchecked((uint)(S32(0x80094674u) + 1)));
                    }
                }
                else if (0 < S32(0x80094674u))
                {
                    W32(0x80094674u, unchecked((uint)(S32(0x80094674u) - 4)));
                }
            }
            if (S32(slot + 4u) > 1)
            {
                int x = S32(slot + 0x28u);
                int z = S32(slot + 0x30u);
                int ang = S16(slot + 0x38u);
                int a5 = ang << 5; // C: sll s7, s0, 5
                FUN_80010040();
                FUN_80011d20(); // C: FUN_80011d20(0); o MIPS passa a0 = 0 mas o C da funcao nao declara parametro
                FUN_800101cc(0x8000);
                FUN_8001033c(a5);
                if (S32(slot + 4u) == 0xD)
                {
                    FUN_800614f4(0x500000u, 0u, 0x80000u, q3);
                    int b = make_baddie(5, unchecked((uint)(x + S32(q3))), unchecked((uint)(z + S32(q3 + 8u))),
                                        unchecked((ushort)((ang + 0x200) & 0x7FF)), 0, 0, 1u);
                    FUN_80049db0(b, 1);
                }
                if (S32(slot + 4u) == 0x10)
                {
                    FUN_800614f4(0xFFB00000u, 0u, 0x80000u, q3);
                    int b = make_baddie(6, unchecked((uint)(x + S32(q3))), unchecked((uint)(z + S32(q3 + 8u))),
                                        unchecked((ushort)((ang - 0x200) & 0x7FF)), 0, 0, 0u);
                    FUN_80049db0(b, 0);
                    W32(0x80093DBCu, unchecked(U32(0x80093DBCu) + 1u));
                }
                if (S32(slot + 4u) == 0x1C)
                {
                    FUN_800614f4(0x500000u, 0u, 0xFF980000u, q3);
                    int b = make_baddie(7, unchecked((uint)(x + S32(q3))), unchecked((uint)(z + S32(q3 + 8u))),
                                        unchecked((ushort)((ang + 0x200) & 0x7FF)), 0, 0, 1u);
                    FUN_80049db0(b, 0);
                    W32(0x80093DBCu, unchecked(U32(0x80093DBCu) + 1u));
                }
                if (S32(slot + 4u) == 0x1F)
                {
                    FUN_800614f4(0xFFB00000u, 0u, 0xFF980000u, q3);
                    int b = make_baddie(5, unchecked((uint)(x + S32(q3))), unchecked((uint)(z + S32(q3 + 8u))),
                                        unchecked((ushort)((ang - 0x200) & 0x7FF)), 0, 0, 0u);
                    FUN_80049db0(b, 0);
                    W32(0x80093DBCu, unchecked(U32(0x80093DBCu) + 1u));
                    W8(slot + 0x75u, 0); // C: (&DAT_800b438d)[iVar1] = 0
                }
                if (S32(slot + 4u) == 0x2F)
                {
                    W16(slot + 0x34u, 0xFFFF); // C: (&DAT_800b434c)[param_1 * 0x7a] = 0xffff
                    int pi = S32(0x8009403Cu);
                    uint pr = 0x800B89F0u + unchecked((uint)(pi * 0x24));
                    W32(pr, 0x42u);
                    W32(pr + 4u, unchecked((uint)x));
                    W32(pr + 8u, 0u);
                    W32(pr + 0xCu, unchecked((uint)z));
                    W16(pr + 0x10u, unchecked((ushort)a5));
                    W16(pr + 0x1Eu, unchecked((ushort)(short)S32(slot + 0xD8u)));
                    int ci = S32(0x8009479Cu);
                    uint rr = 0x8009EC70u + unchecked((uint)(ci * 0x18));
                    W32(rr + 0x14u, pr);
                    W16(rr + 4u, unchecked((ushort)(unchecked((uint)x) >> 16)));
                    W16(rr, unchecked((ushort)(unchecked((uint)x) >> 16)));
                    W16(rr + 6u, unchecked((ushort)(unchecked((uint)z) >> 16)));
                    W16(rr + 2u, unchecked((ushort)(unchecked((uint)z) >> 16)));
                    W32(0x8009479Cu, unchecked((uint)(ci + 1)));
                    W32(0x80093D60u, unchecked(U32(0x80093D60u) + 1u));
                    FUN_8003b77c(unchecked((int)rr), 0x42);
                    W32(pr + 0x24u, 0x41u);
                    W32(pr + 0x28u, unchecked((uint)x));
                    W32(pr + 0x2Cu, 0u);
                    W32(pr + 0x30u, unchecked((uint)z));
                    W16(pr + 0x34u, unchecked((ushort)a5));
                    W32(0x8009403Cu, unchecked((uint)(pi + 2)));
                }
                FUN_80010028();
            }
        }

        // --- trecho 4/4 (linhas 227-230 do .c): LAB_8004a494 ---
        W16(slot + 0x4Eu, unchecked((ushort)(s6 & 0x7FF)));
        W16(slot + 0x4Cu, unchecked((ushort)s5));
    }
}
