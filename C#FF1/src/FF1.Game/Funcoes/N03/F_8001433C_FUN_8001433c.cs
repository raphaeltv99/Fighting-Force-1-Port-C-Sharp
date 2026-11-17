// PS1 0x8001433C  FUN_8001433c
// Traduzido de: referencia/GAME/8001433C_FUN_8001433c.c
// "EXC.ACH" (0x8008D7C8) na area 0x31 com 0x41 e "EXC.ADT" (0x8008D7D0) no destino 0x31.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001433C)]
    public static void FUN_8001433c()
    {
        FUN_80060110(0x8008D7C8u, 0x31, 0x41);
        FUN_8001721c(0x8008D7D0u, 0x31);
        return;
    }
}
