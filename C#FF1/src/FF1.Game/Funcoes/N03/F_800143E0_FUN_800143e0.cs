// PS1 0x800143E0  FUN_800143e0
// Traduzido de: referencia/GAME/800143E0_FUN_800143e0.c
// "CRYO.ACH" (0x8008D7FC) na area 0x35 com 0x44.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800143E0)]
    public static void FUN_800143e0()
    {
        FUN_80060110(0x8008D7FCu, 0x35, 0x44);
        return;
    }
}
