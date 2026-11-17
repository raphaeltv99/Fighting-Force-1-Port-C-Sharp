// PS1 0x8001409C  FUN_8001409c
// Traduzido de: referencia/GAME/8001409C_FUN_8001409c.c
// "FEMSOL.ACH" (0x8008D6BC) na area 0x1E com 0x35.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001409C)]
    public static void FUN_8001409c()
    {
        FUN_80060110(0x8008D6BCu, 0x1E, 0x35);
        return;
    }
}
