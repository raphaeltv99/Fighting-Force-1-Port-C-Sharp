// PS1 0x8006E4E4  GetClut
// Traduzido de: referencia/GAME/8006E4E4_GetClut.c
namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x8006E4E4)]
    public static uint GetClut(int param_1, uint param_2)
    {
        return ((param_2 & 0x3FF) << 6) | ((uint)param_1 >> 4 & 0x3F);
    }
}
