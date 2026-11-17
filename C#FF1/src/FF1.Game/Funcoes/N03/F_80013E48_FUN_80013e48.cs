// PS1 0x80013E48  FUN_80013e48
// Traduzido de: referencia/GAME/80013E48_FUN_80013e48.c
// "AFROTG.ACH" (0x8008D600) na area 0x17 com 0x2B.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80013E48)]
    public static void FUN_80013e48()
    {
        FUN_80060110(0x8008D600u, 0x17, 0x2B);
        return;
    }
}
