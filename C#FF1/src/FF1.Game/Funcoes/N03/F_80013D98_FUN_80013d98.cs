// PS1 0x80013D98  FUN_80013d98
// Traduzido de: referencia/GAME/80013D98_FUN_80013d98.c
// "THUG2.ACH" (0x8008D5D0) na area 0x13 com 0x2B.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80013D98)]
    public static void FUN_80013d98()
    {
        FUN_80060110(0x8008D5D0u, 0x13, 0x2B);
        return;
    }
}
