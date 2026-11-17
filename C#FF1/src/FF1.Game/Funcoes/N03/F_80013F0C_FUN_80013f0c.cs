// PS1 0x80013F0C  FUN_80013f0c
// Traduzido de: referencia/GAME/80013F0C_FUN_80013f0c.c
// "ZENG.ACH" (0x8008D63C) na area 0xE com 0x2E e "ZENG.ADT" (0x8008D648) no destino 0xE.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80013F0C)]
    public static void FUN_80013f0c()
    {
        FUN_80060110(0x8008D63Cu, 0xE, 0x2E);
        FUN_8001721c(0x8008D648u, 0xE);
        return;
    }
}
