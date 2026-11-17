// PS1 0x8001D10C  FUN_8001d10c
// Traduzido de: referencia/GAME/8001D10C_FUN_8001d10c.c
// Ataque de arma do jogador param_1 contra os objetos da lista 0x800B4500 (passo 0xF4; campos por
// +0x4A = 0x800B454A + i*0x7A shorts). Monta o ponto de golpe com FUN_8001cf08(param_1, param_2,
// buffer de 0x10 bytes: x, y, z) e chama FUN_8001bbe8(buffer, param_1); se retornar 0 varre os slots
// 2..7 (uVar9 != param_1, modelo +0x34 != -1 e != 0x11/0x33, +0x50 == 0, bit do slot livre na
// mascara S16(local_48 + 0x52) via srav, FUN_80048cfc(+0xC) == 0, +0x2C >= 0): grava
// DAT_800941A0 = FUN_800163f4(x>>16, z>>16, +0x2A, +0x32) e exige DAT_800941A0 <
// S16(0x80094120[modelo]). Entao cone FUN_8001614c(+0x2A, +0x32, atacante+0x2A, atacante+0x32),
// angulo local_38 = (U16(+0x38)<<5 - cone + 0xC000) em 16 bits, FX 0x361, sfx, FUN_80017c78, som
// 0x17/0xFF/0x1800, decremento da municao S16(0x8009A3DE[arma*0x12]) (em 0 zera com 0xFFFF e
// FUN_80017e30) e evolucao 0x1DE->0x1DF, 0x1E0->0x1E1, 0x1E2->0x1E3 (som 0x71/0xFF/0x1900 e 12x
// FUN_800315a4(599/600/0x259) com (S16(+0x38)^0x400)-0x200). Grava param_1 em +0x81, 8x FUN_8003124c
// e 0x20x FUN_80031164 com uVar8, object_damage_player(local_58, uVar9, local_40); se HP (+0x42) < 1
// morre (FUN_8001b8dc, modelo 0x93, +0x42 = 0) e senao religa a mascara e anima: +0x4A < 0x31 ->
// 0x85, ou (rand & 1) | 0x98 de frente; +0x4A >= 0x31 -> 0x93/0x9A (bit15), +0x4A = 0 e
// FUN_80017e30. Sempre termina com FUN_8001b850(local_58, uVar9) + FUN_8001ce14(uVar9) e retorna 3.
// Se FUN_8001bbe8 != 0, apenas decrementa a municao (zerando com 0xFFFF + FUN_80017e30) e retorna o
// valor dele.
// Globais com os nomes do C: DAT_80094120 (0x80094120), DAT_800941A0 (0x800941A0), g_weapons
//   (0x8009A3C8, 9 words por item), DAT_8009A3DE (0x8009A3DE, passo 0x24), DAT_800B3BE8
//   (0x800B3BE8), DAT_800B436A (0x800B436A, mascara do atacante = local_48 + 0x52), DAT_800B4394 =
//   g_chars + 0x7C (o +2 do C = byte +0x7E = arma do atacante), DAT_800B4500 (0x800B4500, base dos
//   objetos), DAT_800B454A (0x800B454A, +0x4A), DAT_800B452A (0x800B452A, +0x2A), DAT_800B4532
//   (0x800B4532, +0x32), DAT_800B4534 (0x800B4534, +0x34), DAT_800B4538 (0x800B4538, +0x38),
//   DAT_800B4542 (0x800B4542, +0x42, HP), DAT_800B4550 (0x800B4550, +0x50), DAT_800B452C
//   (0x800B452C, +0x2C), DAT_800B450C (0x800B450C, +0xC), DAT_800B4581 (0x800B4581, +0x81);
//   DAT_800B45F4 (0x800B45F4) e DAT_800B46E8 (0x800B46E8) sao o +0x4A dos slots 1 e 2, e
//   DAT_800B4628 (0x800B4628) / DAT_800B4644 (0x800B4644) campos do slot 1.
// Constantes: 0xf4, 0x3d, 0x7a, 9, 0x12, 0x24, 0x16, 2, 3, 0x11, 0x33, 0x1f, 0x10, 0x2a, 0x32,
//   0x34, 0x50, 0xc, 0x2c, 0x38, 0x42, 0x4a, 0x37, 0x7e, 0x361, 0x17, 0xff, 0x1800, 0x1de, 0x1df,
//   0x1e0, 0x1e1, 0x1e2, 0x1e3, 0x71, 0x1900, 599, 600, 0x259, 0x259, 8, 0x20, 0x400, 0x200, 0x93,
//   0x9a, 0x85, 0x98, 0x31, 0xc000, 0xffff, 1, 0.
// Chama: 8001614C, 800163F4, 8001697C, 80017C78, 80017E30, 80019F00, 8001B850, 8001B8DC, 8001BBE8,
//   8001CE14, 8001CF08, 8001F468 (object_damage_player), 800293D8 (char_hit_sfx), 80031164, 8003124C,
//   800315A4, 80048CFC, 80056670, 8006D348 (rand).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001D10C)]
    public static int FUN_8001d10c(uint param_1, int param_2)
    {
        using var quadro = new Quadro(16);
        uint local_48 = Enderecos.g_chars + param_1 * 0xF4u; // C: &g_chars + param_1 * 0x3d
        int iVar5 = S8(local_48 + 0x7Eu);                    // C: *(char *)(...+0x7c+2)
        uint piVar10 = Enderecos.g_weapons + unchecked((uint)(iVar5 * 0x24)); // C: &g_weapons + iVar5*9
        int local_40 = S32(piVar10);                          // C: *piVar10
        uint local_58 = param_1;
        FUN_8001cf08(unchecked((int)param_1), param_2, quadro.Endereco);
        int x = S32(quadro.Endereco);
        int y = S32(quadro.Endereco + 4u);
        int z = S32(quadro.Endereco + 8u);
        // O delay slot de 0x8001D1A8 preenche o quarto word antes dos handlers de colisão.
        W32(quadro.Endereco + 0xCu, 1);
        int iVar3 = unchecked((int)FUN_8001bbe8(quadro.Endereco, unchecked((int)local_58)));
        if (iVar3 == 0)
        {
            W32(quadro.Endereco + 0xCu, 0);
            uint uVar9 = 2;
            uint ps = 0x800B4500u;                 // C: &DAT_800b4500 (local_50)
            do
            {
                if (uVar9 != local_58)
                {
                    int modelo = S16(ps + 0x34u);  // C: psVar7[-0xb]
                    if (modelo != -1 && S16(ps + 0x50u) == 0 && modelo != 0x11 && modelo != 0x33 &&
                        ((S16(local_48 + 0x52u) >> unchecked((int)(uVar9 & 0x1Fu))) & 1) == 0 &&
                        FUN_80048cfc(S32(ps + 0xCu)) == 0)
                    {
                        int local_30 = S32(0x800B3BE8u + unchecked((uint)(modelo * 4)));
                        if (S32(ps + 0x2Cu) > -1) // C: psVar7 + -0xf
                        {
                            int alcance = FUN_800163f4(x >> 0x10, z >> 0x10,
                                S16(ps + 0x2Au), S16(ps + 0x32u));
                            W32(0x800941A0u, unchecked((uint)alcance));
                            if (S32(0x800941A0u) < S16(0x80094120u + unchecked((uint)(modelo * 2))))
                            {
                                int sVar2 = FUN_8001614c(S16(ps + 0x2Au), S16(ps + 0x32u),
                                    S16(local_48 + 0x2Au), S16(local_48 + 0x32u));
                                short sVar1 = S16(ps + 0x38u);
                                ushort local_38 = unchecked((ushort)((U16(ps + 0x38u) << 5) - sVar2 + 0xC000));
                                FUN_8001697c(0x361, x, y, z);
                                char_hit_sfx(unchecked((int)uVar9));
                                FUN_80017c78(unchecked((int)uVar9));
                                FUN_80056670(0x17, 0xFF, 0x1800);
                                uint indice = 0x8009A3DEu + unchecked((uint)(iVar5 * 0x24));
                                ushort municao = U16(indice);
                                W16(indice, unchecked((ushort)(municao - 1)));
                                int uVar8 = sVar1 ^ 0x400;
                                if (unchecked((short)(municao - 1)) < 1)
                                {
                                    FUN_80017e30(unchecked((int)local_58));
                                    W16(indice, 0xFFFF);
                                }
                                if (local_40 == 0x1DE)
                                {
                                    W32(piVar10, 0x1DFu);
                                    FUN_80056670(0x71, 0xFF, 0x1900);
                                    int q = 0;
                                    do
                                    {
                                        FUN_800315a4(599, unchecked((uint)x), unchecked((uint)y), unchecked((uint)z),
                                            unchecked((short)(uVar8 - 0x200)));
                                        q = q + 1;
                                    } while (q < 0xC);
                                }
                                if (local_40 == 0x1E0)
                                {
                                    W32(piVar10, 0x1E1u);
                                    FUN_80056670(0x71, 0xFF, 0x1900);
                                    int q = 0;
                                    do
                                    {
                                        FUN_800315a4(600, unchecked((uint)x), unchecked((uint)y), unchecked((uint)z),
                                            unchecked((short)(uVar8 - 0x200)));
                                        q = q + 1;
                                    } while (q < 0xC);
                                }
                                if (local_40 == 0x1E2)
                                {
                                    W32(piVar10, 0x1E3u);
                                    FUN_80056670(0x71, 0xFF, 0x1900);
                                    int q = 0;
                                    do
                                    {
                                        FUN_800315a4(0x259, unchecked((uint)x), unchecked((uint)y), unchecked((uint)z),
                                            unchecked((short)(uVar8 - 0x200)));
                                        q = q + 1;
                                    } while (q < 0xC);
                                }
                                W8(ps + 0x81u, unchecked((byte)local_58)); // C: psVar7 + 0x37
                                int q2 = 0;
                                do
                                {
                                    FUN_8003124c(unchecked((int)uVar9), unchecked((uint)x), unchecked((uint)y),
                                        unchecked((uint)z), unchecked((short)uVar8));
                                    q2 = q2 + 1;
                                } while (q2 < 8);
                                q2 = 0;
                                do
                                {
                                    FUN_80031164(unchecked((int)uVar9), unchecked((uint)x), unchecked((uint)y),
                                        unchecked((uint)z), unchecked((short)uVar8));
                                    q2 = q2 + 1;
                                } while (q2 < 0x20);
                                object_damage_player(local_58, uVar9, local_40);
                                if (S16(ps + 0x42u) < 1) // C: psVar7[-4]
                                {
                                    FUN_8001b8dc(unchecked((int)uVar9));
                                    FUN_80019f00(ps, local_30, 0x93);
                                    W16(ps + 0x42u, 0);
                                }
                                else
                                {
                                    W16(local_48 + 0x52u, unchecked((ushort)(U16(local_48 + 0x52u) | (1 << unchecked((int)(uVar9 & 0x1Fu))))));
                                    if (S16(ps + 0x4Au) < 0x31) // C: *psVar7
                                    {
                                        int som = 0x85;
                                        if (unchecked((int)((uint)local_38 << 16)) >= 0)
                                        {
                                            som = unchecked((int)(rand() & 1u)) | 0x98;
                                        }
                                        FUN_80019f00(ps, local_30, som);
                                    }
                                    else
                                    {
                                        int som = 0x9A;
                                        if (unchecked((int)((uint)local_38 << 16)) < 0)
                                        {
                                            som = 0x93;
                                        }
                                        FUN_80019f00(ps, local_30, som);
                                        W16(ps + 0x4Au, 0);
                                        FUN_80017e30(unchecked((int)uVar9));
                                    }
                                }
                                FUN_8001b850(unchecked((int)local_58), unchecked((int)uVar9));
                                FUN_8001ce14(unchecked((int)uVar9));
                                return 3;
                            }
                        }
                    }
                }
                uVar9 = uVar9 + 1;
                ps = ps + 0xF4u; // C: psVar7 + 0x7a (short*) / local_50 + 0x3d (word*)
            } while (uVar9 < 8);
            return 0;
        }
        uint indiceB = 0x8009A3DEu + unchecked((uint)(iVar5 * 0x24));
        ushort municaoB = U16(indiceB);
        W16(indiceB, unchecked((ushort)(municaoB - 1)));
        if (unchecked((short)(municaoB - 1)) < 1)
        {
            FUN_80017e30(unchecked((int)local_58));
            W16(indiceB, 0xFFFF);
        }
        return iVar3;
    }
}
