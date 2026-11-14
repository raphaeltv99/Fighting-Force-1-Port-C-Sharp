// PS1 0x800104B4  FUN_800104b4
// Traduzido de: referencia/GAME/800104B4_FUN_800104b4.c
// Larguras das escritas no scratchpad (0x1F8003E0..) conferidas no assembly (sw = 4 bytes, sh = 2 bytes).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800104B4)]
    public static void FUN_800104b4(int param_1)
    {
        uint puVar1;   // uint*
        int iVar2;
        uint uVar3;
        int iVar4;
        uint uVar5;
        int iVar6;
        uint uVar7;

        puVar1 = U32(0x8008D494);
        uVar7 = U32(0x80087640 + (uint)param_1);                       // *(uint *)(&DAT_80087640 + param_1)
        W16(0x1F8003E6, (ushort)(short)uVar7);                         // (sh)
        W16(0x1F8003E2, (ushort)(-S16(0x1F8003E6)));                   // _DAT_1f8003e2 = -_DAT_1f8003e6 (sh)
        W32(0x1F8003E8, uVar7 >> 0x10);                                // (sw)
        W16(0x1F8003E0, (ushort)(uVar7 >> 0x10));                      // (undefined2) (sh)
        // C: _DAT_1f8003e4 = 0; o assembly (0x800104EC) usa sh: 2 bytes. Com 4 bytes apagaria o +0x6.
        W16(0x1F8003E4, 0);
        W32(0x1F8003EC, 0);                                            // (sw)
        W32(0x1F8003F0, 0x1000);                                       // (sw)
        setCopControlWord(2, 0, U32(U32(0x8008D494)));
        setCopControlWord(2, 0x800, U32(U32(0x8008D494) + 1 * 4));
        setCopControlWord(2, 0x1000, U32(U32(0x8008D494) + 2 * 4));
        setCopControlWord(2, 0x1800, U32(U32(0x8008D494) + 3 * 4));
        setCopControlWord(2, 0x2000, U32(U32(0x8008D494) + 4 * 4));
        setCopReg(2, 0, CONCAT22(U16(0x1F8003E6), U16(0x1F8003E0)));
        setCopReg(2, 0x800, 0);
        copFunction(2, 0x486012);
        uVar7 = getCopReg(2, 0x4800);
        iVar2 = (int)getCopReg(2, 0x5000);
        uVar3 = getCopReg(2, 0x5800);
        setCopReg(2, 0, CONCAT22(U16(0x1F8003E0), U16(0x1F8003E2)));
        setCopReg(2, 0x800, 0);
        copFunction(2, 0x486012);
        iVar4 = (int)getCopReg(2, 0x4800);
        uVar5 = getCopReg(2, 0x5000);
        iVar6 = (int)getCopReg(2, 0x5800);
        setCopReg(2, 0, 0);
        setCopReg(2, 0x800, 0x1000);
        copFunction(2, 0x486012);
        W32(U32(0x8008D494), (uint)(iVar4 << 0x10) | uVar7 & 0xFFFF);  // *DAT_8008d494
        W32(puVar1 + 3 * 4, (uint)(iVar6 << 0x10) | uVar3 & 0xFFFF);   // puVar1[3]
        uVar7 = getCopReg(2, 0x4800);
        iVar4 = (int)getCopReg(2, 0x5000);
        W32(puVar1 + 1 * 4, uVar7 & 0xFFFF | (uint)(iVar2 << 0x10));
        W32(puVar1 + 2 * 4, (uint)(iVar4 << 0x10) | uVar5 & 0xFFFF);
        uVar7 = getCopReg(2, 0xB);
        W32(puVar1 + 4 * 4, uVar7);
        return;
    }
}
