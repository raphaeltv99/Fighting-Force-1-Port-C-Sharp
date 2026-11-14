// PS1 0x80011A04  FUN_80011a04
// Traduzido de: referencia/GAME/80011A04_FUN_80011a04.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80011A04)]
    public static void FUN_80011a04(uint param_1)   // param_1: int*
    {
        uint uVar1;
        int iVar2;
        uint piVar3;   // int*

        iVar2 = S32(param_1);
        uVar1 = U32((uint)(iVar2 + 4));   // lido antes do teste, como no C
        if (iVar2 != 0)
        {
            W32(param_1 + 7 * 4, uVar1 >> 0x10);
            piVar3 = (uint)(iVar2 + (int)(uVar1 & 0xFFFF));
            W32(param_1 + 4 * 4, S32(piVar3));
            W32(param_1 + 6 * 4, S32(piVar3 + 2 * 4));
        }
        return;
    }
}
