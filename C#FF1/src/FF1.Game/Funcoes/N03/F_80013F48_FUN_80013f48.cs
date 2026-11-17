// PS1 0x80013F48  FUN_80013f48
// Traduzido de: referencia/GAME/80013F48_FUN_80013f48.c
// "BADDIE2.MOD" (0x8008D654) na area 0xF com 0x2F (carregador de modelo, FUN_8005ff2c).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80013F48)]
    public static void FUN_80013f48()
    {
        FUN_8005ff2c(0x8008D654u, 0xF, 0x2F);
        return;
    }
}
