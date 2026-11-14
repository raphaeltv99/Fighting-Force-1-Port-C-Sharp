// PS1 0x8006E91C  SetBlockFill
// Traduzido de: referencia/GAME/8006E91C_SetBlockFill.c
namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x8006E91C)]
    public static void SetBlockFill(uint param_1)
    {
        W8(param_1 + 3, 3);
        W8(param_1 + 7, 2);
        return;
    }
}
