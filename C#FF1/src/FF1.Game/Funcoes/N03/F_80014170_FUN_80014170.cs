// PS1 0x80014170  FUN_80014170
// Traduzido de: referencia/GAME/80014170_FUN_80014170.c
// "SAS.ACH" (0x8008D70C) na area 0x25 com 0x3A.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80014170)]
    public static void FUN_80014170()
    {
        FUN_80060110(0x8008D70Cu, 0x25, 0x3A);
        return;
    }
}
