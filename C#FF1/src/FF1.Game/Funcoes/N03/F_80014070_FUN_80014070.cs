// PS1 0x80014070  FUN_80014070
// Traduzido de: referencia/GAME/80014070_FUN_80014070.c
// "BADBABE.ACH" (0x8008D6B0) na area 0x1D com 0x34.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80014070)]
    public static void FUN_80014070()
    {
        FUN_80060110(0x8008D6B0u, 0x1D, 0x34);
        return;
    }
}
