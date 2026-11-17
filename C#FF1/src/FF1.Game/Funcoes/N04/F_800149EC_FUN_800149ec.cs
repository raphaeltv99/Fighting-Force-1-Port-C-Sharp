// PS1 0x800149EC  FUN_800149ec
// Traduzido de: referencia/GAME/800149EC_FUN_800149ec.c
// Toca a voz 0x2E tres vezes com volumes decrescentes (0x1C00/0x1B00/0x1A00).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800149EC)]
    public static void FUN_800149ec()
    {
        FUN_80056670(0x2E, 0xFF, 0x1C00);
        FUN_80056670(0x2E, 0xFF, 0x1B00);
        FUN_80056670(0x2E, 0xFF, 0x1A00);
    }
}
