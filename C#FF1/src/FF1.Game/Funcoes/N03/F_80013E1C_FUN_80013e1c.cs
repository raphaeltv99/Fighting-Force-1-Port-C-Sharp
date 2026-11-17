// PS1 0x80013E1C  FUN_80013e1c
// Traduzido de: referencia/GAME/80013E1C_FUN_80013e1c.c
// "THUGBB.ACH" (0x8008D5F4) na area 0x16 com 0x2B.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80013E1C)]
    public static void FUN_80013e1c()
    {
        FUN_80060110(0x8008D5F4u, 0x16, 0x2B);
        return;
    }
}
