// PS1 0x80011D50  FUN_80011d50
// Traduzido de: referencia/GAME/80011D50_FUN_80011d50.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80011D50)]
    public static void FUN_80011d50(uint param_1)   // param_1: undefined4*
    {
        uint puVar1;   // undefined4*
        uint puVar2;   // undefined4*

        puVar2 = param_1 + 0x7FF * 4;   // +0x7ff elementos de 4 bytes
        do
        {
            puVar1 = param_1 + 1 * 4;
            W32(param_1, puVar1);
            param_1 = param_1 + 1 * 4;
        } while (puVar2 != puVar1);
        W32(param_1, 0x10018);
        return;
    }
}
