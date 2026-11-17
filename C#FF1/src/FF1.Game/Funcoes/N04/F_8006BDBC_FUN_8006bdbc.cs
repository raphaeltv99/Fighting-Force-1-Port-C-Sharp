// PS1 0x8006BDBC  FUN_8006bdbc
// Traduzido de: referencia/GAME/8006BDBC_FUN_8006bdbc.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006BDBC)]
    public static void FUN_8006bdbc(uint param_1)
    {
        test_cards();
        FUN_8006b998();
        FUN_8006bd9c(param_1);
        return;
    }
}
