// PS1 0x80013FA0  FUN_80013fa0
// Traduzido de: referencia/GAME/80013FA0_FUN_80013fa0.c
// "FATGUY.ACH" (0x8008D66C) na area 0xD com 0x2D e "FATGUY.ADT" (0x8008D678) no destino 0xD.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80013FA0)]
    public static void FUN_80013fa0()
    {
        FUN_80060110(0x8008D66Cu, 0xD, 0x2D);
        FUN_8001721c(0x8008D678u, 0xD);
        return;
    }
}
