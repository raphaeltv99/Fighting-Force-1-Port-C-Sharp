// PS1 0x8006E810  SetSprt
// Traduzido de: referencia/GAME/8006E810_SetSprt.c
namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x8006E810)]
    public static void SetSprt(uint param_1)
    {
        W8(param_1 + 3, 4);
        W8(param_1 + 7, 100);
        return;
    }
}
