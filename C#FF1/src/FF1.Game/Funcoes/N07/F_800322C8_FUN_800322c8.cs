// PS1 0x800322C8  FUN_800322c8
// Traduzido de: referencia/GAME/800322C8_FUN_800322c8.c
// Golpe de area com recuo (variante de damage_enemies sem o teste de posicao): varre os 8 slots
// (puVar6 = g_chars + i*0x3D words); candidato com +0x50 == 0, modelo +0x34 != -1/0x11/0x33, ataque
// +0xC != 0xCD/0xCB, HP +0x42 > 0 e FUN_800163f4(param_1>>16, param_2>>16, +0x2A, +0x32) < 0x40.
// FUN_80017c78(i); dano FUN_8001f230 com -0x3C para arma 499..503, -0x64 para 0x1F8/0x1F9/0x203, e
// object_damage_player nos demais; FUN_8001b850. Com arma em 499..503, 0x1F8/0x1F9 ou 0x203 e ataque
// != 0xFB: angulo +0x38 = (U16(param_3+0x10) >> 5) ^ 0x400, FX 0x361, 4x FUN_8003124c e 0xCx
// FUN_80031164 com S16(param_3+0x10), sfx, +0x4A += 0x20 (0x7F quando a arma e 0x1F8) e animacao
// 0xF9 + rand&1 (com +0x4A < 0x31 e HP > 0) ou, senao, FUN_80017e30 + 0xFB; FUN_8001ce14 e retorna.
// Fora dessas armas: angulo +0x38 = FUN_8001627c(...) ^ 0x400, FUN_80017e30, animacao 0x93,
// FUN_8001ce14 e segue a varredura.
// Globais com os nomes do C: DAT_800b3be8 (0x800B3BE8), g_chars (0x800B4318), DAT_800b4324
//   (0x800B4324, +0xC), DAT_800b4342 (0x800B4342, +0x2A), DAT_800b434a (0x800B434A, +0x32),
//   DAT_800b434c (0x800B434C, +0x34), DAT_800b4350 (0x800B4350, +0x38), DAT_800b435a (0x800B435A,
//   +0x42), DAT_800b4362 (0x800B4362, +0x4A), DAT_800b4368 (0x800B4368, +0x50). O cabecalho do .c
//   ainda lista DAT_800b4418 (0x800B4418), DAT_800b4436 (0x800B4436), DAT_800b4440 (0x800B4440),
//   DAT_800b444e (0x800B444E) e DAT_800b445c (0x800B445C), ausentes do corpo decompilado.
// Constantes: 0x3d, 0x14, 0xd, 0x11, 0x33, 0xcd, 0xcb, 0x42, 0x40, 499, 5, 0x1f8, 0x1f9, 0x203,
//   0xffffffc4, 0xffffff9c, 0xfb, 0x361, 4, 0xc, 0x2a, 0x32, 0x20, 0x4a, 0x31, 0x7f, 0xf9, 0x93,
//   0x400, 0x1c, 0x10, 0x8, 0x2c, 0x30, 0x28, e os indices 0xe (puVar6 + 0xe = +0x38) e 3
//   (puVar6[3] = +0xC).
// Chama: 8001627C, 800163F4, 8001697C, 80017C78, 80017E30, 80019F00, 8001B850, 8001CE14, 8001F230,
//   8001F468 (object_damage_player), 800293D8 (char_hit_sfx), 80031164, 8003124C, 8006D348 (rand).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800322C8)]
    public static void FUN_800322c8(int param_1, int param_2, uint param_3)
    {
        int iVar8 = S32(param_3 + 8u);   // C: param_3[2]
        int iVar7 = 0;
        uint puVar6 = Enderecos.g_chars;
        do
        {
            if (S16(puVar6 + 0x50u) == 0)
            {
                int sVar1 = S16(puVar6 + 0x34u);
                if (sVar1 != -1 && sVar1 != 0x11 && sVar1 != 0x33 &&
                    S32(puVar6 + 0xCu) != 0xCD && S32(puVar6 + 0xCu) != 0xCB &&
                    0 < S16(puVar6 + 0x42u) &&
                    FUN_800163f4(param_1 >> 0x10, param_2 >> 0x10,
                        S16(puVar6 + 0x2Au), S16(puVar6 + 0x32u)) < 0x40)
                {
                    FUN_80017c78(iVar7);
                    if (unchecked((uint)(S32(param_3) - 499)) < 5u)
                    {
                        FUN_8001f230(S16(param_3 + 0x1Cu), unchecked((uint)iVar7), unchecked((int)0xFFFFFFC4u));
                    }
                    else if (unchecked((uint)(S32(param_3) - 0x1F8u)) < 2u || S32(param_3) == 0x203)
                    {
                        FUN_8001f230(S16(param_3 + 0x1Cu), unchecked((uint)iVar7), unchecked((int)0xFFFFFF9Cu));
                    }
                    else
                    {
                        object_damage_player(unchecked((uint)S16(param_3 + 0x1Cu)), unchecked((uint)iVar7), S32(param_3));
                    }
                    FUN_8001b850(S16(param_3 + 0x1Cu), iVar7);
                    int id = S32(param_3);
                    if (unchecked((uint)(id - 499)) < 5u ||
                        unchecked((uint)(id - 0x1F8u)) < 2u || id == 0x203)
                    {
                        if (S32(puVar6 + 0xCu) != 0xFB)
                        {
                            W16(puVar6 + 0x38u, unchecked((ushort)((U16(param_3 + 0x10u) >> 5) ^ 0x400)));
                            FUN_8001697c(0x361, param_1, iVar8, param_2);
                            int q = 0;
                            do
                            {
                                FUN_8003124c(iVar7, unchecked((uint)param_1), unchecked((uint)iVar8),
                                    unchecked((uint)param_2), S16(param_3 + 0x10u));
                                q = q + 1;
                            } while (q < 4);
                            q = 0;
                            do
                            {
                                FUN_80031164(iVar7, unchecked((uint)param_1), unchecked((uint)iVar8),
                                    unchecked((uint)param_2), S16(param_3 + 0x10u));
                                q = q + 1;
                            } while (q < 0xC);
                            char_hit_sfx(iVar7);
                            W16(puVar6 + 0x4Au, unchecked((ushort)(U16(puVar6 + 0x4Au) + 0x20)));
                            if (S32(param_3) == 0x1F8)
                            {
                                W16(puVar6 + 0x4Au, 0x7F);
                            }
                            int anim;
                            if (S16(puVar6 + 0x4Au) < 0x31 && 0 < S16(puVar6 + 0x42u))
                            {
                                anim = unchecked((int)(rand() & 1u)) + 0xF9;
                            }
                            else
                            {
                                FUN_80017e30(iVar7);
                                anim = 0xFB;
                            }
                            FUN_80019f00(puVar6,
                                S32(0x800B3BE8u + unchecked((uint)(S16(puVar6 + 0x34u) * 4))), anim);
                        }
                        FUN_8001ce14(iVar7);
                        return;
                    }
                    ushort uVar2 = unchecked((ushort)FUN_8001627c(param_1 >> 0x10, param_2 >> 0x10,
                        S16(puVar6 + 0x2Au), S16(puVar6 + 0x32u)));
                    W16(puVar6 + 0x38u, unchecked((ushort)(uVar2 ^ 0x400)));
                    FUN_80017e30(iVar7);
                    FUN_80019f00(puVar6,
                        S32(0x800B3BE8u + unchecked((uint)(S16(puVar6 + 0x34u) * 4))), 0x93);
                    FUN_8001ce14(iVar7);
                }
            }
            iVar7 = iVar7 + 1;
            puVar6 = puVar6 + 0xF4u; // C: puVar6 + 0x3d (undefined4*)
        } while (iVar7 < 8);
    }
}
