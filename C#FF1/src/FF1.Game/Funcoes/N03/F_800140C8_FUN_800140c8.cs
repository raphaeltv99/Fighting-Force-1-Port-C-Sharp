// PS1 0x800140C8  FUN_800140c8
// Traduzido de: referencia/GAME/800140C8_FUN_800140c8.c
// "BIGBLACK.ACH" (0x8008D6C8) na area 0x1F com 0x29.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800140C8)]
    public static void FUN_800140c8()
    {
        FUN_80060110(0x8008D6C8u, 0x1F, 0x29);
        return;
    }
}
