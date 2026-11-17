// PS1 0x80013F74  FUN_80013f74
// Traduzido de: referencia/GAME/80013F74_FUN_80013f74.c
// "VAMP.ACH" (0x8008D660) na area 0xC com 0x2C.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80013F74)]
    public static void FUN_80013f74()
    {
        FUN_80060110(0x8008D660u, 0xC, 0x2C);
        return;
    }
}
