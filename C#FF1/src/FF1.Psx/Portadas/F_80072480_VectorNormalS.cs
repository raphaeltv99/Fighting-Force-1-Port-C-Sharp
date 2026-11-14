using FF1.Runtime;

namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x80072480)]
    public static void VectorNormalS(uint param_1, uint param_2)
    {
        ushort uVar1 = (ushort)Mem.U32(param_1);
        ushort uVar2 = (ushort)Mem.U32(unchecked(param_1 + 4));
        ushort uVar3 = (ushort)Mem.U32(unchecked(param_1 + 8));
        Cpu.R[Cpu.T0] = uVar1;
        Cpu.R[Cpu.T1] = uVar2;
        Cpu.R[Cpu.T2] = uVar3;
        FUN_800724f0();
        // A rotina MIPS grava MAC1–MAC3 escalados em oito bits no vetor de saída.
        Mem.W16(param_2, unchecked((ushort)((int)Gte.LerDado(25) >> 8)));
        Mem.W16(unchecked(param_2 + 2), unchecked((ushort)((int)Gte.LerDado(26) >> 8)));
        Mem.W16(unchecked(param_2 + 4), unchecked((ushort)((int)Gte.LerDado(27) >> 8)));
    }
}
