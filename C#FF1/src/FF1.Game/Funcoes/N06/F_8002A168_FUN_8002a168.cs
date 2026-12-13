// PS1 0x8002A168  FUN_8002a168
// Traduzido de: referencia/GAME/8002A168_FUN_8002a168.c
// Fisica de queda/pulo/decolagem do personagem/baddie param_1 (offsets do objeto):
//   +0x04 x, +0x06 short (angulo), +0x08 velocidade vertical, +0x0A short (estado), +0x0C z,
//   +0x0E short (angulo 2), +0x10 short angulo (0x4000 = neutro), +0x12 short lateral,
//   +0x14 short inclinacao, +0x1C short (modo), +0x1E short (som).
// Tabela de entrada: 0x8009EC70, 6 shorts por registro (0x18 bytes); o inteiro em +0x14 e' o
// ponteiro do objeto e o short em +0x0C (puVar5[6]) e' o estado da entrada.
// Gravidade/linearizacao: 0x8008E510 (velocidade) e 0x8008E514 (suavizacao do angulo 0x4000).
// Seno/cosseno: tabelas de 0x800802D0 e 0x800806D0; queda no nivel 0x12 com timer 0x80093DF0,
// alvo 0x80093DEC/0x80093DEE e tela 0x80093E00; 0x80094198 e 0x800941A0 (gravidade).
// Globais com os nomes do C: DAT_8009ec70, DAT_8009ec84 (registro+0x14), DAT_8009ec88 (passo 0x18),
//   DAT_8009ec94 (registro+0xC), DAT_8009ec9c (registro+0x14 do 2o), DAT_8009479c (contagem),
//   DAT_80093d58 (= Enderecos.g_level), DAT_80093d60, DAT_80093dd9, DAT_80093dec, DAT_80093dee,
//   DAT_80093df0, DAT_80093df4, DAT_80093df8, DAT_80093dfc, DAT_80093e00,
//   DAT_800940ac (ponteiro), DAT_80094198, DAT_800941a0, DAT_8008e510, DAT_8008e514,
//   DAT_800802d0, DAT_800806d0.
// MIPS: no ramo de queda o indice da tabela de seno usa s3 (uVar8) e nao o uVar3 do C (0x8002A440
// "srl a0, v0, 1"); o store final usa `sh` dos registradores completos (truncamento de 16 bits).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002A168)]
    public static void FUN_8002a168(int param_1)
    {
        using var quadro = new Quadro(0x18); // C: local_48 (sp+0x10) e local_44[9] (sp+0x14)
        uint p = unchecked((uint)param_1);
        uint puVar5 = 0x8009EC70u;
        int iVar4 = 0;
        int limite = S32(0x8009479Cu);
        if (0 < limite)
        {
            do
            {
                if (S32(puVar5 + 0x14u) == param_1) break;
                iVar4++;
                puVar5 += 0x18u;
            } while (iVar4 < limite);
        }

        uint uVar1 = U16(p + 0x10);
        uint uVar7 = uVar1;
        uint uVar8 = U16(p + 0x12);
        uint uVar9 = U16(p + 0x14);

        if (S32(Enderecos.g_level) == 0xF && S32(0x80093D60u) == 2 && S32(0x80093DFCu) == 1)
        {
            FUN_800292a4(unchecked((int)U32(0x800940ACu)));
            W32(U32(0x800940ACu), 0x37u);
        }

        if (S16(p + 0x1E) == 0)
        {
            uint som = FUN_80056670(0xF3, 0, 0x1800);
            W16(p + 0x1E, unchecked((ushort)(som + 1u)));
        }
        else
        {
            FUN_80046884(unchecked((int)(p + 4u)), quadro.Endereco + 0x10u, quadro.Endereco + 0x14u);
            int local48 = unchecked((int)FUN_80042820(unchecked((int)U32(quadro.Endereco + 0x10u)), 0x40));
            W32(quadro.Endereco + 0x10u, unchecked((uint)local48));
            FUN_800568c8(unchecked((uint)(S16(p + 0x1E) - 1)), local48,
                         unchecked((int)U32(quadro.Endereco + 0x14u)));
        }

        if (S16(p + 0x1C) != 0 || S32(0x80093DF0u) != 0)
        {
            uint uVar3 = unchecked((uint)(unchecked((int)(uVar8 << 16)) >> 24));
            if (uVar3 == 0xFFFFFFFFu)
            {
                uVar3 = 0;
            }

            if (S32(p + 8u) < -0xBFFFFF) // C: < -0xbfffff; MIPS: slt 0xFF400000 < v1
            {
                W16(puVar5 + 0xCu, 0);
            }
            else
            {
                W16(puVar5 + 0xCu, 3);
                FUN_80029afc(puVar5, param_1);
            }

            iVar4 = FUN_8001614c(S16(p + 6u), S16(p + 0xE),
                                 S16(0x80093DECu), S16(0x80093DEEu));

            if (S32(0x800941A0u) < 0x900 && (uVar3 & 0xFFFFu) == 0)
            {
                uVar3 = ((uVar7 - 0x3801u) & 0xFFFFu) < 0xFFFu ? 0u : 0xFE800000u;
            }
            else
            {
                uVar3 = 0xFD000000u;
            }

            int v8 = S32(p + 8u);
            int d510 = S32(0x8008E510u);
            d510 = unchecked(d510 + (unchecked((int)(uVar3 - (uint)v8 - (uint)d510)) >> 4));
            W32(0x8008E510u, unchecked((uint)d510));

            int iVar2 = unchecked(((d510 + 0x10) >> 5) + v8);
            W32(p + 8u, unchecked((uint)iVar2));

            short sVar6;
            if (iVar2 < -0x27FFFFF)
            {
                int iv = unchecked(iVar4 - (int)uVar7);
                sVar6 = unchecked((short)iv);
                int iv2 = unchecked(iv * 0x10000);
                if ((iv2 >> 16) > 0x2000)
                {
                    sVar6 = 0x2000;
                    iv2 = 0x20000000;
                }
                if ((iv2 >> 16) < -0x2000)
                {
                    sVar6 = -0x2000;
                }
                int queda = unchecked((int)uVar9 - ((unchecked((short)uVar9) + sVar6) >> 4));
                uVar9 = unchecked((uint)(ushort)queda);
                uVar7 = unchecked(uVar7 - (uint)(unchecked(queda * 0x10000) >> 20));
                sVar6 = unchecked((short)uVar7); // C: sVar6 = (short)uVar7; MIPS grava s2 em +0x10

                int g = unchecked(S32(0x800941A0u) - 0x800);
                if (0x800 < g)
                {
                    g = 0x800;
                }
                uint novo8u = unchecked(uVar8 + (uint)((g - unchecked((short)uVar8)) >> 5));
                uVar8 = novo8u & 0xFFFFu;
                int sen = unchecked((int)((uint)U16(0x800802D0u + ((uVar8 >> 1) & 0xFFEu)) << 16)) >> 24;
                uint idx7 = (uVar7 >> 4) & 0xFFEu;
                W32(p + 4u, unchecked((uint)(sen * S16(0x800802D0u + idx7) + S32(p + 4u))));
                W32(p + 0xC, unchecked((uint)(S32(p + 0xC) - sen * S16(0x800806D0u + idx7))));
            }
            else
            {
                if (S32(0x800941A0u) < 0x900 && ((uVar7 - 0x3801u) & 0xFFFFu) < 0xFFFu)
                {
                    if (S16(p + 0xA) == -1)
                    {
                        W32(0x80094198u, 0u);
                        W16(p + 0x1C, 0);
                        if (S32(Enderecos.g_level) != 0x12 || S32(p + 4u) > -0x19000000)
                        {
                            W8(0x80093DD9u, 0);
                        }
                        int df0 = S32(0x80093DF0u);
                        if (0 < df0)
                        {
                            int novo = unchecked(df0 - 1);
                            W32(0x80093DF0u, unchecked((uint)novo));
                            if (novo == 0 && S32(Enderecos.g_level) == 0x12)
                            {
                                W16(0x80093DECu, unchecked((ushort)-0x1F38));
                                W16(0x80093DEEu, 0x640u);
                                W8(0x80093E00u, 0);
                                W16(p + 0x1C, 1);
                            }
                        }
                    }
                }
                else
                {
                    uVar9 = unchecked((uVar9 - (uint)(unchecked((short)uVar9) >> 4))) & 0xFFFFu;
                    uVar8 = unchecked((uVar8 - (uint)(unchecked((short)uVar8) >> 4))) & 0xFFFFu;
                }

                int e514 = unchecked(S16(0x8008E514u)
                    + ((unchecked(0x4000 - unchecked((short)uVar1)) - S16(0x8008E514u)) >> 4));
                W16(0x8008E514u, unchecked((ushort)e514));
                sVar6 = unchecked((short)unchecked(uVar1 + (uint)((unchecked((short)e514) + 0x10) >> 5)));
            }

            W32(0x80093DF4u, unchecked((uint)S16(p + 6u)));
            W32(0x80093DF8u, unchecked((uint)S16(p + 0xE)));
            W16(p + 0x10, unchecked((ushort)sVar6));
            W16(p + 0x12, unchecked((ushort)uVar8));
            W16(p + 0x14, unchecked((ushort)uVar9));
        }
    }
}
