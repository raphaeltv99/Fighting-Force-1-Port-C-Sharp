// PS1 0x80033DC8  FUN_80033dc8
// Traduzido de: referencia/GAME/80033DC8_FUN_80033dc8.c
// Toca o som 0x1C (volume 0xFF) quando o contador 0x800B436C do personagem e zero.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80033DC8)]
    public static void FUN_80033dc8(int param_1)
    {
        if (S16(0x800B436Cu + (uint)(param_1 * 0x7A * 2)) == 0)
        {
            FUN_80056670(0x1C, 0xFF, 0x1800);
        }
        return;
    }
}
