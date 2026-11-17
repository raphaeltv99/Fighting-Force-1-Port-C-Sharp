// PS1 0x8003F088  FUN_8003f088
// Traduzido de: referencia/GAME/8003F088_FUN_8003f088.c
// Queda/aterrissagem de projétil ou destroço: com o short +0x1A ligado gira o angulo +0x10 pelo short +0x1C
// (acelerando de 0x19 em 0x19 ate 100), move em x (+0x04) pelo seno de 0x800802D0[indice/32] e em z (+0x0C)
// pelo seno defasado de 0x200, com altura +0x18 (dano/deformacao). Ao passar de -0x121FFFFF em z inicia a
// explosao: zera +0x18/+0x1A e 0x80093DD9, reseta o modelo (FUN_80010040/80011d20/800101cc/8001033c),
// avanca o angulo em 0x17C e repete 8 vezes dois estilhacos 0x367 por FUN_800614f4 (0xC80000 e 0xFF380000)
// e FUN_80031b20 com velocidade (-(rand&0x3F))<<16 e variacao rand&3. Termina sempre em FUN_80029afc.
// Globais com os nomes do C: DAT_800802d0, DAT_80093dd9, DAT_80093df4, DAT_80093df8, DAT_8009479c,
//   DAT_8009ec70, DAT_8009ec84 (registro+0x14), DAT_8009ec88 (passo 0x18), DAT_8009ec9c, DAT_8009eca0.
//   (&DAT_800802d0)[i] = short em 0x800802D0 + i*2 (lh); puVar5 + 10 (0xA shorts) = registro + 0x14.
// MIPS: o incremento do contador do laco de 8 fica no delay slot do jal 0x8001033c (0x8003F210) e o
//   limite do teste de queda e' 0xEDE00000 (slt), equivalente ao `iVar4 < -0x121fffff` do C.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003F088)]
    public static void FUN_8003f088(int param_1)
    {
        uint p = unchecked((uint)param_1);

        if (S16(p + 0x1Au) != 0)
        {
            W16(p + 0x10u, unchecked((ushort)(U16(p + 0x10u) + U16(p + 0x1Cu))));
            if (S16(p + 0x1Cu) < 100)
            {
                W16(p + 0x1Cu, unchecked((ushort)(S16(p + 0x1Cu) + 0x19)));
            }

            int senX = S16(0x800802D0u + (uint)((U16(p + 0x10u) >> 5) * 2));
            W32(p + 4u, unchecked((uint)(S32(p + 4u) + S16(p + 0x18u) * senX)));

            int idxZ = (unchecked((int)(U16(p + 0x10u) << 16)) >> 21) + 0x200;
            idxZ &= 0x7FF;
            int iVar4 = unchecked(S32(p + 0xCu) - S16(p + 0x18u) * S16(0x800802D0u + (uint)(idxZ * 2)));
            W32(p + 0xCu, unchecked((uint)iVar4));

            if (iVar4 < -0x121FFFFF)
            {
                short s = unchecked((short)(S16(p + 0x18u) - 5));
                W16(p + 0x18u, unchecked((ushort)s));
                if (s < 0)
                {
                    W16(p + 0x18u, 0);
                    W16(p + 0x1Au, 0);
                    W8(0x80093DD9u, 0);
                    FUN_80010040();
                    FUN_80011d20();
                    FUN_800101cc(0x8000);
                    FUN_8001033c(S16(p + 0x10u));
                    using (var q = new Quadro(0x30))
                    {
                        FUN_800614f4(0, 0, 0xFEBB0000u, q.Endereco + 0x20u);
                    }
                    FUN_80010028();
                }

                int i = 0;
                W16(p + 0x10u, unchecked((ushort)(U16(p + 0x10u) + 0x17Cu)));
                FUN_80010040();
                using (var q = new Quadro(0x30))
                {
                    do
                    {
                        FUN_80011d20();
                        FUN_800101cc(0x8000);
                        FUN_8001033c(S16(p + 0x10u));
                        FUN_800614f4(0xC80000u, 0, 0xFEBB0000u, q.Endereco + 0x20u);
                        uint uVar2 = rand();
                        uint uVar3 = rand();
                        FUN_80031b20(0x367,
                                     unchecked(S32(p + 4u) + (int)U32(q.Endereco + 0x20u)),
                                     unchecked(-(int)(uVar2 & 0x3Fu) * 0x10000),
                                     unchecked(S32(p + 0xCu) + (int)U32(q.Endereco + 0x28u)),
                                     unchecked((short)(uVar3 & 3u)), 0, 0);

                        FUN_80011d20();
                        FUN_800101cc(0x8000);
                        FUN_8001033c(S16(p + 0x10u));
                        FUN_800614f4(0xFF380000u, 0, 0xFEBB0000u, q.Endereco + 0x20u);
                        uVar2 = rand();
                        uVar3 = rand();
                        FUN_80031b20(0x367,
                                     unchecked(S32(p + 4u) + (int)U32(q.Endereco + 0x20u)),
                                     unchecked(-(int)(uVar2 & 0x3Fu) * 0x10000),
                                     unchecked(S32(p + 0xCu) + (int)U32(q.Endereco + 0x28u)),
                                     unchecked((short)(uVar3 & 3u)), 0, 0);
                        i++;
                    } while (i < 8);
                }
                FUN_80010028();
            }
            else if (S16(p + 0x18u) < 0x78)
            {
                W16(p + 0x18u, unchecked((ushort)(S16(p + 0x18u) + 4)));
            }

            W32(0x80093DF4u, unchecked((uint)S16(p + 6u)));
            W32(0x80093DF8u, unchecked((uint)S16(p + 0xEu)));
        }

        if (S16(p + 0x18u) != 0)
        {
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
            FUN_80029afc(puVar5, param_1);
        }
    }
}
