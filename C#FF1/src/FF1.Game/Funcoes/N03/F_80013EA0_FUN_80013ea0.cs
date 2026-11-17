// PS1 0x80013EA0  FUN_80013ea0
// Traduzido de: referencia/GAME/80013EA0_FUN_80013ea0.c
// "AFROTG3.ACH" (0x8008D618) na area 0x19 com 0x2B.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80013EA0)]
    public static void FUN_80013ea0()
    {
        FUN_80060110(0x8008D618u, 0x19, 0x2B);
        return;
    }
}
