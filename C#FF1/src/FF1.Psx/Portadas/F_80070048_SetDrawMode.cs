// PS1 0x80070048  SetDrawMode
// Traduzido de: referencia/GAME/80070048_SetDrawMode.c
namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x80070048)]
    public static void SetDrawMode(uint param_1, uint param_2, uint param_3, ushort param_4, uint param_5)
    {
        W8(param_1 + 3, 2);
        W32(param_1 + 4, get_mode((int)param_2, (int)param_3, param_4));
        W32(param_1 + 8, get_tw(param_5));
        return;
    }
}
