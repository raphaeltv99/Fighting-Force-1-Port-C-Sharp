// PS1 0x80011E28  FUN_80011e28
// Traduzido de: referencia/GAME/80011E28_FUN_80011e28.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80011E28)]
    public static void FUN_80011e28(uint param_1, uint param_2, uint param_3)   // param_1, param_2: uint*
    {
        uint uVar1;

        uVar1 = U32(param_1);
        W32(param_1, param_2);
        W32(param_2, uVar1 | param_3);
        return;
    }
}
