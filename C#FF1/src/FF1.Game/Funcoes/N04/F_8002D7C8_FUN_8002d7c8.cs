// PS1 0x8002D7C8  FUN_8002d7c8
// Traduzido de: referencia/GAME/8002D7C8_FUN_8002d7c8.c
// Gira o objeto (0x16 soma 0x80; 0x12 subtrai) e, quando o angulo passa de -0x3C00, sobe o contador
// 0x1A (ate 4), toca 0x74 na primeira vez e solta 0x20 particulas 0x366 espalhadas em X/Z; depois
// rearma 0x12 em 0xC400 e inverte um quarto de 0x16. DAT_800941A8 recebe 6.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002D7C8)]
    public static void FUN_8002d7c8(int param_1)
    {
        int iVar2 = U16((uint)(param_1 + 0x16)) + 0x80;
        W16((uint)(param_1 + 0x16), (short)iVar2);
        iVar2 = unchecked((int)U16((uint)(param_1 + 0x12)) - iVar2);
        W16((uint)(param_1 + 0x12), (short)iVar2);
        if ((iVar2 * 0x10000 >> 0x10) < -0x3C00)
        {
            if (S16((uint)(param_1 + 0x1A)) < 4)
            {
                W16((uint)(param_1 + 0x1A), unchecked((short)(S16((uint)(param_1 + 0x1A)) + 1)));
                W32(0x800941A8u, 6u);
                if (S16((uint)(param_1 + 0x1A)) == 1)
                {
                    FUN_80056670(0x74, 0xFF, 0x1800);
                }
                int i = 0;
                do
                {
                    i = i + 1;
                    uint uVar1 = (uint)rand();
                    int iVar3 = (int)(uVar1 & 0x3FFu) - 0x200;
                    uVar1 = (uint)rand();
                    FUN_80031b20(0x366,
                                 unchecked((iVar3 + (iVar3 >> 3)) * 0x10000 + S32((uint)(param_1 + 4))),
                                 0,
                                 unchecked((int)((uVar1 & 0xFFu) + 0x140u) * 0x10000 + S32((uint)(param_1 + 0xC))),
                                 0, 0, 0);
                } while (i < 0x20);
            }
            W16((uint)(param_1 + 0x12), 0xC400);
            W16((uint)(param_1 + 0x16), unchecked((short)-(S16((uint)(param_1 + 0x16)) >> 2)));
        }
    }
}
