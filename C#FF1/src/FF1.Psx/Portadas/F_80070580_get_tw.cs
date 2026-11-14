// PS1 0x80070580  get_tw
// Traduzido de: referencia/GAME/80070580_get_tw.c
namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x80070580)]
    public static uint get_tw(uint param_1)
    {
        uint uVar1;

        if (param_1 == 0)
        {
            uVar1 = 0;
        }
        else
        {
            uVar1 = ((uint)(U8(param_1 + 2) >> 3) << 15)
                | ((uint)(U8(param_1) >> 3) << 10)
                | 0xE2000000
                | ((uint)((-S16(param_1 + 6) & 0xFF) >> 3) << 5)
                | (uint)((-S16(param_1 + 4) & 0xFF) >> 3);
        }
        return uVar1;
    }
}
