// PS1 0x8006E7D4  SetPolyGT4
// Traduzido de: referencia/GAME/8006E7D4_SetPolyGT4.c
namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x8006E7D4)]
    public static void SetPolyGT4(uint param_1)
    {
        W8(param_1 + 3, 0x0C);
        W8(param_1 + 7, 0x3C);
        return;
    }
}
