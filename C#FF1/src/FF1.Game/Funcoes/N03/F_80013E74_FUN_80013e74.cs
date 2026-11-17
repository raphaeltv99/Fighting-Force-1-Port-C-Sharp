// PS1 0x80013E74  FUN_80013e74
// Traduzido de: referencia/GAME/80013E74_FUN_80013e74.c
// "AFROTG2.ACH" (0x8008D60C) na area 0x18 com 0x2B.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80013E74)]
    public static void FUN_80013e74()
    {
        FUN_80060110(0x8008D60Cu, 0x18, 0x2B);
        return;
    }
}
