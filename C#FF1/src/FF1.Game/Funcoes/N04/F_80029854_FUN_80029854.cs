// PS1 0x80029854  FUN_80029854
// Traduzido de: referencia/GAME/80029854_FUN_80029854.c
// Som conforme o tipo em 0x800B434C do personagem param_1: 0 e resto -> 0x27; 1/3/0xC/0x1D/0x1E/0x26 -> 0x3F;
// 2/0xE -> 0x50; 0x30 -> 0xC5; 0x20 -> 0xA5; 0x31 -> 0xAD. Tom = 0x1800 - rand&0xFF.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80029854)]
    public static void FUN_80029854(int param_1)
    {
        short sVar1 = S16(0x800B434Cu + (uint)param_1 * 0x7A * 2);
        int uVar3;
        if (sVar1 == 0)
        {
            uVar3 = 0x27;
        }
        else if (sVar1 == 1)
        {
            uVar3 = 0x3F;
        }
        else if (sVar1 == 2)
        {
            // LAB_8002990c
            uVar3 = 0x50;
        }
        else if (sVar1 == 3 || sVar1 == 0xC)
        {
            uVar3 = 0x3F;
        }
        else if (sVar1 == 0x30)
        {
            uVar3 = 0xC5;
        }
        else if (sVar1 == 0x1D || sVar1 == 0x1E || sVar1 == 0x26)
        {
            uVar3 = 0x3F;
        }
        else if (sVar1 == 0x20)
        {
            uVar3 = 0xA5;
        }
        else if (sVar1 == 0x31)
        {
            uVar3 = 0xAD;
        }
        else if (sVar1 == 0xE)
        {
            uVar3 = 0x50;
        }
        else
        {
            uVar3 = 0x27;
        }
        uint uVar2 = (uint)rand();
        // LAB_80029910
        FUN_80056670(uVar3, 0xFF, unchecked(0x1800 - (int)(uVar2 & 0xFFu)));
    }
}
