using FF1.Runtime;

namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x800726B4)]
    public static void SetGeomScreen(uint param_1)
    {
        Ghidra.setCopControlWord(2, 0xD000, param_1);
    }
}
