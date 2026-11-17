// PS1 0x8002976C  FUN_8002976c
// Traduzido de: referencia/GAME/8002976C_FUN_8002976c.c
// Som conforme o tipo em 0x800B434C do personagem param_1: 0 e resto -> 0x26; 1/0xC/0x1D/0x1E/0x26 -> 0x3E;
// 2/0x20/0x31/0xE -> 0x4F; 3 -> 0x62; 0x30 -> 0xBD. Tom = 0x1800 - rand&0xFF.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002976C)]
    public static void FUN_8002976c(int param_1)
    {
        short sVar1 = S16(0x800B434Cu + (uint)param_1 * 0x7A * 2);
        int uVar3;
        if (sVar1 == 0)
        {
            uVar3 = 0x26;
        }
        else if (sVar1 == 1)
        {
            uVar3 = 0x3E;
        }
        else if (sVar1 == 2)
        {
            // LAB_8002981c
            uVar3 = 0x4F;
        }
        else if (sVar1 == 3)
        {
            uVar3 = 0x62;
        }
        else if (sVar1 == 0x30)
        {
            uVar3 = 0xBD;
        }
        else if (sVar1 == 0xC || sVar1 == 0x1D || sVar1 == 0x1E || sVar1 == 0x26)
        {
            uVar3 = 0x3E;
        }
        else if (sVar1 == 0x20 || sVar1 == 0x31 || sVar1 == 0xE)
        {
            uVar3 = 0x4F;
        }
        else
        {
            uVar3 = 0x26;
        }
        uint uVar2 = (uint)rand();
        // LAB_80029820
        FUN_80056670(uVar3, 0xFF, unchecked(0x1800 - (int)(uVar2 & 0xFFu)));
    }
}
