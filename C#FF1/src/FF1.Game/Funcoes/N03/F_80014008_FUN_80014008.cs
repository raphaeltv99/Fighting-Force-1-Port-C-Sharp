// PS1 0x80014008  FUN_80014008
// Traduzido de: referencia/GAME/80014008_FUN_80014008.c
// "SECURITY.ACH" (0x8008D690) na area 0x1B com 0x32.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80014008)]
    public static void FUN_80014008()
    {
        FUN_80060110(0x8008D690u, 0x1B, 0x32);
        return;
    }
}
