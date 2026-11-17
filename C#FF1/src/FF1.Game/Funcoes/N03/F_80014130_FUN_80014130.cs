// PS1 0x80014130  FUN_80014130
// Traduzido de: referencia/GAME/80014130_FUN_80014130.c
// "SOLDIER.ACH" (0x8008D6F0) na area 0x23 e "SOLDIER2.ACH" (0x8008D6FC) na area 0x24, ambas com 0x39.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80014130)]
    public static void FUN_80014130()
    {
        FUN_80060110(0x8008D6F0u, 0x23, 0x39);
        FUN_80060110(0x8008D6FCu, 0x24, 0x39);
        return;
    }
}
