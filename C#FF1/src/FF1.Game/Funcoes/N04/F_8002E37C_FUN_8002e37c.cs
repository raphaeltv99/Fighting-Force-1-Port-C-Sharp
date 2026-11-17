// PS1 0x8002E37C  FUN_8002e37c
// Traduzido de: referencia/GAME/8002E37C_FUN_8002e37c.c
// Gira o objeto (0x16 soma 0x40; 0x12 subtrai) e, quando o angulo passa de -0x4000, dispara
// FUN_800292a4() na primeira vez, sobe o contador 0x1A (ate 2), toca 0x75, rearma 0x12 em 0xC000
// e inverte um quarto de 0x16. O C perde o a0 do chamador no desmonte: a callee recebe param_1.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002E37C)]
    public static void FUN_8002e37c(int param_1)
    {
        int iVar2 = U16((uint)(param_1 + 0x16)) + 0x40;
        W16((uint)(param_1 + 0x16), (short)iVar2);
        iVar2 = unchecked((int)U16((uint)(param_1 + 0x12)) - iVar2);
        W16((uint)(param_1 + 0x12), (short)iVar2);
        if ((iVar2 * 0x10000 >> 0x10) < -0x4000)
        {
            short sVar1 = S16((uint)(param_1 + 0x1A));
            if (sVar1 == 0)
            {
                FUN_800292a4(param_1);
                sVar1 = S16((uint)(param_1 + 0x1A));
            }
            if (sVar1 < 2)
            {
                W16((uint)(param_1 + 0x1A), unchecked((short)(sVar1 + 1)));
                W32(0x800941A8u, 6u);
                FUN_80056670(0x75, 0xFF, 0x1800);
            }
            W16((uint)(param_1 + 0x12), 0xC000);
            W16((uint)(param_1 + 0x16), unchecked((short)-(S16((uint)(param_1 + 0x16)) >> 2)));
        }
    }
}
