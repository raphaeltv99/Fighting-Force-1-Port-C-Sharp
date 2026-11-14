using FF1.Runtime;

namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x800724F0)]
    public static void FUN_800724f0()
    {
        uint in_t0 = Cpu.R[Cpu.T0];
        uint in_t1 = Cpu.R[Cpu.T1];
        uint in_t2 = Cpu.R[Cpu.T2];
        Ghidra.setCopReg(2, 0x4800, in_t0);
        Ghidra.setCopReg(2, 0x5000, in_t1);
        Ghidra.setCopReg(2, 0x5800, in_t2);
        Ghidra.copFunction(2, 0xA00428);
        int iVar2 = unchecked((int)Ghidra.getCopReg(2, 0xC800));
        int iVar4 = unchecked((int)Ghidra.getCopReg(2, 0xD000));
        int iVar5 = unchecked((int)Ghidra.getCopReg(2, 0xD800));
        iVar5 = unchecked(iVar2 + iVar4 + iVar5);
        Ghidra.setCopReg(2, 0xF000, iVar5);
        uint uVar1 = Ghidra.getCopReg(2, 0xF800);
        uint uVar3 = unchecked((uVar1 & 0xFFFFFFFEu) - 0x18u);
        if (unchecked((int)uVar3) < 0)
        {
            uint quantidade = unchecked(0x18u - (uVar1 & 0xFFFFFFFEu)) & 0x1Fu;
            iVar5 >>= (int)quantidade;
        }
        else
        {
            iVar5 <<= (int)(uVar3 & 0x1Fu);
        }

        uint indice = unchecked((uint)(iVar5 - 0x40) * 2u);
        uint enderecoTabela = unchecked(0x800874B4u + indice);
        Ghidra.setCopReg(2, 0x4000, (int)Mem.S16(enderecoTabela));
        Ghidra.setCopReg(2, 0x4800, in_t0);
        Ghidra.setCopReg(2, 0x5000, in_t1);
        Ghidra.setCopReg(2, 0x5800, in_t2);
        Ghidra.copFunction(2, 0x190003D);
        Ghidra.getCopReg(2, 0xC800);
        Ghidra.getCopReg(2, 0xD000);
        Ghidra.getCopReg(2, 0xD800);
    }
}
