// PS1 0x8004F468  FUN_8004f468
// Traduzido de: referencia/GAME/8004F468_FUN_8004f468.c
// Toca o som 3 com volume 0xFF e tom 0x1F00.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004F468)]
    public static void FUN_8004f468()
    {
        FUN_80056670(3, 0xFF, 0x1F00);
        return;
    }
}
