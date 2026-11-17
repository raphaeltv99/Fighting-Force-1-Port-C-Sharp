// PS1 0x80044844  FUN_80044844
// Traduzido de: referencia/GAME/80044844_FUN_80044844.c
// Sequencia de morte de chefe: se +0x1E != 0 atualiza volume por FUN_80042820(volume, s3-0x82) e o tom
// (0x1B00 - 8*(s3-0x5F) quando s3 > 0x5F). Rearma quando +0x1A == -1 (0x80093DD9, 0x80093D60 == 4,
// FUN_80047434(0xF4000000)) e grava 0x800947C8. Fases de s3 = 0x80093DD0 - S16(+0x1A): <0x10 anda
// com 0x60; <0x3B gira -0x100 com 0x81 e fixa +0x18 = 0x81; <0x70 cresce +0x18 ate 0xC0 em passos de
// 8, som 0x83/0xFF/0x1600 em 0x5A; 0x70 troca tipo 0xAD por 0xAE na tabela 0x800B89F0, para os sons
// +0x1C/+0x1E, toca 0x87/0xFF/0x1800 e 0x9A/0xA0/0x1800, 0x800941A8 = 0x10 e 0x80094190 = 4;
// 0x71..0x77 e 0x78..0x80 recalculam +0x12/+0x8 pela tabela de senos; 0x81 zera 0x80093DD9 e
// 0x800947C8. Termina com a busca em 0x8009EC70 e FUN_80029afc (so quando acha o registro).
// Globais com os nomes do C: DAT_800802d0, DAT_800806d0, DAT_80093d60, DAT_80093dd0, DAT_80093dd9,
//   DAT_8009403c, DAT_80094190, DAT_800941a8, DAT_8009479c, DAT_800947c8, DAT_8009ec70,
//   DAT_8009ec84 (+0x14), DAT_8009ec88 (passo 0x18), DAT_8009ec9c, DAT_8009eca0, DAT_800b89f0,
//   DAT_800b8a14 (+0x0 dos registros de 9 words = 0x24 bytes).
//   puVar6 + 10 (0xA shorts) = registro + 0x14; passo de 0xc shorts = 0x18 bytes.
//   Locais: local_40 sp+0x10 (volume) e local_3c[11] sp+0x14 (tom) — 11 words.
// Constantes: 0x1a, 0x1c, 0x1e, 0x10, 0x12, 0x18, 0x4, 0x8, 0xc, 0x14, 0x82, 0x5f, 0x60, 0x1b00,
//   0x100, 0x81, 0xc0, 0x5a, 0x83, 0xff, 0x1600, 0x70, 0xad, 0xae, 0x87, 0x9a, 0xa0, 0x1800,
//   0x78, 0xe, 0xf, 0x15 (>> 0x15), 0x3b (59), 4, 8, 0xf4000000; indice *0x80 (bytes *0x100).
//   // C: goto LAB_80044c5c (0x80044c5c) = busca final em 0x8009EC70.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80044844)]
    public static void FUN_80044844(int param_1)
    {
        uint p = unchecked((uint)param_1);
        int iVar7 = unchecked((int)U32(0x80093dd0u)) - S16(p + 0x1au);

        using var quadro = new Quadro(0x30); // sp+0x10 volume e sp+0x14 tom

        // --- trecho 1/6 (linhas 35-42 do .c): som de +0x1E ---
        if (S16(p + 0x1eu) != 0)
        {
            FUN_80046884(unchecked((int)(p + 4u)), quadro.Endereco + 0x10u, quadro.Endereco + 0x14u);
            int vol = FUN_80042820(S32(quadro.Endereco + 0x10u), unchecked(iVar7 - 0x82));
            W32(quadro.Endereco + 0x10u, unchecked((uint)vol));
            FUN_800568c8(unchecked((uint)(S16(p + 0x1eu) - 1)), vol, S32(quadro.Endereco + 0x14u));
            if (0x5f < iVar7)
            {
                FUN_80056840(unchecked((uint)(S16(p + 0x1eu) - 1)),
                             unchecked((iVar7 - 0x5f) * -8 + 0x1b00));
            }
        }

        // --- trecho 2/6 (linhas 43-50 do .c): rearme de +0x1A ---
        if (S16(p + 0x1au) == -1)
        {
            if (U8(0x80093dd9u) == 0)
                goto lab44c5c;
            if (S32(0x80093d60u) != 4)
                goto lab44c5c;
            if (FUN_80047434(unchecked((int)0xf4000000u)))
                goto lab44c5c;
            W16(p + 0x1eu, unchecked(FUN_80056670(0x84, 0, 0x1b00) + 1u));
            W16(p + 0x1au, U16(0x80093dd0u));
            W32(0x800947c8u, p);
        }

        if (iVar7 < 0)
            goto lab44c5c;

        // --- trecho 3/6 (linhas 52-82 do .c): < 0x10, < 0x3B e < 0x70 ---
        if (iVar7 < 0x10)
        {
            uint idx = unchecked((uint)U16(p + 0x10u) >> 5) * 2u;
            W32(p + 4u, unchecked(S32(p + 4u) + S16(0x800802d0u + idx) * -0x60));
            W32(p + 0xcu, unchecked(S32(p + 0xcu) + S16(0x800806d0u + idx) * 0x60));
        }
        else if (iVar7 < 0x3b)
        {
            uint uVar4 = unchecked(U16(p + 0x10u) - 0x100u);
            W16(p + 0x10u, uVar4);
            uVar4 = (uVar4 >> 4) & 0xffeu;
            W32(p + 4u, unchecked(S32(p + 4u) + S16(0x800802d0u + uVar4) * -0x81));
            W32(p + 0xcu, unchecked(S32(p + 0xcu) + S16(0x800806d0u + uVar4) * 0x81));
            W16(p + 0x18u, 0x81);
        }
        else if (iVar7 < 0x70)
        {
            if (S16(p + 0x18u) < 0xc0)
            {
                W16(p + 0x18u, unchecked(S16(p + 0x18u) + 8));
            }
            uint idx = unchecked((uint)U16(p + 0x10u) >> 5) * 2u;
            int alt = S16(p + 0x18u);
            W32(p + 4u, unchecked(S32(p + 4u) - alt * S16(0x800802d0u + idx)));
            W32(p + 0xcu, unchecked(alt * S16(0x800806d0u + idx) + S32(p + 0xcu)));
            if (iVar7 == 0x5a)
            {
                W16(p + 0x1cu, unchecked(FUN_80056670(0x83, 0xff, 0x1600) + 1u));
            }
        }
        // --- trecho 4/6 (linhas 83-102 do .c): iVar7 == 0x70 ---
        else if (iVar7 == 0x70)
        {
            uint piVar5 = 0x800b89f0u;
            uint fim = unchecked(0x800b89f0u + (uint)(unchecked(S32(0x8009403cu) * 9) * 4));
            for (; piVar5 < fim; piVar5 += 0x24u)
            {
                if (U32(piVar5) == 0xadu)
                {
                    W32(piVar5, 0xaeu);
                }
            }
            if (S16(p + 0x1cu) != 0)
            {
                FUN_800567f8(unchecked((uint)(S16(p + 0x1cu) - 1)));
                W16(p + 0x1cu, 0);
            }
            if (S16(p + 0x1eu) != 0)
            {
                FUN_800567f8(unchecked((uint)(S16(p + 0x1eu) - 1)));
                W16(p + 0x1eu, 0);
            }
            FUN_80056670(0x87, 0xff, 0x1800);
            FUN_80056670(0x9a, 0xa0, 0x1800);
            W32(0x800941a8u, 0x10u);
            W32(0x80094190u, 4u);
        }
        // --- trecho 5/6 (linhas 103-112 do .c): 0x71..0x77 e 0x78..0x80 ---
        else if (iVar7 < 0x78)
        {
            iVar7 = -(S16(0x800802d0u + (uint)((iVar7 - 0x70) * 0x80 * 2)) >> 4);
            W16(p + 0x12u, iVar7);
            W32(p + 8u, unchecked((iVar7 >> 6) << 0xf));
        }
        else if (iVar7 < 0x81)
        {
            iVar7 = -(S16(0x800802d0u + (uint)((iVar7 - 0x78) * 0x80 * 2)) >> 5);
            W16(p + 0x12u, iVar7);
            W32(p + 8u, unchecked((iVar7 >> 6) << 0xe));
        }
        // --- trecho 6/6 (linhas 113-119 do .c): s3 >= 0x81 ---
        else
        {
            if (iVar7 != 0x81)
            {
                return;
            }
            W8(0x80093dd9u, 0u);
            W32(0x800947c8u, 0u);
        }

        // --- busca final (linhas 121-134 do .c): LAB_80044c5c ---
    lab44c5c:
        uint puVar6 = 0x8009ec70u;
        int cont = 0;
        int limite = S32(0x8009479cu);
        if (0 < limite)
        {
            do
            {
                if (S32(puVar6 + 0x14u) == param_1) break;
                cont++;
                puVar6 += 0x18u;
            } while (cont < limite);
            if (cont < limite)
            {
                FUN_80029afc(puVar6, param_1);
            }
        }
    }
}
