// PS1 0x8006D348  rand
// Traduzido de: referencia/GAME/8006D348_rand.c
namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x8006D348)]
    public static uint rand()
    {
        uint DAT_80094e88 = U32(0x80094E88);
        DAT_80094e88 = unchecked(DAT_80094e88 * 0x41C64E6Du + 0x3039u);
        W32(0x80094E88, DAT_80094e88);
        return DAT_80094e88 >> 16 & 0x7FFF;
    }
}
