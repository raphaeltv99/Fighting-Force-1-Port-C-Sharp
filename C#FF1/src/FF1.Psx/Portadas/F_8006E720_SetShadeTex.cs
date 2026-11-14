// PS1 0x8006E720  SetShadeTex
// Traduzido de: referencia/GAME/8006E720_SetShadeTex.c
namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x8006E720)]
    public static void SetShadeTex(uint param_1, int param_2)
    {
        byte bVar1;

        if (param_2 == 0)
            bVar1 = (byte)(U8(param_1 + 7) & 0xFE);
        else
            bVar1 = (byte)(U8(param_1 + 7) | 1);
        W8(param_1 + 7, bVar1);
        return;
    }
}
