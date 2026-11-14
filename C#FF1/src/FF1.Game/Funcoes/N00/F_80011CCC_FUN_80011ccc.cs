// PS1 0x80011CCC  FUN_80011ccc
// Traduzido de: referencia/GAME/80011CCC_FUN_80011ccc.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80011CCC)]
    public static void FUN_80011ccc(int param_1, int param_2, int param_3)
    {
        param_1 = -param_1;
        param_2 = -param_2;
        param_3 = -param_3;
        if (-1 < param_1 + -0xFF)
        {
            param_1 = 0xFF;
        }
        if (-1 < param_2 + -0xFF)
        {
            param_2 = 0xFF;
        }
        if (-1 < param_3 + -0xFF)
        {
            param_3 = 0xFF;
        }
        W16(0x8001000C, (ushort)param_1 & 0xFF);   // sh (conferido no assembly)
        W16(0x8001000E, (ushort)param_2 & 0xFF);
        W16(0x80010010, (ushort)param_3 & 0xFF);
        return;
    }
}
