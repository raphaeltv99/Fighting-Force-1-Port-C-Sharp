// PS1 0x80033E38  FUN_80033e38
// Traduzido de: referencia/GAME/80033E38_FUN_80033e38.c
// Acao 0x242 no slot (mesmo corpo de FUN_80033e18).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80033E38)]
    public static void FUN_80033e38(int param_1)
    {
        FUN_80031a28(param_1, 0x242u);
    }
}
