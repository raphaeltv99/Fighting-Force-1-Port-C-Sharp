// PS1 0x80013DF0  FUN_80013df0
// Traduzido de: referencia/GAME/80013DF0_FUN_80013df0.c
// "THUGAA.ACH" (0x8008D5E8) na area 0x15 com 0x2B.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80013DF0)]
    public static void FUN_80013df0()
    {
        FUN_80060110(0x8008D5E8u, 0x15, 0x2B);
        return;
    }
}
