// PS1 0x80029944  FUN_80029944
// Traduzido de: referencia/GAME/80029944_FUN_80029944.c
// Som conforme o tipo em 0x800B434C do personagem param_1: 0 e resto -> 0x33; 1/0xC/0x30/0x1D/0x1E/0x26 -> 0x42;
// 2/0x31 -> 0x51; 3 -> 0x66; 0x20 -> 0xA4; 0xE -> 0x51 com tom 0x1700. Tom = base - rand&0xFF.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80029944)]
    public static void FUN_80029944(int param_1)
    {
        short sVar1 = S16(0x800B434Cu + (uint)param_1 * 0x7A * 2);
        int iVar4 = 0x1800;
        int uVar3;
        if (sVar1 == 0)
        {
            uVar3 = 0x33;
        }
        else if (sVar1 == 1)
        {
            // LAB_800299cc
            uVar3 = 0x42;
        }
        else if (sVar1 == 2)
        {
            uVar3 = 0x51;
        }
        else if (sVar1 == 3)
        {
            uVar3 = 0x66;
        }
        else if (sVar1 == 0xC || sVar1 == 0x30 || sVar1 == 0x1D || sVar1 == 0x1E || sVar1 == 0x26)
        {
            uVar3 = 0x42;
        }
        else if (sVar1 == 0x20)
        {
            uVar3 = 0xA4;
        }
        else if (sVar1 == 0x31)
        {
            uVar3 = 0x51;
        }
        else if (sVar1 == 0xE)
        {
            uVar3 = 0x51;
            iVar4 = 0x1700;
        }
        else
        {
            uVar3 = 0x33;
        }
        uint uVar2 = (uint)rand();
        // LAB_80029a0c
        FUN_80056670(uVar3, 0xFF, unchecked(iVar4 - (int)(uVar2 & 0xFFu)));
    }
}
