// PS1 0x8006E3E0  SetDefDispEnv
// Traduzido de: referencia/GAME/8006E3E0_SetDefDispEnv.c
namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x8006E3E0)]
    public static void SetDefDispEnv(uint param_1, ushort param_2, ushort param_3, ushort param_4, ushort param_5)
    {
        W16(param_1, param_2);
        W16(param_1 + 2, param_3);
        W16(param_1 + 4, param_4);
        W16(param_1 + 8, 0);
        W16(param_1 + 10, 0);
        W16(param_1 + 12, 0);
        W16(param_1 + 14, 0);
        W8(param_1 + 0x11, 0);
        W16(param_1 + 16, 0);
        W8(param_1 + 0x13, 0);
        W16(param_1 + 18, 0);
        W16(param_1 + 6, param_5);
        return;
    }
}
