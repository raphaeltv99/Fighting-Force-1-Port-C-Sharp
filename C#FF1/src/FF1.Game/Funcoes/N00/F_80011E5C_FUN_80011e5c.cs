// PS1 0x80011E5C  FUN_80011e5c
// Traduzido de: referencia/GAME/80011E5C_FUN_80011e5c.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80011E5C)]
    public static uint FUN_80011e5c()
    {
        int iVar1;
        int iVar2;
        uint uVar3;

        setCopControlWord(2, 0, U32(U32(0x8008D494)));
        setCopControlWord(2, 0x800, U32(U32(0x8008D494) + 1 * 4));
        setCopControlWord(2, 0x1000, U32(U32(0x8008D494) + 2 * 4));
        setCopControlWord(2, 0x1800, U32(U32(0x8008D494) + 3 * 4));
        setCopControlWord(2, 0x2000, U32(U32(0x8008D494) + 4 * 4));
        setCopControlWord(2, 0x2800, S32(U32(0x8008D494) + 5 * 4) >> 0x10);
        setCopControlWord(2, 0x3000, S32(U32(0x8008D494) + 6 * 4) >> 0x10);
        setCopControlWord(2, 0x3800, S32(U32(0x8008D494) + 7 * 4) >> 0x10);
        setCopReg(2, 0, 0);
        setCopReg(2, 0x800, 0);
        copFunction(2, 0x480012);
        iVar1 = (int)getCopReg(2, 0xC800);
        getCopReg(2, 0xD000);
        uVar3 = getCopReg(2, 0xD800);
        if (-1 < (int)(uVar3 - 0x50))
        {
            if (iVar1 < 1)
            {
                iVar1 = -iVar1;
            }
            iVar2 = (int)uVar3 >> 2;
            if (799 < uVar3)
            {
                iVar2 = (int)uVar3 >> 3;
            }
            if (-1 < (int)(uVar3 - (uint)(iVar1 + iVar2)))
            {
                return 1;
            }
        }
        return 0;
    }
}
