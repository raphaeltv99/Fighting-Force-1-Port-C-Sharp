// PS1 0x80014378  FUN_80014378
// Traduzido de: referencia/GAME/80014378_FUN_80014378.c
// "VULKAN.ACH" (0x8008D7D8) na area 0x32 com 0x42 e "VULKAN.ADT" (0x8008D7E4) no destino 0x32.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80014378)]
    public static void FUN_80014378()
    {
        FUN_80060110(0x8008D7D8u, 0x32, 0x42);
        FUN_8001721c(0x8008D7E4u, 0x32);
        return;
    }
}
