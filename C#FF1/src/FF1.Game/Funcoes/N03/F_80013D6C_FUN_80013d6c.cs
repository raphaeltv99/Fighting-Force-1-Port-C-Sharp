// PS1 0x80013D6C  FUN_80013d6c
// Traduzido de: referencia/GAME/80013D6C_FUN_80013d6c.c
// "THUG1.ACH" (0x8008D5C4) na area 0x12 com 0x2B.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80013D6C)]
    public static void FUN_80013d6c()
    {
        FUN_80060110(0x8008D5C4u, 0x12, 0x2B);
        return;
    }
}
