// PS1 0x8006E748  SetPolyF3
// Traduzido de: referencia/GAME/8006E748_SetPolyF3.c
namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x8006E748)]
    public static void SetPolyF3(uint param_1)
    {
        W8(param_1 + 3, 4);
        W8(param_1 + 7, 0x20);
        return;
    }
}
