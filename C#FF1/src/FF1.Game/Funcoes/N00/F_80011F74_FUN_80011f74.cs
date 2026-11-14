// PS1 0x80011F74  FUN_80011f74
// Traduzido de: referencia/GAME/80011F74_FUN_80011f74.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80011F74)]
    public static void FUN_80011f74(uint param_1)   // param_1: undefined4*
    {
        uint puVar1;   // undefined4*
        uint uVar2;
        uint uVar3;
        uint uVar4;
        uint uVar5;
        uint uVar6;
        int iVar7;
        int iVar8;
        int iVar9;

        puVar1 = U32(0x8008D494);
        uVar2 = U32(param_1);
        uVar3 = U32(param_1 + 1 * 4);
        uVar4 = U32(param_1 + 2 * 4);
        uVar5 = U32(param_1 + 3 * 4);
        uVar6 = U32(param_1 + 4 * 4);
        iVar7 = S32(param_1 + 5 * 4);
        iVar8 = S32(param_1 + 6 * 4);
        iVar9 = S32(param_1 + 7 * 4);
        W32(U32(0x8008D494), uVar2);   // *DAT_8008d494
        W32(puVar1 + 1 * 4, uVar3);
        W32(puVar1 + 2 * 4, uVar4);
        W32(puVar1 + 3 * 4, uVar5);
        W32(puVar1 + 4 * 4, uVar6);
        W32(puVar1 + 5 * 4, iVar7);
        W32(puVar1 + 6 * 4, iVar8);
        W32(puVar1 + 7 * 4, iVar9);
        setCopControlWord(2, 0, uVar2);
        setCopControlWord(2, 0x800, uVar3);
        setCopControlWord(2, 0x1000, uVar4);
        setCopControlWord(2, 0x1800, uVar5);
        setCopControlWord(2, 0x2000, uVar6);
        setCopControlWord(2, 0x2800, iVar7 >> 0x10);
        setCopControlWord(2, 0x3000, iVar8 >> 0x10);
        setCopControlWord(2, 0x3800, iVar9 >> 0x10);
        return;
    }
}
