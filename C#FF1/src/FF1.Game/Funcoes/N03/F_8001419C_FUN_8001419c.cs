// PS1 0x8001419C  FUN_8001419c
// Traduzido de: referencia/GAME/8001419C_FUN_8001419c.c
// "WETS.ACH" (0x8008D714) na area 0x26 com 0x3B.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001419C)]
    public static void FUN_8001419c()
    {
        FUN_80060110(0x8008D714u, 0x26, 0x3B);
        return;
    }
}
