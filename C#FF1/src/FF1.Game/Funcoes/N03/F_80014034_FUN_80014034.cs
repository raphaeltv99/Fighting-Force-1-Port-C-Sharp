// PS1 0x80014034  FUN_80014034
// Traduzido de: referencia/GAME/80014034_FUN_80014034.c
// "DOG.ACH" (0x8008D6A0) na area 0x1C com 0x33 e "DOG.ADT" (0x8008D6A8) no destino 0x1C.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80014034)]
    public static void FUN_80014034()
    {
        FUN_80060110(0x8008D6A0u, 0x1C, 0x33);
        FUN_8001721c(0x8008D6A8u, 0x1C);
        return;
    }
}
