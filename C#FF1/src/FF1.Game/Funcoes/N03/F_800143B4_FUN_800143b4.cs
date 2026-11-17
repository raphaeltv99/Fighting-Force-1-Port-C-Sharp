// PS1 0x800143B4  FUN_800143b4
// Traduzido de: referencia/GAME/800143B4_FUN_800143b4.c
// "TRAMP.ACH" (0x8008D7F0) na area 0x34 com 0x43.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800143B4)]
    public static void FUN_800143b4()
    {
        FUN_80060110(0x8008D7F0u, 0x34, 0x43);
        return;
    }
}
