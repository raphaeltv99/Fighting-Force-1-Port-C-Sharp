// PS1 0x80013D40  FUN_80013d40
// Traduzido de: referencia/GAME/80013D40_FUN_80013d40.c
// "ORANGE.ACH" (0x8008D5B8) na area 0xB com 0x2A.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80013D40)]
    public static void FUN_80013d40()
    {
        FUN_80060110(0x8008D5B8u, 0xB, 0x2A);
        return;
    }
}
