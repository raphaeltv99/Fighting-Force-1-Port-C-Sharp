// PS1 0x80043978  FUN_80043978
// Traduzido de: referencia/GAME/80043978_FUN_80043978.c
// Grande (2492 bytes) — trechos marcados abaixo.
// Sequencia de morte/explosao de um chefe: atualiza o som de +0x1E (volume por FUN_80046884/80042820
// e tom 0x1900 + 8*(s3>>3)), rearma quando +0x1A == -1 (0x80093DD9, 0x80093D60 == 1, FUN_80047434),
// depois executa fases pelo contador s3 = 0x80093DD0 - S16(+0x1A): rotacao/passos de seno e cosseno
// (0x800802D0/0x800806D0), particulas FUN_80031b20 (0x367) e a explosao do tipo 0xA2 da tabela
// 0x800B89F0 (9 words por registro) que vira 0xA3. Termina com FUN_80029afc na tabela 0x8009EC70.
// Globais com os nomes do C: DAT_800802d0, DAT_800806d0, DAT_80093d60, DAT_80093dd0, DAT_80093dd9,
//   DAT_8009403c, DAT_80094190, DAT_800941a8, DAT_8009479c, DAT_8009ec70, DAT_8009ec7a,
//   DAT_8009ec84, DAT_8009ec88, DAT_8009ec9c, DAT_8009eca0, DAT_800b89f0, DAT_800b8a14,
//   DAT_800b8a18, DAT_800b8a1c, DAT_800b8a20.
//   Registro de 0x800b89f0: 9 words = 0x24 bytes (tipo em +0x0, x +0x4, y +0x8, z +0xc).
//   Registro de 0x8009ec70: 0xc shorts = 0x18 bytes por registro; 10 (0xa shorts) = registro + 0x14;
//   puVar7[5] = registro + 0xa (estado 1); DAT_8009ec84 = registro + 0x14; passo 0x18.
//   Locais: sp+0x20 volume e sp+0x24 tom (local_68/local_64); sp+0x28/0x30 = local_60/local_58;
//   sp+0x38/0x40 = local_50/local_48.
// Fases de s3: 10 (0xa), 0x28 (40), 0x46 (70), 0x50 (80), 0x59 (89), 0x5a (90), 0x62 (98),
//   0x6a (106) e 0x6b (107); 0x41 (65) limita a escala de volume; 0x45 (69) dispara o som 0x83.
// Constantes: 0x10, 0x12, 0x1a, 0x1c, 0x1e, 0x80, 0xa0, 0xc0, 0x100, 0x30000, 0x600, 0x1900,
//   0x1600, 0x1800, 0x84, 0x83, 0x86, 0xff, 0x8000, 0x367, 0x4, 0x8, 0xc, 0x14, 0x15, 0xe, 0xf,
//   0xa2, 0xa3, 0x1f, 0x17f, 0x10000, 0x17f0000, 0x600000, 0x400000, 0x300000, 0x200000, 0x100000,
//   0xec000000, 0xffffffb0, 0xffffff80, -1; deslocamentos 6, 3, 8 e indice *0x80 (bytes *0x100).
//   // C: goto LAB_800442b4 (0x800442b4) = busca final na tabela e FUN_80029afc.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80043978)]
    public static void FUN_80043978(int param_1)
    {
        uint p = unchecked((uint)param_1);
        uint uVar10 = unchecked(U32(0x80093dd0u) - unchecked((uint)(int)S16(p + 0x1au)));
        int s3 = unchecked((int)uVar10);
        int iVar4;

        using var quadro = new Quadro(0x48); // sp+0x20 .. sp+0x44

        // --- trecho 1/8 (linhas 47-56 do .c): som de +0x1E ---
        if (0 < S16(p + 0x1eu))
        {
            FUN_80046884(unchecked((int)(p + 4u)), quadro.Endereco + 0x20u, quadro.Endereco + 0x24u);
            if (0 < s3)
            {
                FUN_80056840(unchecked((uint)(S16(p + 0x1eu) - 1)), (s3 >> 3) * 8 + 0x1900);
                if (s3 < 0x41)
                {
                    int vol = S32(quadro.Endereco + 0x20u);
                    vol = unchecked((int)(uVar10 * unchecked((uint)vol))) >> 6;
                    W32(quadro.Endereco + 0x20u, unchecked((uint)vol));
                }
            }
            int local68 = FUN_80042820(S32(quadro.Endereco + 0x20u), unchecked((int)0xffffffb0u));
            W32(quadro.Endereco + 0x20u, unchecked((uint)local68));
            FUN_800568c8(unchecked((uint)(S16(p + 0x1eu) - 1)), local68, S32(quadro.Endereco + 0x24u));
        }

        // --- trecho 2/8 (linhas 57-64 do .c): rearme de +0x1A ---
        if (S16(p + 0x1au) == -1)
        {
            if (U8(0x80093dd9u) == 0)
                goto lab442b4;
            if (S32(0x80093d60u) != 1)
                goto lab442b4;
            if (FUN_80047434(unchecked((int)0xec000000u)))
                goto lab442b4;
            W16(p + 0x1au, U16(0x80093dd0u));
            W16(p + 0x1eu, unchecked(FUN_80056670(0x84, 0, 0x1900) + 1u));
            W32(0x80093d60u, unchecked(U32(0x80093d60u) + 1u));
        }

        // --- trecho 3/8 (linhas 65-72 do .c): s3 < 10 e s3 < 0x28 ---
        if (s3 < 10)
        {
            return;
        }
        if (s3 < 0x28)
        {
            uint idx = unchecked((uint)U16(p + 0x10u) >> 5) * 2u;
            W32(p + 4u, unchecked(S32(p + 4u) + S16(0x800802d0u + idx) * -0x80));
            W32(p + 0xcu, unchecked(S32(p + 0xcu) + S16(0x800806d0u + idx) * 0x80));
        }
        // --- trecho 4/8 (linhas 73-84 do .c): s3 < 0x46 ---
        else if (s3 < 0x46)
        {
            uint uVar5 = unchecked(U16(p + 0x10u) + 0xc0u);
            W16(p + 0x10u, uVar5);
            uVar5 = (uVar5 >> 4) & 0xffeu;
            W32(p + 4u, unchecked(S32(p + 4u) + S16(0x800802d0u + uVar5) * -0xa0));
            W32(p + 0xcu, unchecked(S32(p + 0xcu) + S16(0x800806d0u + uVar5) * 0xa0));
            if (s3 == 0x45)
            {
                W16(p + 0x1cu, unchecked(FUN_80056670(0x83, 0xff, 0x1600) + 1u));
            }
        }
        // --- trecho 5/8 (linhas 85-111 do .c): s3 < 0x50 (buffer local_60/local_58) ---
        else if (s3 < 0x50)
        {
            uint uVar5 = unchecked(U16(p + 0x10u) - 0x600u);
            W16(p + 0x10u, uVar5);
            uVar5 = (uVar5 >> 4) & 0xffeu;
            W32(p + 4u, unchecked(S32(p + 4u) - S16(0x800802d0u + uVar5) * 0xc0));
            W32(p + 0xcu, unchecked(S32(p + 0xcu) + S16(0x800806d0u + uVar5) * 0xc0));
            if ((uVar10 & 1u) != 0)
            {
                FUN_80010040();
                FUN_80011d20();
                FUN_800101cc(0x8000);
                FUN_8001033c((int)S16(p + 0x10u));
                FUN_800614f4(0x80u, 0u, 0x100u, quadro.Endereco + 0x28u);
                FUN_80031b20(0x367, unchecked((S32(quadro.Endereco + 0x28u) << 16)) + S32(p + 4u),
                             unchecked(S32(p + 8u) + 0x30000),
                             unchecked((S32(quadro.Endereco + 0x30u) << 16)) + S32(p + 0xcu), 0, 0, 0);
                FUN_80010028();
                FUN_80010040();
                FUN_80011d20();
                FUN_800101cc(0x8000);
                FUN_8001033c((int)S16(p + 0x10u));
                FUN_800614f4(0xffffff80u, 0u, 0x100u, quadro.Endereco + 0x28u);
                FUN_80031b20(0x367, unchecked((S32(quadro.Endereco + 0x28u) << 16)) + S32(p + 4u),
                             unchecked(S32(p + 8u) + 0x30000),
                             unchecked((S32(quadro.Endereco + 0x30u) << 16)) + S32(p + 0xcu), 0, 0, 0);
                FUN_80010028();
            }
        }
        // --- trecho 6/8 (linhas 112-111 do .c): 0x50 <= s3 <= 0x59 (buffer local_50/local_48) ---
        else if (s3 < 0x5a)
        {
            uint uVar5 = unchecked(U16(p + 0x10u) - 0x80u);
            W16(p + 0x10u, uVar5);
            uVar5 = (uVar5 >> 4) & 0xffeu;
            W32(p + 4u, unchecked(S32(p + 4u) - S16(0x800802d0u + uVar5) * 0x100));
            W32(p + 0xcu, unchecked(S32(p + 0xcu) + S16(0x800806d0u + uVar5) * 0x100));
            if ((uVar10 & 1u) != 0)
            {
                FUN_80010040();
                FUN_80011d20();
                FUN_800101cc(0x8000);
                FUN_8001033c((int)S16(p + 0x10u));
                FUN_800614f4(0x80u, 0u, 0x100u, quadro.Endereco + 0x38u);
                FUN_80031b20(0x367, unchecked((S32(quadro.Endereco + 0x38u) << 16)) + S32(p + 4u),
                             unchecked(S32(p + 8u) + 0x30000),
                             unchecked((S32(quadro.Endereco + 0x40u) << 16)) + S32(p + 0xcu), 0, 0, 0);
                FUN_80010028();
                FUN_80010040();
                FUN_80011d20();
                FUN_800101cc(0x8000);
                FUN_8001033c((int)S16(p + 0x10u));
                FUN_800614f4(0xffffff80u, 0u, 0x100u, quadro.Endereco + 0x38u);
                FUN_80031b20(0x367, unchecked((S32(quadro.Endereco + 0x38u) << 16)) + S32(p + 4u),
                             unchecked(S32(p + 8u) + 0x30000),
                             unchecked((S32(quadro.Endereco + 0x40u) << 16)) + S32(p + 0xcu), 0, 0, 0);
                FUN_80010028();
            }
        }
        // --- trecho 7/8 (linhas 113-189 do .c): s3 >= 0x5A ---
        else if (s3 < 0x62)
        {
            if (uVar10 == 0x5au)
            {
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
                uint piVar9 = 0x800b89f0u;
                uint piVar6 = unchecked(0x800b89f0u + (uint)(S32(0x8009403cu) * 9) * 4u);
                bool achou = false;
                if (0x800b89f0u < piVar6)
                {
                    do
                    {
                        achou = true;
                        if (U32(piVar9) == 0xa2u) break;
                        achou = false;
                        piVar9 += 0x24u;
                    } while (piVar9 < piVar6);
                }
                if (achou)
                {
                    FUN_80056670(0x86, 0xff, 0x1800);
                    W32(0x800941a8u, 0x10u);
                    W32(0x80094190u, 4u);
                    int px = S32(piVar9 + 4u);
                    int py = S32(piVar9 + 8u);
                    int pz = S32(piVar9 + 0xcu);
                    FUN_80031b20(0x367, unchecked(px - 0x400000), unchecked(py - (int)((rand() & 0x17fu) * 0x10000u)), unchecked(pz - 0x17f0000), 0, 0, 0);
                    FUN_80031b20(0x367, unchecked(px - 0x300000), unchecked(py - (int)((rand() & 0x17fu) * 0x10000u)), unchecked(pz - 0x17f0000), 0, 0, 0);
                    FUN_80031b20(0x367, unchecked(px - 0x200000), unchecked(py - (int)((rand() & 0x17fu) * 0x10000u)), unchecked(pz - 0x17f0000), 0, 0, 0);
                    FUN_80031b20(0x367, unchecked(px - 0x100000), unchecked(py - (int)((rand() & 0x17fu) * 0x10000u)), unchecked(pz - 0x17f0000), 0, 0, 0);
                    FUN_80031b20(0x367, px, unchecked(py - (int)((rand() & 0x17fu) * 0x10000u)), unchecked(pz - 0x17f0000), 0, 0, 0);
                    FUN_80031b20(0x367, unchecked(px + 0x100000), unchecked(py - (int)((rand() & 0x17fu) * 0x10000u)), unchecked(pz - 0x17f0000), 0, 0, 0);
                    FUN_80031b20(0x367, unchecked(px + 0x200000), unchecked(py - (int)((rand() & 0x17fu) * 0x10000u)), unchecked(pz - 0x17f0000), 0, 0, 0);
                    FUN_80031b20(0x367, unchecked(px + 0x300000), unchecked(py - (int)((rand() & 0x17fu) * 0x10000u)), unchecked(pz - 0x17f0000), 0, 0, 0);
                    FUN_80031b20(0x367, unchecked(px + 0x400000), unchecked(py - (int)((rand() & 0x17fu) * 0x10000u)), unchecked(pz - 0x17f0000), 0, 0, 0);
                    W32(piVar9, 0xa3u);
                }
            }
            uint idx = unchecked((uint)((s3 - 0x5a) * 0x80 * 2));
            iVar4 = -(S16(0x800802d0u + idx) >> 4);
            W16(p + 0x12u, iVar4);
            iVar4 = unchecked((iVar4 >> 6) << 0xf);
            W32(p + 8u, iVar4);
        }
        // --- trecho 8/8 (linhas 172-233 do .c): 0x62 <= s3 <= 0x6A e s3 > 0x6A ---
        else if (s3 < 0x6b)
        {
            uint idx = unchecked((uint)((s3 - 0x62) * 0x80 * 2));
            iVar4 = -(S16(0x800802d0u + idx) >> 5);
            W16(p + 0x12u, iVar4);
            iVar4 = unchecked((iVar4 >> 6) << 0xe);
            W32(p + 8u, iVar4);
        }
        else
        {
            uint r1 = rand();
            uint r2 = rand();
            FUN_80031b20(0x367, unchecked((int)((r1 & 0x1fu) << 16)) + S32(p + 4u),
                         unchecked(S32(p + 8u) - 0x600000),
                         unchecked((int)((r2 & 0x1fu) << 16)) + S32(p + 0xcu), 0, 0, 0);
            r1 = rand();
            r2 = rand();
            FUN_80031b20(0x367, unchecked((int)((r1 & 0x1fu) << 16)) + S32(p + 4u),
                         unchecked(S32(p + 8u) - 0x600000),
                         unchecked((int)((r2 & 0x1fu) << 16)) + S32(p + 0xcu), 0, 0, 0);
            return;
        }

        // --- trecho final (linhas 224-236 do .c): LAB_800442b4 ---
    lab442b4:
        uint puVar7 = 0x8009ec70u;
        int cont = 0;
        int limite = S32(0x8009479cu);
        if (0 < limite)
        {
            do
            {
                if (S32(puVar7 + 0x14u) == param_1 && S16(puVar7 + 0xau) == 1) break;
                cont++;
                puVar7 += 0x18u;
            } while (cont < limite);
        }
        FUN_80029afc(puVar7, param_1);
    }
}
