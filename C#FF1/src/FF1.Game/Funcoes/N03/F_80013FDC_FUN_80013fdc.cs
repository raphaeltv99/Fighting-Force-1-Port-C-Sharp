// PS1 0x80013FDC  FUN_80013fdc
// Traduzido de: referencia/GAME/80013FDC_FUN_80013fdc.c
// "MONKEY.ACH" (0x8008D684) na area 0x1A com 0x31.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80013FDC)]
    public static void FUN_80013fdc()
    {
        FUN_80060110(0x8008D684u, 0x1A, 0x31);
        return;
    }
}
