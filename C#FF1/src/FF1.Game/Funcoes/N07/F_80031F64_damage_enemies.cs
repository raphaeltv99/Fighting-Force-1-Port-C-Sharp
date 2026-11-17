// PS1 0x80031F64  damage_enemies
// Traduzido de: referencia/GAME/80031F64_damage_enemies.c
// Golpe de area (arma local_3) contra os 8 slots (puVar7 = g_chars + i*0x3D words). Candidato: S16(param_3
// + 0x1C) != i, +0x50 == 0, modelo +0x34 != -1/0x11/0x33, posicao (+0x28, +0x30) diferente de
// (param_1, param_2), ataque +0xC != 0xCD/0xCB e HP +0x42 > 0. Alcance FUN_800163f4(param_1>>16,
// param_2>>16, +0x2A, +0x32) < iVar6 (0x200; 0x100 para arma 0x203 ou 0x23E): aplica o dano
// (FUN_8001f230 com -0xA0 para 0x23C, -0x78 para 0x23E, senao object_damage_player), FUN_8001b850; com
// arma em 499..503 e ataque != 0x93: angulo +0x38 = (U16(param_3+0x10) >> 5) ^ 0x400, FX 0x361, 4x
// FUN_8003124c e 0xCx FUN_80031164 com S16(param_3+0x10), sfx e animacao (F9 + rand&1 se +0x4A < 0x31
// e HP > 0, senao 0xFB), FUN_8001ce14 e retorna. Fora de 499..503: angulo +0x38 =
// FUN_8001627c(param_1>>16, param_2>>16, +0x2A, +0x32) ^ 0x400, FUN_80017e30, animacao 0x93,
// FUN_8001ce14 e continua a varredura. Sem acerto, so segue.
// Globais com os nomes do C: DAT_800b3be8 (0x800B3BE8, modelo por S16(+0x34)), g_chars (0x800B4318),
//   DAT_800b4324 (0x800B4324, +0xC), DAT_800b4340 (0x800B4340, +0x28), DAT_800b4342 (0x800B4342,
//   +0x2A), DAT_800b4348 (0x800B4348, +0x30), DAT_800b434a (0x800B434A, +0x32), DAT_800b434c
//   (0x800B434C, +0x34), DAT_800b4350 (0x800B4350, +0x38), DAT_800b435a (0x800B435A, +0x42),
//   DAT_800b4362 (0x800B4362, +0x4A), DAT_800b4368 (0x800B4368, +0x50). O cabecalho do .c ainda lista
//   DAT_800b4418 (0x800B4418), DAT_800b4434 (0x800B4434), DAT_800b443c (0x800B443C), DAT_800b4440
//   (0x800B4440), DAT_800b444e (0x800B444E) e DAT_800b445c (0x800B445C), que nao aparecem no corpo
//   decompilado (so os campos de g_chars acima).
// Constantes: 0x3d, 0x14, 0xd, 0x11, 0x33, 0xcd, 0xcb, 0x42, 0x200, 0x203, 0x100, 0x23e, 0x23c,
//   0xffffff60, 0xffffff88, 499, 5, 0x93, 0x361, 4, 0xc, 0x4a, 0x31, 0xf9, 0xfb, 0x400, 0x2a,
//   0x32, 0x1c, 0x10, 0x8, 0x2c, 0x30, 0x28, e os indices do C puVar7[3] (0x3), puVar7[10] (0xa) e
//   puVar7 + 0xe (0xe), que dao +0xC, +0x28 e +0x38 neste porte.
// Chama: 8001627C, 800163F4, 8001697C, 80017E30, 80019F00, 8001B850, 8001CE14, 8001F230, 8001F468
//   (object_damage_player), 800293D8 (char_hit_sfx), 80031164, 8003124C, 8006D348 (rand).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80031F64)]
    public static void damage_enemies(int param_1, int param_2, uint param_3)
    {
        int iVar9 = S32(param_3 + 8u);   // C: param_3[2]
        int iVar8 = 0;
        uint puVar7 = Enderecos.g_chars;
        do
        {
            if (S16(param_3 + 0x1Cu) != iVar8 && S16(puVar7 + 0x50u) == 0)
            {
                int sVar1 = S16(puVar7 + 0x34u);
                if (sVar1 != -1 && sVar1 != 0x11 && sVar1 != 0x33 &&
                    (S32(puVar7 + 0x28u) != param_1 || S32(puVar7 + 0x30u) != param_2) &&
                    S32(puVar7 + 0xCu) != 0xCD && S32(puVar7 + 0xCu) != 0xCB &&
                    0 < S16(puVar7 + 0x42u))
                {
                    int arma = S32(param_3);
                    int iVar6 = 0x200;
                    if (arma == 0x203)
                    {
                        iVar6 = 0x100;
                        arma = S32(param_3);
                    }
                    if (arma == 0x23E)
                    {
                        iVar6 = 0x100;
                    }
                    int iVar4 = FUN_800163f4(param_1 >> 0x10, param_2 >> 0x10,
                        S16(puVar7 + 0x2Au), S16(puVar7 + 0x32u));
                    if (iVar4 < iVar6)
                    {
                        int id = S32(param_3);
                        if (id == 0x23C)
                        {
                            FUN_8001f230(S16(param_3 + 0x1Cu), unchecked((uint)iVar8), unchecked((int)0xFFFFFF60u));
                        }
                        else if (id == 0x23E)
                        {
                            FUN_8001f230(S16(param_3 + 0x1Cu), unchecked((uint)iVar8), unchecked((int)0xFFFFFF88u));
                        }
                        else
                        {
                            object_damage_player(unchecked((uint)S16(param_3 + 0x1Cu)), unchecked((uint)iVar8), id);
                        }
                        FUN_8001b850(S16(param_3 + 0x1Cu), iVar8);
                        if (unchecked((uint)(S32(param_3) - 499)) < 5u)
                        {
                            if (S32(puVar7 + 0xCu) != 0x93)
                            {
                                W16(puVar7 + 0x38u, unchecked((ushort)((U16(param_3 + 0x10u) >> 5) ^ 0x400)));
                                FUN_8001697c(0x361, param_1, iVar9, param_2);
                                int q = 0;
                                do
                                {
                                    FUN_8003124c(iVar8, unchecked((uint)param_1), unchecked((uint)iVar9),
                                        unchecked((uint)param_2), S16(param_3 + 0x10u));
                                    q = q + 1;
                                } while (q < 4);
                                q = 0;
                                do
                                {
                                    FUN_80031164(iVar8, unchecked((uint)param_1), unchecked((uint)iVar9),
                                        unchecked((uint)param_2), S16(param_3 + 0x10u));
                                    q = q + 1;
                                } while (q < 0xC);
                                char_hit_sfx(iVar8);
                                int anim;
                                if (S16(puVar7 + 0x4Au) < 0x31 && 0 < S16(puVar7 + 0x42u))
                                {
                                    anim = unchecked((int)(rand() & 1u)) + 0xF9;
                                }
                                else
                                {
                                    anim = 0xFB;
                                }
                                FUN_80019f00(puVar7,
                                    S32(0x800B3BE8u + unchecked((uint)(S16(puVar7 + 0x34u) * 4))), anim);
                            }
                            FUN_8001ce14(iVar8);
                            return;
                        }
                        ushort uVar2 = unchecked((ushort)FUN_8001627c(param_1 >> 0x10, param_2 >> 0x10,
                            S16(puVar7 + 0x2Au), S16(puVar7 + 0x32u)));
                        W16(puVar7 + 0x38u, unchecked((ushort)(uVar2 ^ 0x400)));
                        FUN_80017e30(iVar8);
                        FUN_80019f00(puVar7,
                            S32(0x800B3BE8u + unchecked((uint)(S16(puVar7 + 0x34u) * 4))), 0x93);
                        FUN_8001ce14(iVar8);
                    }
                }
            }
            iVar8 = iVar8 + 1;
            puVar7 = puVar7 + 0xF4u; // C: puVar7 + 0x3d (undefined4*)
        } while (iVar8 < 8);
    }
}
