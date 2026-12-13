// PS1 0x8004930C  FUN_8004930c
// Traduzido de: referencia/GAME/8004930C_FUN_8004930c.c
// Golpe do personagem param_1 contra os slots 0..DAT_800940b0-1: pega a posicao do atacante em
// FUN_8001cf08(param_1, 0, &local_80) e, para cada vitima ainda nao atingida por este golpe
// (bit (1 << slot) limpo em +0x52 do atacante, lido com srav/andi) e com FUN_80048cfc(word em +0xC da
// vitima) == 0, mede a distancia com FUN_800163f4(x>>16, z>>16, vitima+0x2A, vitima+0x32) e a guarda em
// 0x800941A0: so acerta se for menor que a tabela de alcance 0x80094120[S16(vitima+0x34)]. Entao calcula
// o angulo FUN_8001614c(vitima+0x2A, vitima+0x32, atacante+0x2A, atacante+0x32), monta
// local_40 = (S16(vitima+0x38) * 0x20 - angulo) + 0xC000, emite a particula 0x361 com
// FUN_8001697c/FUN_80017c78/char_hit_sfx, trata 3 armas especiais (0x1DE->0x1DF com 0x257, 0x1E0->0x1E1
// com 0x258, 0x1E2->0x1E3 com 0x259; o C escreve 599, 600 e 0x259, MIPS confirma 0x257/0x258/0x259)
// gravando 0x80056670(0x71,0xFF,0x1900) e 0xC repeticoes de FUN_800315a4, grava o byte do atacante em
// vitima+0x81, faz 8x FUN_800310b8 e 0x20x FUN_8003100c e chama object_damage_player(+0x81, slot, arma).
// Se vitima+0x42 < 1: FUN_80029a40 quando o tipo do atacante e 0x20/0x31/0x32/0x30/0xE, FUN_80017e30,
// FUN_8001b8dc, FUN_80019f00(modelo, 0x93) e +0x42 = 0. Senao liga o bit em +0x52 do atacante e, se
// vitima+0x4A < 0x31, FUN_80019f00(modelo, 0x85/0x98 conforme bit 15 de local_40); caso contrario
// FUN_80029a40 (mesmo teste de tipo), FUN_80019f00(modelo, 0x93/0x9A), FUN_80017e30 e +0x4A = 0.
// Sempre retorna 1 ao acertar; 0 quando nenhuma vitima e atingida.
// Globais (nomes do C e deslocamentos): DAT_800940b0 (contagem de slots); DAT_80094120 (alcance);
//   DAT_800941a0 (distancia); DAT_8009a3c8 = g_weapons (0x24 bytes, 9 words por arma);
//   DAT_800b3be8 (words indexadas por S16(+0x34)); DAT_800b4318 = g_chars (passo 0x3d words = 0xF4);
//   DAT_800b4324 (+0xC), DAT_800b4342 (+0x2A), DAT_800b434a (+0x32), DAT_800b434c (+0x34, passo 0x7a
//   shorts), DAT_800b4350 (+0x38), DAT_800b435a (+0x42), DAT_800b4362 (+0x4A), DAT_800b436a (+0x52),
//   DAT_800b4396 (+0x7E, byte S8 da arma), DAT_800b4399 (+0x81, byte).
//   DAT_800b4394 e o inicio do mesmo word (+0x7C do slot), origem de +0x7E no C.
//   0x800B4418 consta da lista do Ghidra mas nao aparece em nenhuma instrucao de 0x8004930C..0x80049860.
// Mapa do C: local_58 = g_chars + param_1*0x3d (atacante); psVar8 = &DAT_800b4362 + slot*0x7a, logo
//   psVar8[-0x1f] = +0xC, psVar8[-0x10] = +0x2A, psVar8[-0xc] = +0x32, psVar8[-0xb] = +0x34,
//   psVar8[-9] = +0x38, psVar8[-4] = +0x42, *psVar8 = +0x4A e (int)psVar8+0x37 = +0x81;
//   local_74 = 0 e um store morto (nunca lido) e foi omitido; local_80/local_7c/local_78 ficam no Quadro.
// Constantes do C: 0x3d, 0x7a, 0xf4, 2, 9, 0x31, 0x52, 0x1f, 0xb, 0x10, 0xc, 0x2a, 0x32, 0x9, 0x20,
//   0xc000, 0x361, 0x400, 0x1de, 0x1df, 0x71, 0xff, 0x1900, 599, 600, 0x200, 0x1e0, 0x1e1, 0x1e2,
//   0x1e3, 0x259, 0x37, 8, 0x30, 0xe, 0x93, 0x85, 0x98, 0x9a.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004930C)]
    public static int FUN_8004930c(int param_1)
    {
        using var quadro = new Quadro(0x20);
        uint pos = quadro.Endereco;                                        // C: &local_80 (x em +0, y em +4, z em +8)
        uint atk = 0x800B4318u + unchecked((uint)param_1) * 0xF4u;         // C: local_58 = &g_chars + param_1 * 0x3d
        int tipoAtk = S16(0x800B434Cu + unchecked((uint)param_1) * 0xF4u); // C: local_60
        uint arma = Enderecos.g_weapons + unchecked((uint)(S8(0x800B4396u + unchecked((uint)param_1) * 0xF4u) * 0x24)); // C: local_50
        int armaId = S32(arma);                                            // C: local_48 = *local_50
        int menor = unchecked((uint)(tipoAtk - 0x31)) < 2u ? 1 : 0;        // C: local_38 = (local_60 - 0x31U < 2), sem sinal

        FUN_8001cf08(param_1, 0, pos);
        int s7 = 0;
        uint vitima = 0x800B4318u;                                         // C: puVar6 = &g_chars
        while (s7 < S32(0x800940B0u))
        {
            uint vit = 0x800B4318u + unchecked((uint)s7) * 0xF4u;
            if (((S16(atk + 0x52u) >> (s7 & 0x1F)) & 1) == 0 &&
                FUN_80048cfc(S32(vit + 0xCu)) == 0)                        // C: FUN_80048cfc(*(psVar8 + -0x1f))
            {
                int idx = S16(vit + 0x34u);                                // C: local_68 = psVar8[-0xb]
                int dist = FUN_800163f4(S32(pos) >> 0x10, S32(pos + 8u) >> 0x10, S16(vit + 0x2Au), S16(vit + 0x32u));
                W32(0x800941A0u, unchecked((uint)dist));
                if (dist < S16(0x80094120u + unchecked((uint)(idx * 2))))
                {
                    short ang = unchecked((short)FUN_8001614c(S16(vit + 0x2Au), S16(vit + 0x32u),
                                                             S16(atk + 0x2Au), S16(atk + 0x32u)));
                    short sVar1 = S16(vit + 0x38u);                        // C: sVar1 = psVar8[-9]
                    ushort local40 = unchecked((ushort)(sVar1 * 0x20 - ang + 0xC000));
                    FUN_8001697c(0x361, S32(pos), S32(pos + 4u), S32(pos + 8u));
                    FUN_80017c78(s7);
                    char_hit_sfx(s7);
                    int uVar7 = sVar1 ^ 0x400;
                    if (armaId == 0x1DE)
                    {
                        W32(arma, 0x1DFu);
                        FUN_80056670(0x71, 0xFF, 0x1900);
                        for (int i = 0; i < 0xC; i++)
                        {
                            FUN_800315a4(0x257, unchecked((uint)S32(pos)), unchecked((uint)S32(pos + 4u)),
                                         unchecked((uint)S32(pos + 8u)), unchecked((short)(uVar7 - 0x200)));
                        }
                    }
                    if (armaId == 0x1E0)
                    {
                        W32(arma, 0x1E1u);
                        FUN_80056670(0x71, 0xFF, 0x1900);
                        for (int i = 0; i < 0xC; i++)
                        {
                            FUN_800315a4(0x258, unchecked((uint)S32(pos)), unchecked((uint)S32(pos + 4u)),
                                         unchecked((uint)S32(pos + 8u)), unchecked((short)(uVar7 - 0x200)));
                        }
                    }
                    if (armaId == 0x1E2)
                    {
                        W32(arma, 0x1E3u);
                        FUN_80056670(0x71, 0xFF, 0x1900);
                        for (int i = 0; i < 0xC; i++)
                        {
                            FUN_800315a4(0x259, unchecked((uint)S32(pos)), unchecked((uint)S32(pos + 4u)),
                                         unchecked((uint)S32(pos + 8u)), unchecked((short)(uVar7 - 0x200)));
                        }
                    }
                    W8(vit + 0x81u, unchecked((byte)param_1));             // C: *(undefined1 *)((int)psVar8 + 0x37)
                    for (int i = 0; i < 8; i++)
                    {
                        FUN_800310b8(unchecked((uint)S32(pos)), unchecked((uint)S32(pos + 4u)),
                                     unchecked((uint)S32(pos + 8u)), unchecked((short)uVar7));
                    }
                    for (int i = 0; i < 0x20; i++)
                    {
                        FUN_8003100c(unchecked((uint)S32(pos)), unchecked((uint)S32(pos + 4u)),
                                     unchecked((uint)S32(pos + 8u)), unchecked((short)uVar7));
                    }
                    object_damage_player(unchecked((uint)S8(vit + 0x81u)), unchecked((uint)s7), armaId);
                    if (S16(vit + 0x42u) < 1)                              // C: psVar8[-4] < 1
                    {
                        if (tipoAtk == 0x20 || menor != 0 || tipoAtk == 0x30 || tipoAtk == 0xE)
                        {
                            FUN_80029a40(param_1);
                        }
                        FUN_80017e30(s7);
                        FUN_8001b8dc(s7);
                        FUN_80019f00(vitima, S32(0x800B3BE8u + unchecked((uint)(idx * 4))), 0x93);
                        W16(vit + 0x42u, 0);
                    }
                    else
                    {
                        W16(atk + 0x52u, unchecked((ushort)(U16(atk + 0x52u) | (ushort)(1 << (s7 & 0x1F)))));
                        if (S16(vit + 0x4Au) < 0x31)                       // C: *psVar8 < 0x31
                        {
                            FUN_80019f00(vitima, S32(0x800B3BE8u + unchecked((uint)(idx * 4))),
                                         unchecked((short)local40) < 0 ? 0x85 : 0x98);
                        }
                        else
                        {
                            if (tipoAtk == 0x20 || menor != 0 || tipoAtk == 0x30 || tipoAtk == 0xE)
                            {
                                FUN_80029a40(param_1);
                            }
                            FUN_80019f00(vitima, S32(0x800B3BE8u + unchecked((uint)(idx * 4))),
                                         unchecked((short)local40) < 0 ? 0x93 : 0x9A);
                            FUN_80017e30(s7);
                            W16(vit + 0x4Au, 0);
                        }
                    }
                    return 1;
                }
            }
            s7++;
            vitima += 0xF4u;
        }
        return 0;
    }
}
