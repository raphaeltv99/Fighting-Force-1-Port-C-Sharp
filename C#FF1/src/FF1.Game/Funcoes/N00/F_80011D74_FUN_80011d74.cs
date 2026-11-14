// PS1 0x80011D74  FUN_80011d74
// Traduzido de: referencia/GAME/80011D74_FUN_80011d74.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80011D74)]
    public static void FUN_80011d74(uint param_1, int param_2)   // param_1: int*
    {
        W32(param_1, S32(param_1) + param_2);
        return;
    }
}
