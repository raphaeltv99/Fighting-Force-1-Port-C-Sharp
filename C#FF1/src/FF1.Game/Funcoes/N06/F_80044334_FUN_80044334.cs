// PS1 0x80044334  FUN_80044334
// Traduzido de: referencia/GAME/80044334_FUN_80044334.c
// Sequencia de morte de um chefe (variante da 0x80043978): rearma +0x1A quando 0x80093D60 == 2;
// fases por s3 = 0x80093DD0 - S16(+0x1A): 15..49 gira com fator 0x58 (e grava 0x800947C8 = param_1),
// 50..59 gira 0x200 por 0xA0 (som 0xE9/0x78/0x1C00 em s3 == 0x32), 60..139 gira 0x100 com fator
// (s3-0x3C)*-2+0xA0 (sons 0xE9/0xA2/0x1C00 em 0x41 e 0xE6/0x5F/0x1600 em 0x55; particulas 0x367
// de s3 >= 0x56 em passos impares), 0x8C para o som de +0x1C e zera 0x80093DD9. Termina com a busca
// na tabela 0x8009EC70 e FUN_80029afc (somente se achou o registro).
// Globais com os nomes do C: DAT_800802d0, DAT_800806d0, DAT_80093d60, DAT_80093dd0, DAT_80093dd9,
//   DAT_8009479c, DAT_800947c8, DAT_8009ec70, DAT_8009ec84 (+0x14), DAT_8009ec88 (passo 0x18),
//   DAT_8009ec9c, DAT_8009eca0. puVar4 + 10 (0xA shorts) = registro + 0x14; passo de 0xc shorts = 0x18.
//   Locais: sp+0x20 (local_40[0]) e sp+0x28 (local_38) — volume/tom do FUN_800614f4.
// Limiares: 0xf (15), 0x32 (50), 0x3c (60), 0x3b (59), 0x56 (86), 0x8c (140).
// Constantes: 0x10, 0x1a, 0x1c, 0x4, 0x8, 0xc, 0x14, 0x18, 0xa, 0x58, 0x200, 0x100, 0xa0, 0x3c,
//   2, 0x41, 0x55, 0xe9, 0xa2, 0x78, 0xe6, 0x5f, 0x1c00, 0x1600, 0x8000, 0x367, 0x30000, 0x10000,
//   0x80, 0xffffff80, 0xffffff00, -1; deslocamentos 4, 5 e mascara 0xffe (indice *2 bytes).
//   // C: goto LAB_800446a4 (0x800446a4) = busca final na tabela 0x8009EC70.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80044334)]
    public static void FUN_80044334(int param_1)
    {
        uint p = unchecked((uint)param_1);
        uint uVar5 = unchecked(U32(0x80093dd0u) - unchecked((uint)(int)S16(p + 0x1au)));
        int s3 = unchecked((int)uVar5);
        int iVar2;

        // --- trecho 1/5 (linhas 27-34 do .c): rearme de +0x1A e corte de 15 ---
        if (S16(p + 0x1au) == -1)
        {
            if (S32(0x80093d60u) != 2)
                goto lab446a4;
            W16(p + 0x1au, U16(0x80093dd0u));
        }
        if (s3 < 0xf)
        {
            return;
        }

        // --- trecho 2/5 (linhas 35-40 do .c): 15..49, fator 0x58 ---
        if (s3 < 0x32)
        {
            W32(0x800947c8u, p);
            uint idx = unchecked((uint)U16(p + 0x10u) >> 5) * 2u;
            W32(p + 4u, unchecked(S32(p + 4u) - S16(0x800802d0u + idx) * 0x58));
            W32(p + 0xcu, unchecked(S32(p + 0xcu) + S16(0x800806d0u + idx) * 0x58));
        }
        // --- trecho 3/5 (linhas 90-99 do .c): 50..59, angulo -0x200, fator 0xA0 ---
        else if (s3 < 0x3c)
        {
            if (s3 == 0x32)
            {
                FUN_80056670(0xe9, 0x78, 0x1c00);
            }
            uint uVar3 = unchecked(U16(p + 0x10u) - 0x200u);
            W16(p + 0x10u, uVar3);
            uVar3 = (uVar3 >> 4) & 0xffeu;
            W32(p + 4u, unchecked(S32(p + 4u) + S16(0x800802d0u + uVar3) * -0xa0));
            W32(p + 0xcu, unchecked(S32(p + 0xcu) + S16(0x800806d0u + uVar3) * 0xa0));
        }
        // --- trecho 4/5 (linhas 42-89 do .c): 60..139, angulo -0x100 e fator (s3-0x3c)*-2+0xa0 ---
        else if (s3 < 0x8c)
        {
            if (s3 == 0x41)
            {
                FUN_80056670(0xe9, 0xa2, 0x1c00);
            }
            uint uVar3 = unchecked(U16(p + 0x10u) - 0x100u);
            W16(p + 0x10u, uVar3);
            iVar2 = unchecked((s3 - 0x3c) * -2 + 0xa0);
            uVar3 = (uVar3 >> 4) & 0xffeu;
            W32(p + 4u, unchecked(S32(p + 4u) - iVar2 * S16(0x800802d0u + uVar3)));
            W32(p + 0xcu, unchecked(iVar2 * S16(0x800806d0u + uVar3) + S32(p + 0xcu)));
            if (s3 == 0x55)
            {
                FUN_80056670(0xe6, 0x5f, 0x1600);
            }
            if (0x55 < s3 && (uVar5 & 1u) != 0)
            {
                using var quadro = new Quadro(0x30); // local_40 sp+0x20 e local_38 sp+0x28
                FUN_80010040();
                FUN_80011d20();
                FUN_800101cc(0x8000);
                FUN_8001033c((int)S16(p + 0x10u));
                FUN_800614f4(0x80u, 0u, 0xffffff00u, quadro.Endereco + 0x20u);
                FUN_80031b20(0x367, unchecked((S32(quadro.Endereco + 0x20u) << 16)) + S32(p + 4u),
                             unchecked(S32(p + 8u) + 0x30000),
                             unchecked((S32(quadro.Endereco + 0x28u) << 16)) + S32(p + 0xcu), 0, 0, 0);
                FUN_80010028();
                FUN_80010040();
                FUN_80011d20();
                FUN_800101cc(0x8000);
                FUN_8001033c((int)S16(p + 0x10u));
                FUN_800614f4(0xffffff80u, 0u, 0xffffff00u, quadro.Endereco + 0x20u);
                FUN_80031b20(0x367, unchecked((S32(quadro.Endereco + 0x20u) << 16)) + S32(p + 4u),
                             unchecked(S32(p + 8u) + 0x30000),
                             unchecked((S32(quadro.Endereco + 0x28u) << 16)) + S32(p + 0xcu), 0, 0, 0);
                FUN_80010028();
            }
        }
        // --- trecho 5/5 (linhas 79-87 do .c): s3 >= 0x8C ---
        else
        {
            if (uVar5 != 0x8cu)
            {
                return;
            }
            if (S16(p + 0x1cu) != 0)
            {
                FUN_800567f8(unchecked((uint)(S16(p + 0x1cu) - 1)));
            }
            W8(0x80093dd9u, 0u);
        }

        // --- busca final (linhas 100-113 do .c): LAB_800446a4 ---
    lab446a4:
        uint puVar4 = 0x8009ec70u;
        int cont = 0;
        int limite = S32(0x8009479cu);
        if (0 < limite)
        {
            do
            {
                if (S32(puVar4 + 0x14u) == param_1) break;
                cont++;
                puVar4 += 0x18u;
            } while (cont < limite);
            if (cont < limite)
            {
                FUN_80029afc(puVar4, param_1);
            }
        }
    }
}
