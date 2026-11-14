using FF1.Runtime;

namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x800726C4)]
    public static void RotTrans(uint param_1, uint param_2, uint param_3)
    {
        Ghidra.setCopReg(2, 0, Mem.U32(param_1));
        Ghidra.setCopReg(2, 0x800, Mem.U32(unchecked(param_1 + 4)));
        Ghidra.copFunction(2, 0x480012);
        Mem.W32(param_2, Ghidra.getCopReg(2, 0x19));
        Mem.W32(unchecked(param_2 + 4), Ghidra.getCopReg(2, 0x1A));
        Mem.W32(unchecked(param_2 + 8), Ghidra.getCopReg(2, 0x1B));
        Mem.W32(param_3, Ghidra.getCopControlWord(2, 0xF800));
    }
}
