// PS1 0x80070344  get_mode
// Traduzido de: referencia/GAME/80070344_get_mode.c
namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x80070344)]
    public static uint get_mode(int param_1, int param_2, uint param_3)
    {
        uint uVar1;

        if (unchecked((uint)(GetGraphType() - 1)) < 2)
        {
            uVar1 = 0xE1000000;
            if (param_2 != 0)
                uVar1 = 0xE1000800;
            param_3 &= 0x27FF;
            if (param_1 != 0)
                param_3 |= 0x1000;
        }
        else
        {
            uVar1 = 0xE1000000;
            if (param_2 != 0)
                uVar1 = 0xE1000200;
            param_3 &= 0x9FF;
            if (param_1 != 0)
                param_3 |= 0x400;
        }
        return uVar1 | param_3;
    }
}
