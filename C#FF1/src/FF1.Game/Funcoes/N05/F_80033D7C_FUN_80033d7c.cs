// PS1 0x80033D7C  FUN_80033d7c
// Traduzido de: referencia/GAME/80033D7C_FUN_80033d7c.c
// Estado 0 em +0x54 do slot: acao 0x241 via FUN_80031a28.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80033D7C)]
    public static void FUN_80033d7c(int param_1)
    {
        if (S16(0x800B436Cu + (uint)param_1 * 0xF4) == 0) // C: (&DAT_800b436c)[param_1 * 0x7a]
        {
            FUN_80031a28(param_1, 0x241u);
        }
    }
}
