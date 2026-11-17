// PS1 0x800140F4  FUN_800140f4
// Traduzido de: referencia/GAME/800140F4_FUN_800140f4.c
// "DRIVER.ACH" (0x8008D6D8) na area 0x20 com 0x37 e "DRIVER.ADT" (0x8008D6E4) no destino 0x20.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800140F4)]
    public static void FUN_800140f4()
    {
        FUN_80060110(0x8008D6D8u, 0x20, 0x37);
        FUN_8001721c(0x8008D6E4u, 0x20);
        return;
    }
}
