// PS1 0x8001BFA0  FUN_8001bfa0
// Traduzido de: referencia/GAME/8001BFA0_FUN_8001bfa0.c
// Teste de golpe do jogador param_1 contra os slots: zera param_2[3], chama FUN_8001bbe8(param_2,
// param_1) e, se retornar 0, varre os 8 slots (base 0x800B4362 = g_chars + 0x4A, passo 0x7A shorts).
// Candidato: nao e o proprio atacante, modelo (+0x34) != -1 e != 0x11/0x33, +0x50 == 0,
// +0x2C + +0x10 > -0x1000001, FUN_80048cfc(+0xC) == 0, o cone FUN_8001614c(x>>16, z>>16, +0x2A,
// +0x32) e o alcance S16(0x80094120[modelo]) >= DAT_800941A0. Se o ataque (+0xC) nao esta na lista
// 0xFD/0x9C/0xFC/0x9B/0x93/0x9A/0xBF/0x95-0x96/0x94: som FUN_80056670(0x4C,0xFF,0x1800), sfx,
// FUN_80017c78, grava param_1 em +0x81, particula 0x361, 4 FUN_8003124c e 0xC FUN_80031164 com
// S16(+0x38)<<5, object_damage_player; com HP (+0x42) < 1 morre (FUN_8001b8dc, modelo+0x93,
// +0x42 = 0) e senao anima por FUN_80019f00 (0x85, ou 0x93/0xEA do modelo quando o ataque e 0x20A+,
// 0x2B7, 0x2C4/0x2C5, 0x2C6 ou 0x198, zerando +0x4A e +0x78). Termina em FUN_8001ce14; com
// 0x80093D5C > 1 retorna 1, senao chama FUN_8001b850(param_1, iVar2). Retorna 2 no inicio, 0 quando
// 0x80093D5C == 2 e iVar2 > 1 ou no fim da varredura, e 1 no acerto.
// Globais com os nomes do C: g_chars (0x800B4318), DAT_80093d5c (0x80093D5C), DAT_80094120
//   (0x80094120, tabela de alcance por modelo), DAT_800941a0 (0x800941A0), DAT_800b3be8
//   (0x800B3BE8, modelo por +0x34); campos do slot pela base 0x800B4362: +0x34 ([-0xb]), +0x50
//   ([3]), +0x2C (+[-0xf]), +0x10 (+[-0x1d]), +0xC (+[-0x1f]), +0x2A ([-0x10]), +0x32 ([-0xc]),
//   +0x38 ([-9]), +0x42 ([-4]), +0x78 (+0x17), +0x4A ([0]), +0x81 (+0x37 byte).
// Constantes: 0x7a, 0x3d, 0xf4, 8, 2, 1, 0x11, 0x33, 0x1000001, 0xfd, 0x9c, 0xfc, 0x9b, 0x93,
//   0x9a, 0xbf, 0x95, 0x94, 0x4c, 0xff, 0x1800, 0x361, 4, 0xc, 0x20a, 0x2b7, 0x2c4, 0x2c6, 0x198,
//   0x85, 0xea, 0xb, 0x3, 0xf, 0x1d, 0x1f, 0x10, 9, 0x17, 0x37, 0x2e, 0x20, 0x10 (deslocamentos de
//   bit >> 0x10).
// Chama: 8001614C, 8001697C, 80017C78, 80017E30, 80019F00, 8001A068, 8001B850, 8001B8DC,
//   8001BBE8, 8001CE14, 8001F468 (object_damage_player), 800293D8 (char_hit_sfx), 80031164,
//   8003124C, 80048CFC, 80056670.
// 5o argumento de FUN_8003124c/FUN_80031164: o C passa (int)sVar1 << 5, mas o parametro do destino e
// short, entao o valor chega truncado (16 bits baixos) — cast preservado abaixo.
// Rotulos: LAB_8001C2D0 (0x8001C2D0) e o ramo "uVar5 = modelo; uVar3 = 0x85" do C, escrito aqui
//   como o else final da cadeia de FUN_8001a068; LAB_8001C2DC (0x8001C2DC) e o rotulo lab1c2dc.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001BFA0)]
    public static uint FUN_8001bfa0(int param_1, uint param_2, int param_3)
    {
        int iVar12 = S32(param_2);          // C: *param_2
        int iVar6 = S32(param_2 + 4u);      // C: param_2[1]
        W32(param_2 + 0xCu, 0u);            // C: param_2[3] = 0
        int iVar11 = S32(param_2 + 8u);     // C: param_2[2]
        uint iVar2u = FUN_8001bbe8(param_2, param_1);
        uint uVar3 = 2;
        if (iVar2u == 0)
        {
            uint puVar9 = Enderecos.g_chars;
            uint puVar8 = 0x800B4362u;
            int iVar2 = 0;
            do
            {
                if (S32(0x80093D5Cu) == 2 && 1 < iVar2)
                {
                    return 0;
                }
                int iVar10 = S16(puVar8 - 0x16u); // C: puVar8[-0xb] -> +0x34
                if (iVar2 != param_1 && iVar10 != -1 && S16(puVar8 + 6u) == 0 &&
                    iVar10 != 0x11 && iVar10 != 0x33 &&
                    -0x1000001 < S32(puVar8 - 0x1Eu) + S32(puVar8 - 0x3Au))
                {
                    uint iVar4u = FUN_80048cfc(S32(puVar8 - 0x3Eu)); // C: +0xC
                    if (iVar4u == 0)
                    {
                        FUN_8001614c(iVar12 >> 0x10, iVar11 >> 0x10,
                            S16(puVar8 - 0x20u), S16(puVar8 - 0x18u));
                        if (S32(0x800941A0u) <= S16(0x80094120u + unchecked((uint)(iVar10 * 2))))
                        {
                            short sVar1 = S16(puVar8 - 0x12u); // C: puVar8[-9] -> +0x38
                            int iVar4 = S32(puVar8 - 0x3Eu);   // C: +0xC
                            if (iVar4 != 0xFD && iVar4 != 0x9C && iVar4 != 0xFC && iVar4 != 0x9B &&
                                iVar4 != 0x93 && iVar4 != 0x9A && iVar4 != 0xBF &&
                                unchecked((uint)(iVar4 - 0x95)) >= 2u && iVar4 != 0x94)
                            {
                                FUN_80056670(0x4C, 0xFF, 0x1800);
                                char_hit_sfx(iVar2);
                                FUN_80017c78(iVar2);
                                W8(puVar8 + 0x37u, unchecked((byte)param_1));
                                FUN_8001697c(0x361, iVar12, iVar6, iVar11);
                                int k = 0;
                                do
                                {
                                    FUN_8003124c(iVar2, unchecked((uint)iVar12), unchecked((uint)iVar6),
                                        unchecked((uint)iVar11), unchecked((short)(sVar1 << 5)));
                                    k = k + 1;
                                } while (k < 4);
                                k = 0;
                                do
                                {
                                    FUN_80031164(iVar2, unchecked((uint)iVar12), unchecked((uint)iVar6),
                                        unchecked((uint)iVar11), unchecked((short)(sVar1 << 5)));
                                    k = k + 1;
                                } while (k < 0xC);
                                object_damage_player(unchecked((uint)param_1), unchecked((uint)iVar2), param_3);
                                if (S16(puVar8 - 8u) < 1) // C: puVar8[-4] -> +0x42
                                {
                                    FUN_8001b8dc(iVar2);
                                    FUN_80019f00(puVar9, S32(0x800B3BE8u + unchecked((uint)(iVar10 * 4))), 0x93);
                                    FUN_8001ce14(iVar2);
                                    W16(puVar8 - 8u, 0);
                                    goto lab1c2dc;
                                }
                                int uVar5;
                                int uVar3b;
                                if (param_3 < 0x20A && param_3 != 0x2B7 &&
                                    unchecked((uint)(param_3 - 0x2C4)) >= 2u &&
                                    param_3 != 0x2C6 && param_3 != 0x198)
                                {
                                    uVar5 = S32(0x800B3BE8u + unchecked((uint)(iVar10 * 4)));
                                    uVar3b = 0x85;
                                }
                                else
                                {
                                    W8(puVar8 + 0x2Eu, 0xFF); // C: *(puVar8 + 0x17) -> +0x78
                                    W16(puVar8, 0);           // C: *puVar8 -> +0x4A
                                    FUN_80017e30(iVar2);
                                    int modelo = S32(0x800B3BE8u + unchecked((uint)(iVar10 * 4)));
                                    uVar5 = modelo;
                                    if (FUN_8001a068(modelo, 0x93) != 0)
                                    {
                                        uVar3b = 0x93;
                                    }
                                    else if (FUN_8001a068(modelo, 0xEA) != 0)
                                    {
                                        uVar3b = 0xEA;
                                    }
                                    else
                                    {
                                        uVar3b = 0x85;
                                    }
                                }
                                FUN_80019f00(puVar9, uVar5, uVar3b);
                            lab1c2dc:
                                FUN_8001ce14(iVar2);
                                if (1 < S32(0x80093D5Cu))
                                {
                                    return 1;
                                }
                                FUN_8001b850(param_1, iVar2);
                                return 1;
                            }
                        }
                    }
                }
                iVar2 = iVar2 + 1;
                puVar8 = puVar8 + 0xF4u;   // C: puVar8 + 0x7a (short*)
                puVar9 = puVar9 + 0xF4u;   // C: puVar9 + 0x3d (undefined4*)
            } while (iVar2 < 8);
            uVar3 = 0;
        }
        return uVar3;
    }
}
