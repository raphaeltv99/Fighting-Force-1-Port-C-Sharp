// PS1 0x8006E798  SetPolyF4
// Traduzido de: referencia/GAME/8006E798_SetPolyF4.c
namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x8006E798)]
    public static void SetPolyF4(uint param_1)
    {
        W8(param_1 + 3, 5);
        W8(param_1 + 7, 0x28);
        return;
    }
}
