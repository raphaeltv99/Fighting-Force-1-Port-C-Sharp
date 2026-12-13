using FF1.Runtime;

namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x80072480)]
    public static void VectorNormalS(uint param_1, uint param_2)
    {
        // 0x80072480: lw t0..t2 (componentes de 32 bits inteiras, sem cortar para 16 bits).
        Cpu.R[Cpu.T0] = Mem.U32(param_1);
        Cpu.R[Cpu.T1] = Mem.U32(unchecked(param_1 + 4));
        Cpu.R[Cpu.T2] = Mem.U32(unchecked(param_1 + 8));
        FUN_800724f0();
        // 0x800724E0..0x800724EC: sh t0..t2 (resultado já deslocado por FUN_800724f0).
        Mem.W16(param_2, unchecked((ushort)Cpu.R[Cpu.T0]));
        Mem.W16(unchecked(param_2 + 2), unchecked((ushort)Cpu.R[Cpu.T1]));
        Mem.W16(unchecked(param_2 + 4), unchecked((ushort)Cpu.R[Cpu.T2]));
    }
}
