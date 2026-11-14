// PS1 0x8006E7C0  SetPolyG4
// Traduzido de: referencia/GAME/8006E7C0_SetPolyG4.c
namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x8006E7C0)]
    public static void SetPolyG4(uint param_1)
    {
        W8(param_1 + 3, 8);
        W8(param_1 + 7, 0x38);
        return;
    }
}
