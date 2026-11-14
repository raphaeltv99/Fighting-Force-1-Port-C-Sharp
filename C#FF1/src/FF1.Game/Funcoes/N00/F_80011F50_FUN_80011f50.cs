// PS1 0x80011F50  FUN_80011f50
// Traduzido de: referencia/GAME/80011F50_FUN_80011f50.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80011F50)]
    public static void FUN_80011f50(uint param_1, uint param_2, uint param_3)   // param_1, param_2: undefined4*
    {
        uint uVar1;

        param_3 = param_3 >> 1;
        do
        {
            uVar1 = U32(param_2);
            param_2 = param_2 + 1 * 4;
            W32(param_1, uVar1);
            param_3 = param_3 - 1;
            param_1 = param_1 + 1 * 4;
        } while (param_3 != 0);
        return;
    }
}
