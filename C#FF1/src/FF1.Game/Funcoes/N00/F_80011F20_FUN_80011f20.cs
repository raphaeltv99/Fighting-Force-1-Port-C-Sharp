// PS1 0x80011F20  FUN_80011f20
// Traduzido de: referencia/GAME/80011F20_FUN_80011f20.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80011F20)]
    public static uint FUN_80011f20(uint param_1)
    {
        return param_1 >> 0x18 | param_1 << 0x18 | param_1 >> 8 & 0xFF00 | (param_1 & 0xFF00) << 8;
    }
}
