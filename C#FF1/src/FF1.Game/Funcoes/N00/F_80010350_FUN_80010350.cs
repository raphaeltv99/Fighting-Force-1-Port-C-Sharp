// PS1 0x80010350  FUN_80010350
// Traduzido de: referencia/GAME/80010350_FUN_80010350.c
// Larguras das escritas no scratchpad (0x1F8003E0..) conferidas no assembly (todas sw = 4 bytes).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80010350)]
    public static void FUN_80010350(int param_1)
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
        W32(0x1F8003EC, uVar7 & 0xFFFF);
        W32(0x1F8003E0, uVar7 >> 0x10);
        W32(0x1F8003E4, (0u - U32(0x1F8003EC)) & 0xFFFF);              // -_DAT_1f8003ec & 0xffff
        W32(0x1F8003E8, 0x1000);
        setCopControlWord(2, 0, U32(U32(0x8008D494)));
        setCopControlWord(2, 0x800, U32(U32(0x8008D494) + 1 * 4));
        setCopControlWord(2, 0x1000, U32(U32(0x8008D494) + 2 * 4));
        setCopControlWord(2, 0x1800, U32(U32(0x8008D494) + 3 * 4));
        setCopControlWord(2, 0x2000, U32(U32(0x8008D494) + 4 * 4));
        setCopReg(2, 0, uVar7 >> 0x10);
        setCopReg(2, 0x800, U32(0x1F8003EC));
        copFunction(2, 0x486012);
        uVar7 = getCopReg(2, 0x4800);
        iVar2 = (int)getCopReg(2, 0x5000);
        uVar3 = getCopReg(2, 0x5800);
        setCopReg(2, 0, 0x10000000);
        setCopReg(2, 0x800, 0);
        copFunction(2, 0x486012);
        iVar4 = (int)getCopReg(2, 0x4800);
        uVar5 = getCopReg(2, 0x5000);
        iVar6 = (int)getCopReg(2, 0x5800);
        setCopReg(2, 0, (0u - U32(0x1F8003EC)) & 0xFFFF);
        setCopReg(2, 0x800, U32(0x1F8003E0));
        copFunction(2, 0x486012);
        W32(0x1F8003F0, U32(0x1F8003E0));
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
