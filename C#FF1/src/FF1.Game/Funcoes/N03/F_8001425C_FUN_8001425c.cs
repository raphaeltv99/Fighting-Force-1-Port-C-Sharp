// PS1 0x8001425C  FUN_8001425c
// Traduzido de: referencia/GAME/8001425C_FUN_8001425c.c
// "CASBIKER.ACH"/"CASBIKE2.ACH"/"CASBIKE3.ACH" (0x8008D75C/0x8008D76C/0x8008D77C)
// nas areas 0x2C..0x2E com 0x3E e "BIKE.ACH" (0x8008D78C) na area 0x33 com 0x46.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001425C)]
    public static void FUN_8001425c()
    {
        FUN_80060110(0x8008D75Cu, 0x2C, 0x3E);
        FUN_80060110(0x8008D76Cu, 0x2D, 0x3E);
        FUN_80060110(0x8008D77Cu, 0x2E, 0x3E);
        FUN_80060110(0x8008D78Cu, 0x33, 0x46);
        return;
    }
}
