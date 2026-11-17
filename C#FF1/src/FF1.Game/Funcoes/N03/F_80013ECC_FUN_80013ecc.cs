// PS1 0x80013ECC  FUN_80013ecc
// Traduzido de: referencia/GAME/80013ECC_FUN_80013ecc.c
// "XOM1.ACH" (0x8008D624) na area 0x21 e "XOM2.ACH" (0x8008D630) na area 0x22, ambas com 0x38.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80013ECC)]
    public static void FUN_80013ecc()
    {
        FUN_80060110(0x8008D624u, 0x21, 0x38);
        FUN_80060110(0x8008D630u, 0x22, 0x38);
        return;
    }
}
