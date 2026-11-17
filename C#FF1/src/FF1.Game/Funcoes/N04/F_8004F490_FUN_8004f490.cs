// PS1 0x8004F490  FUN_8004f490
// Traduzido de: referencia/GAME/8004F490_FUN_8004f490.c
// Toca o som 4 com volume 0x7F e tom 0x1F00.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004F490)]
    public static void FUN_8004f490()
    {
        FUN_80056670(4, 0x7F, 0x1F00);
        return;
    }
}
