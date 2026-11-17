// PS1 0x80013DC4  FUN_80013dc4
// Traduzido de: referencia/GAME/80013DC4_FUN_80013dc4.c
// "THUG3.ACH" (0x8008D5DC) na area 0x14 com 0x2B.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80013DC4)]
    public static void FUN_80013dc4()
    {
        FUN_80060110(0x8008D5DCu, 0x14, 0x2B);
        return;
    }
}
