// PS1 0x8001C35C  do_detect_sub
// Traduzido de: referencia/GAME/8001C35C_do_detect_sub.c
// Deteccao de golpe com alcance/angulo: zera param_2[3], chama FUN_8001bbe8(param_2, param_1) e, se
// retornar 0, varre os 8 slots (piVar13 = 0x800B4348 + slot*0xF4, puVar12 = g_chars + slot*0xF4).
// Candidato (so se 0x80093D44 != 0 ou slot > 1, slot != param_1): modelo (+0x34) != -1 e != 0x11/0x33,
// HP (+0x42) > 0, +0x2C >= 0, +0x50 == 0, bit do slot livre na mascara S16(0x800B436A + param_1*0xF4)
// (via srav), FUN_80048cfc(+0xC) == 0, cone FUN_8001614c(x>>16, z>>16, +0x2A, +0x32) e alcance
// S16(0x80094120[modelo]) >= S32(0x800941A0). Angulo uVar7 = (U16(+0x38)<<5 - cone2 + 0xC000) em 16
// bits (bit15 = alvo pelas costas). Ataque iVar6 = +0xC (slot < 2) ou FUN_8004c9b0(slot); fora de
// {0x93,0x94,0x9A,0xBF}: liga a mascara, grava param_1 em +0x81, emite 0x362 e marca local_38 = 0x10
// para 0x95/0x97, 0xE6/0xE7/0xE8, +0xC == 0x43 com 0xD0/0xD1/0xD2, e 0x39/0x3B/0x3C (este com a
// animacao 0x3B extra). Com local_38 == 0: sfx, FUN_80017c78, +0xB0 = DD0 + byte da tabela (+0xB8*8
// + +0xB4 + 1), 0x361, 4 FUN_8003124c e 0xC FUN_80031164 (angulo), FUN_8001f41c; senao FUN_8001f230.
// Combo do inimigo (+0xC do atacante) == 0x21 e slot > 1: incrementa o byte +0x7F e em 2/3/4 emite
// 0x35E/0x35F/0x360 e soma 0x32/100/0xFA ao placar 0x80094030[param_1] (refresh_score). +0xC == 0x22
// (relendo +0xC): 12 pares de particulas, 0x80094190 = 4, 0x800941A8 = 8, +0x4A = 0x7F, som 0x4E.
// Morte (HP < 1): FUN_8001b8dc, animacao 0x9C/0x9B/0x93/0x9A, HP = 0. Vivo: com local_38 != 0 salta
// sem chamar FUN_8001ce14; senao religa a mascara e escolhe a reacao por ataque: 0xFD/0x9C -> 0x9C,
// 0xFC/0x9B -> 0x9B, 0x8D/0x8E -> +0x4A = 0; senao testa (+0x4A < 0x31 e ataque-0x42 > 1) para
// 0xEA/0xEB (com 0x800940A8 = DD0 + 0x3C), o else S8(+0x78) == -1 para 0x93/0x9A, e pelas costas
// (bit15) 0xB -> 0x8B e desloca x/y por S16(0x800802D0/0x800806D0)[S16(+0x38)] * 0x18 (modelos
// 0x80082A08/0x80082E8C/0x80083794/0x800849A4), * 0x40 (0x80084520: x+ y-) ou * -0x40 (demais:
// x- y+); 0xE/0xF/0x14/0x15/0x28 -> 0x91/0x92/0x8F/0x90/0x8B(x -= t1*0x70, y += t2*0x70); 2 e
// demais -> 0x85; de frente -> 0x98. Termina em FUN_8001ce14; com 0x80093D5C > 1 retorna 1, senao
// FUN_8001b850(param_1, slot) e 1.
// Globais com os nomes do C: DAT_800802D0 (0x800802D0), DAT_800806D0 (0x800806D0), DAT_80093D44
//   (0x80093D44), DAT_80093D5C (0x80093D5C), DAT_80093DD0 (0x80093DD0), DAT_80094030 (0x80094030,
//   1 word por jogador), DAT_800940A8 (0x800940A8), DAT_80094120 (0x80094120), DAT_80094190
//   (0x80094190), DAT_800941A0 (0x800941A0), DAT_800941A8 (0x800941A8), DAT_800B3BE8 (0x800B3BE8),
//   g_chars (0x800B4318), DAT_800B4324 (0x800B4324, +0xC), DAT_800B4348 (0x800B4348, piVar13),
//   DAT_800B436A (0x800B436A, +0x52), DAT_800B4390 (+0x78) e os modelos 0x80082A08, 0x80082E8C,
//   0x80083794, 0x800849A4, 0x80084520.
// Campos do slot pela base 0x800B4348: +0x4, +0xC, +0x28, +0x2A, +0x2C, +0x30, +0x32, +0x34, +0x38,
//   +0x42, +0x4A, +0x50, +0x78, +0x80, +0x81, +0x84, +0x88; atacante 0x800B4318 + param_1*0xF4:
//   +0xC, +0x2A, +0x32, +0x52, +0x7F.
// Constantes: 0xf4, 8, 2, 1, 0, 0x11, 0x33, 0x1f, 0x93, 0x94, 0x9a, 0xbf, 0x95, 0x97, 0x362, 0x10,
//   0xe6, 0xe8, 0x43, 0xd0, 0xd1, 0x39, 0x3b, 0x361, 4, 0xc, 0x21, 0x35e, 0x35f, 0x360, 0xff400000,
//   0x32, 100, 0xfa, 0x22, 0x4e, 0xff, 0x1600, 0x7f, 0xfd, 0x9c, 0xfc, 0x9b, 0x8d, 0x8e, 0x31, 0x42,
//   0x20, 0xea, 0xeb, 0x3c, 0xb, 0x8b, 0x18, 0x40, 0x70, 0xe, 0xf, 0x14, 0x15, 0x28, 0x85, 0x91,
//   0x92, 0x8f, 0x90, 0x98, 0x80082a08, 0x80082e8c, 0x80083794, 0x800849a4, 0x80084520, 0x800802d0,
//   0x800806d0, 0xc000, 0x10000 (deslocamento de bit >> 0x10), 0x5.
// Chama: 8001614C, 8001697C, 80017C78, 80017E30, 80019F00, 8001A068, 8001B850, 8001B8DC, 8001BBE8,
//   8001CE14, 8001F230, 8001F41C, 800293D8 (char_hit_sfx), 80031164, 8003124C, 80048CFC, 8004C9B0,
//   80056670, 8005E9E8 (refresh_score).
// Rotulos: LAB_8001C854 (0x8001C854) e a releitura de +0xC apos o combo 0x21, escrita aqui como
//   recarga de iVar8; LAB_8001CD8C (0x8001CD8C) = labCd8c, LAB_8001CD94 (0x8001CD94) = labCd94 e
//   LAB_8001CD9C (0x8001CD9C) = labCd9c. LAB_8001CD58 (0x8001CD58) e a soma final de y dos deslocamentos
//   por modelo, escrita aqui como `y + t2*fator` em cada ramo. DAT_800B4340 (0x800B4340) e a base
//   +0x28 (piVar13[-2]) e DAT_800B4394 (0x800B4394) a base +0x7C do contador de combo em +0x7F; ambos
//   aparecem abaixo pelos deslocamentos piVar13 - 8 e att + 0x7F. 0x7A (122) e o passo em shorts da
//   mascara (&DAT_800b436a)[param_1 * 0x7a] = 0x800B436A + param_1*0xF4, usado aqui como att + 0x52.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001C35C)]
    public static int do_detect_sub(uint param_1, uint param_2)
    {
        int local_38 = 0;
        W32(param_2 + 0xCu, 0u);                 // C: param_2[3] = 0
        int iVar10 = S32(param_2);               // C: *param_2
        int iVar11 = S32(param_2 + 4u);          // C: param_2[1]
        int iVar16 = S32(param_2 + 8u);          // C: param_2[2]
        uint puVar12 = Enderecos.g_chars;        // C: &g_chars
        int iVar3 = unchecked((int)param_1) * 0xF4; // C: param_1 * 0xf4
        uint iVar4u = FUN_8001bbe8(param_2, unchecked((int)param_1));
        if (iVar4u == 0)
        {
            uint piVar13 = 0x800B4348u;                    // C: &DAT_800b4348
            uint piVar5 = 0x80094030u + param_1 * 4u;      // C: &DAT_80094030 + param_1
            uint att = Enderecos.g_chars + param_1 * 0xF4u; // C: slot do atacante (0x800B4318 + ...)
            uint uVar15 = 0;
            do
            {
                if (S32(0x80093D44u) != 0 || 1 < uVar15)
                {
                    if (uVar15 != param_1)
                    {
                        int modelo = S16(piVar13 + 4u); // C: piVar13[1] -> +0x34
                        if (modelo != -1 && S16(piVar13 + 0x12u) > 0 && // C: +0x42
                            modelo != 0x11 && modelo != 0x33 &&
                            S32(piVar13 - 4u) > -1 &&        // C: piVar13[-1] -> +0x2C
                            S16(piVar13 + 0x20u) == 0 &&     // C: piVar13[8] -> +0x50
                            ((S16(att + 0x52u) >> unchecked((int)(uVar15 & 0x1Fu))) & 1) == 0)
                        {
                            if (FUN_80048cfc(S32(piVar13 - 0x24u)) == 0) // C: piVar13[-9] -> +0xC
                            {
                                FUN_8001614c(iVar10 >> 0x10, iVar16 >> 0x10,
                                    S16(piVar13 - 6u), S16(piVar13 + 2u)); // +0x2A, +0x32
                                if (S32(0x800941A0u) <= S16(0x80094120u + unchecked((uint)(modelo * 2))))
                                {
                                    uint puVar14 = unchecked((uint)S32(0x800B3BE8u + unchecked((uint)(modelo * 4))));
                                    int angulo = FUN_8001614c(S16(piVar13 - 6u), S16(piVar13 + 2u),
                                        S16(att + 0x2Au), S16(att + 0x32u));
                                    ushort uVar7 = unchecked((ushort)((U16(piVar13 + 8u) << 5) - angulo + 0xC000));
                                    bool costas = unchecked((int)((uint)uVar7 << 16)) < 0;
                                    int iVar6 = uVar15 < 2 ? S32(piVar13 - 0x24u) : FUN_8004c9b0(unchecked((int)puVar12));
                                    if (unchecked((uint)(iVar6 - 0x93)) >= 2u && iVar6 != 0x9A && iVar6 != 0xBF)
                                    {
                                        W16(att + 0x52u, unchecked((ushort)(U16(att + 0x52u) | (1 << unchecked((int)(uVar15 & 0x1Fu))))));
                                        W8(piVar13 + 0x51u, unchecked((byte)param_1)); // C: +0x81
                                        if (iVar6 == 0x95 || iVar6 == 0x97)
                                        {
                                            FUN_8001697c(0x362, iVar10, iVar11, iVar16);
                                            local_38 = 0x10;
                                        }
                                        if (unchecked((uint)(iVar6 - 0xE6)) < 2u || iVar6 == 0xE8)
                                        {
                                            FUN_8001697c(0x362, iVar10, iVar11, iVar16);
                                            local_38 = 0x10;
                                        }
                                        if (S32(piVar13 - 0x24u) == 0x43 &&
                                            (iVar6 == 0xD0 || unchecked((uint)(iVar6 - 0xD1)) < 2u))
                                        {
                                            FUN_8001697c(0x362, iVar10, iVar11, iVar16);
                                            local_38 = 0x10;
                                        }
                                        if (iVar6 == 0x39 || unchecked((uint)(iVar6 - 0x3B)) < 2u)
                                        {
                                            FUN_8001697c(0x362, iVar10, iVar11, iVar16);
                                            local_38 = 0x10;
                                            if (iVar6 != 0x3B || S32(piVar13 - 0x2Cu) == -1) // C: piVar13[-0xb]
                                            {
                                                FUN_80019f00(puVar12, unchecked((int)puVar14), 0x3B);
                                            }
                                        }
                                        if (local_38 == 0)
                                        {
                                            char_hit_sfx(unchecked((int)uVar15));
                                            FUN_80017c78(unchecked((int)uVar15));
                                            int indice = unchecked(S32(piVar13 + 0x88u) * 8 + S32(piVar13 + 0x84u) + 1);
                                            W32(piVar13 + 0x80u, unchecked(U32(0x80093DD0u) + U8(unchecked((uint)indice))));
                                            FUN_8001697c(0x361, iVar10, iVar11, iVar16);
                                            int q = 0;
                                            do
                                            {
                                                FUN_8003124c(unchecked((int)uVar15), unchecked((uint)iVar10),
                                                    unchecked((uint)iVar11), unchecked((uint)iVar16), unchecked((short)angulo));
                                                q = q + 1;
                                            } while (q < 4);
                                            q = 0;
                                            do
                                            {
                                                FUN_80031164(unchecked((int)uVar15), unchecked((uint)iVar10),
                                                    unchecked((uint)iVar11), unchecked((uint)iVar16), unchecked((short)angulo));
                                                q = q + 1;
                                            } while (q < 0xC);
                                            FUN_8001f41c(param_1, uVar15, S32(att + 0xCu));
                                        }
                                        else
                                        {
                                            FUN_8001f230(unchecked((int)param_1), uVar15, local_38);
                                        }
                                        int iVar8 = S32(att + 0xCu);
                                        if (uVar15 >= 2 && iVar8 == 0x21)
                                        {
                                            int cVar1 = unchecked((sbyte)(S8(att + 0x7Fu) + 1));
                                            W8(att + 0x7Fu, unchecked((byte)cVar1));
                                            if (cVar1 == 2)
                                            {
                                                FUN_8001697c(0x35E, S32(piVar13 - 8u), unchecked((int)0xFF400000u),
                                                    S32(piVar13));
                                                W32(piVar5, unchecked(U32(piVar5) + 0x32u));
                                                refresh_score(param_1);
                                            }
                                            cVar1 = S8(att + 0x7Fu);
                                            if (cVar1 == 3)
                                            {
                                                FUN_8001697c(0x35F, S32(piVar13 - 8u), unchecked((int)0xFF400000u),
                                                    S32(piVar13));
                                                W32(piVar5, unchecked(U32(piVar5) + 100u));
                                                refresh_score(param_1);
                                                cVar1 = S8(att + 0x7Fu);
                                            }
                                            if (cVar1 == 4)
                                            {
                                                FUN_8001697c(0x360, S32(piVar13 - 8u), unchecked((int)0xFF400000u),
                                                    S32(piVar13));
                                                W32(piVar5, unchecked(U32(piVar5) + 0xFAu));
                                                refresh_score(param_1);
                                            }
                                            iVar8 = S32(att + 0xCu); // C: goto LAB_8001c854
                                        }
                                        if (iVar8 == 0x22)
                                        {
                                            int q = 0;
                                            do
                                            {
                                                FUN_8003124c(unchecked((int)uVar15), unchecked((uint)iVar10),
                                                    unchecked((uint)iVar11), unchecked((uint)iVar16), unchecked((short)angulo));
                                                FUN_80031164(unchecked((int)uVar15), unchecked((uint)iVar10),
                                                    unchecked((uint)iVar11), unchecked((uint)iVar16), unchecked((short)angulo));
                                                q = q + 1;
                                            } while (q < 0xC);
                                            W32(0x80094190u, 4u);
                                            W32(0x800941A8u, 8u);
                                            W16(piVar13 + 0x1Au, 0x7F);
                                            FUN_80056670(0x4E, 0xFF, 0x1600);
                                        }
                                        int uVar9c = 0;
                                        if (S16(piVar13 + 0x12u) < 1) // C: HP < 1
                                        {
                                            FUN_8001b8dc(unchecked((int)uVar15));
                                            if (iVar6 == 0xFD || iVar6 == 0x9C)
                                            {
                                                uVar9c = 0x9C;
                                            }
                                            else if (iVar6 == 0xFC || iVar6 == 0x9B)
                                            {
                                                uVar9c = 0x9B;
                                            }
                                            else if (costas)
                                            {
                                                uVar9c = 0x93;
                                            }
                                            else
                                            {
                                                uVar9c = 0x9A;
                                            }
                                            FUN_80019f00(puVar12, unchecked((int)puVar14), uVar9c);
                                            W16(piVar13 + 0x12u, 0);
                                            goto labCd94;
                                        }
                                        if (local_38 != 0) goto labCd9c;
                                        W16(att + 0x52u, unchecked((ushort)(U16(att + 0x52u) | (1 << unchecked((int)(uVar15 & 0x1Fu))))));
                                        if (iVar6 == 0xFD || iVar6 == 0x9C)
                                        {
                                            W16(piVar13 + 0x1Au, 0);
                                            uVar9c = 0x9C;
                                            goto labCd8c;
                                        }
                                        if (iVar6 == 0xFC || iVar6 == 0x9B)
                                        {
                                            W16(piVar13 + 0x1Au, 0);
                                            uVar9c = 0x9B;
                                            goto labCd8c;
                                        }
                                        if (unchecked((uint)(iVar6 - 0x8D)) < 2u)
                                        {
                                            W16(piVar13 + 0x1Au, 0);
                                            goto labCd94;
                                        }
                                        int h = S16(piVar13 + 0x1Au);
                                        bool frente = h < 0x31 && unchecked((uint)(S32(att + 0xCu) - 0x42)) >= 2u;
                                        if (frente)
                                        {
                                            if (S8(piVar13 + 0x48u) == -1 && S16(piVar13 + 0x12u) < 0x20 && 1 < h &&
                                                FUN_8001a068(unchecked((int)puVar14), 0xEA) != 0 &&
                                                FUN_8001a068(unchecked((int)puVar14), 0xEB) != 0)
                                            {
                                                FUN_80017e30(unchecked((int)uVar15));
                                                uVar9c = costas ? 0xEA : 0xEB;
                                                FUN_80019f00(puVar12, unchecked((int)puVar14), uVar9c);
                                                W32(0x800940A8u, unchecked(U32(0x80093DD0u) + 0x3Cu));
                                                goto labCd94;
                                            }
                                        }
                                        else if (S8(piVar13 + 0x48u) == -1)
                                        {
                                            FUN_80017e30(unchecked((int)uVar15));
                                            W16(piVar13 + 0x1Au, 0);
                                            uVar9c = costas ? 0x93 : 0x9A;
                                            goto labCd8c;
                                        }
                                        if (costas)
                                        {
                                            int ataque = S32(att + 0xCu);
                                            if (ataque == 0xB)
                                            {
                                                FUN_80019f00(puVar12, unchecked((int)puVar14), 0x8B);
                                                int t1 = S16(0x800802D0u + unchecked((uint)(S16(piVar13 + 8u) * 2)));
                                                int t2 = S16(0x800806D0u + unchecked((uint)(S16(piVar13 + 8u) * 2)));
                                                int x = S32(piVar13 - 8u);
                                                int y = S32(piVar13);
                                                if (puVar14 == 0x80082A08u || puVar14 == 0x80082E8Cu ||
                                                    puVar14 == 0x80083794u || puVar14 == 0x800849A4u)
                                                {
                                                    W32(piVar13 - 8u, unchecked((uint)(x + t1 * 0x18)));
                                                    W32(piVar13, unchecked((uint)(y - t2 * 0x18)));
                                                }
                                                else if (puVar14 == 0x80084520u)
                                                {
                                                    W32(piVar13 - 8u, unchecked((uint)(x + t1 * 0x40)));
                                                    W32(piVar13, unchecked((uint)(y - t2 * 0x40)));
                                                }
                                                else
                                                {
                                                    W32(piVar13 - 8u, unchecked((uint)(x - t1 * 0x40)));
                                                    W32(piVar13, unchecked((uint)(y + t2 * 0x40)));
                                                }
                                                goto labCd94;
                                            }
                                            if (ataque == 0xE)
                                            {
                                                uVar9c = 0x91;
                                            }
                                            else if (ataque == 0xF)
                                            {
                                                uVar9c = 0x92;
                                            }
                                            else if (ataque == 0x14)
                                            {
                                                uVar9c = 0x8F;
                                            }
                                            else if (ataque == 0x15)
                                            {
                                                uVar9c = 0x90;
                                            }
                                            else if (ataque == 0x28)
                                            {
                                                FUN_80019f00(puVar12, unchecked((int)puVar14), 0x8B);
                                                int t1 = S16(0x800802D0u + unchecked((uint)(S16(piVar13 + 8u) * 2)));
                                                int t2 = S16(0x800806D0u + unchecked((uint)(S16(piVar13 + 8u) * 2)));
                                                W32(piVar13 - 8u, unchecked((uint)(S32(piVar13 - 8u) - t1 * 0x70)));
                                                W32(piVar13, unchecked((uint)(S32(piVar13) + t2 * 0x70)));
                                                goto labCd94;
                                            }
                                            else
                                            {
                                                uVar9c = 0x85;
                                            }
                                        }
                                        else
                                        {
                                            uVar9c = 0x98;
                                        }
                                    labCd8c:
                                        FUN_80019f00(puVar12, unchecked((int)puVar14), uVar9c);
                                    labCd94:
                                        FUN_8001ce14(unchecked((int)uVar15));
                                    labCd9c:
                                        if (S32(0x80093D5Cu) > 1)
                                        {
                                            return 1;
                                        }
                                        FUN_8001b850(unchecked((int)param_1), unchecked((int)uVar15));
                                        return 1;
                                    }
                                }
                            }
                        }
                    }
                }
                uVar15 = uVar15 + 1;
                piVar13 = piVar13 + 0xF4u; // C: piVar13 + 0x3d (int*)
                puVar12 = puVar12 + 0xF4u; // C: puVar12 + 0x3d (undefined4*)
            } while (uVar15 < 8);
            return 0;
        }
        return unchecked((int)iVar4u);
    }
}
