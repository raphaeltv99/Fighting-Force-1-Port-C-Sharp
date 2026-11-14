using FF1.Runtime;

namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x80072694)]
    public static void SetGeomOffset(int param_1, int param_2)
    {
        Ghidra.setCopControlWord(2, 0xC000, param_1 << 16);
        Ghidra.setCopControlWord(2, 0xC800, param_2 << 16);
    }
}
