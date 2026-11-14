// PS1 0x800104A0  FUN_800104a0
// Traduzido de: referencia/GAME/800104A0_FUN_800104a0.c
// No assembly calcula o índice a partir de -param_1 e cai dentro de 0x800104B4; o C repete o corpo.
// Larguras das escritas no scratchpad (0x1F8003E0..) conferidas no assembly (sw = 4 bytes, sh = 2 bytes).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800104A0)]
    public static void FUN_800104a0(int param_1)
    {
        uint puVar1;   // uint*
        uint uVar2;
        int iVar3;
        uint uVar4;
        int iVar5;
        uint uVar6;
        int iVar7;

        puVar1 = U32(0x8008D494);
        uVar2 = (uint)-param_1 >> 2 & 0x3FFC;
        if (uVar2 != 0)
        {
            uVar2 = U32(0x80087640 + uVar2);                               // *(uint *)(&DAT_80087640 + uVar2)
            W16(0x1F8003E6, (ushort)(short)uVar2);                         // (sh)
            W16(0x1F8003E2, (ushort)(-S16(0x1F8003E6)));                   // _DAT_1f8003e2 = -_DAT_1f8003e6 (sh)
            W32(0x1F8003E8, uVar2 >> 0x10);                                // (sw)
            W16(0x1F8003E0, (ushort)(uVar2 >> 0x10));                      // (undefined2) (sh)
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
            uVar2 = getCopReg(2, 0x4800);
            iVar3 = (int)getCopReg(2, 0x5000);
            uVar4 = getCopReg(2, 0x5800);
            setCopReg(2, 0, CONCAT22(U16(0x1F8003E0), U16(0x1F8003E2)));
            setCopReg(2, 0x800, 0);
            copFunction(2, 0x486012);
            iVar5 = (int)getCopReg(2, 0x4800);
            uVar6 = getCopReg(2, 0x5000);
            iVar7 = (int)getCopReg(2, 0x5800);
            setCopReg(2, 0, 0);
            setCopReg(2, 0x800, 0x1000);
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
