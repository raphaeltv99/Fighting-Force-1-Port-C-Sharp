// PS1 0x800100C4  FUN_800100c4
// Traduzido de: referencia/GAME/800100C4_FUN_800100c4.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800100C4)]
    public static void FUN_800100c4(int param_1, int param_2, int param_3)
    {
        uint puVar1;   // undefined4*
        int iVar2;
        int iVar3;
        int iVar4;

        puVar1 = U32(0x8008D494);
        setCopControlWord(2, 0, U32(U32(0x8008D494)));
        setCopControlWord(2, 0x800, U32(U32(0x8008D494) + 1 * 4));
        setCopControlWord(2, 0x1000, U32(U32(0x8008D494) + 2 * 4));
        setCopControlWord(2, 0x1800, U32(U32(0x8008D494) + 3 * 4));
        setCopControlWord(2, 0x2000, U32(U32(0x8008D494) + 4 * 4));
        setCopControlWord(2, 0x2800, S32(U32(0x8008D494) + 5 * 4) >> 0x10);
        setCopControlWord(2, 0x3000, S32(U32(0x8008D494) + 6 * 4) >> 0x10);
        setCopControlWord(2, 0x3800, S32(U32(0x8008D494) + 7 * 4) >> 0x10);
        setCopReg(2, 0, (uint)((param_2 >> 0x10) << 0x10) | ((uint)(param_1 >> 0x10) & 0xFFFFu));
        setCopReg(2, 0x800, param_3 >> 0x10);
        copFunction(2, 0x480012);
        iVar2 = (int)getCopReg(2, 0xC800);
        iVar3 = (int)getCopReg(2, 0xD000);
        iVar4 = (int)getCopReg(2, 0xD800);
        W32(U32(0x8008D494) + 5 * 4, iVar2 << 0x10);   // DAT_8008d494[5]
        W32(puVar1 + 6 * 4, iVar3 << 0x10);            // puVar1[6]
        W32(puVar1 + 7 * 4, iVar4 << 0x10);
        return;
    }
}
