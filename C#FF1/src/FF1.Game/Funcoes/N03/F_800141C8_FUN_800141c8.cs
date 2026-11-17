// PS1 0x800141C8  FUN_800141c8
// Traduzido de: referencia/GAME/800141C8_FUN_800141c8.c
// "RADIO.ACH" (0x8008D720) na area 0x27 com 0x3C.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800141C8)]
    public static void FUN_800141c8()
    {
        FUN_80060110(0x8008D720u, 0x27, 0x3C);
        return;
    }
}
