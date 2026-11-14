// PS1 0x8006E6F8  SetSemiTrans
// Traduzido de: referencia/GAME/8006E6F8_SetSemiTrans.c
namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x8006E6F8)]
    public static void SetSemiTrans(uint param_1, int param_2)
    {
        byte bVar1;

        if (param_2 == 0)
            bVar1 = (byte)(U8(param_1 + 7) & 0xFD);
        else
            bVar1 = (byte)(U8(param_1 + 7) | 2);
        W8(param_1 + 7, bVar1);
        return;
    }
}
