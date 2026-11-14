// PS1 0x800101CC  FUN_800101cc
// Traduzido de: referencia/GAME/800101CC_FUN_800101cc.c
// No assembly calcula o índice a partir de -param_1 e cai dentro de 0x800101E0; o C repete o corpo.
// Larguras das escritas no scratchpad (0x1F8003E0..) conferidas no assembly (sw = 4 bytes, sh = 2 bytes).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800101CC)]
    public static void FUN_800101cc(int param_1)
    {
        uint puVar1;   // uint*
        uint uVar2;
        int iVar3;
        uint uVar4;
        int iVar5;
        uint uVar6;
        int iVar7;
        uint uVar8;

        puVar1 = U32(0x8008D494);
        uVar2 = (uint)-param_1 >> 2 & 0x3FFC;
        if (uVar2 != 0)
        {
            uVar8 = U32(0x80087640 + uVar2);                               // *(uint *)(&DAT_80087640 + uVar2)
            W16(0x1F8003EA, (ushort)(short)uVar8);                         // (sh)
            W32(0x1F8003F0, uVar8 >> 0x10);                                // (sw)
            W32(0x1F8003E0, 0x1000);                                       // (sw)
            W32(0x1F8003E4, 0);                                            // (sw)
            W16(0x1F8003E8, (ushort)(uVar8 >> 0x10));                      // (sh)
            W32(0x1F8003EC, (uint)(ushort)(-S16(0x1F8003EA)) << 0x10);     // (sh 0 em +0xC, sh -x em +0xE)
            setCopControlWord(2, 0, U32(U32(0x8008D494)));
            setCopControlWord(2, 0x800, U32(U32(0x8008D494) + 1 * 4));
            setCopControlWord(2, 0x1000, U32(U32(0x8008D494) + 2 * 4));
            setCopControlWord(2, 0x1800, U32(U32(0x8008D494) + 3 * 4));
            setCopControlWord(2, 0x2000, U32(U32(0x8008D494) + 4 * 4));
            setCopReg(2, 0, 0x1000);
            setCopReg(2, 0x800, U32(0x1F8003EC));
            copFunction(2, 0x486012);
            uVar2 = getCopReg(2, 0x4800);
            iVar3 = (int)getCopReg(2, 0x5000);
            uVar4 = getCopReg(2, 0x5800);
            setCopReg(2, 0, (uint)U16(0x1F8003E8) << 0x10);
            setCopReg(2, 0x800, (int)-S16(0x1F8003EA));
            copFunction(2, 0x486012);
            iVar5 = (int)getCopReg(2, 0x4800);
            uVar6 = getCopReg(2, 0x5000);
            iVar7 = (int)getCopReg(2, 0x5800);
            setCopReg(2, 0, uVar8 << 0x10);
            setCopReg(2, 0x800, U32(0x1F8003F0));
            copFunction(2, 0x486012);
            W32(U32(0x8008D494), (uint)(iVar5 << 0x10) | uVar2 & 0xFFFF);  // *DAT_8008d494
            W32(puVar1 + 3 * 4, (uint)(iVar7 << 0x10) | uVar4 & 0xFFFF);   // puVar1[3]
            uVar2 = getCopReg(2, 0x4800);
            iVar5 = (int)getCopReg(2, 0x5000);
            W32(puVar1 + 1 * 4, uVar2 & 0xFFFF | (uint)(iVar3 << 0x10));
            W32(puVar1 + 2 * 4, (uint)(iVar5 << 0x10) | uVar6 & 0xFFFF);
            uVar2 = getCopReg(2, 0xB);
            W32(puVar1 + 4 * 4, uVar2);
            return;
        }
        return;
    }
}
