// PS1 0x80029A40  FUN_80029a40
// Traduzido de: referencia/GAME/80029A40_FUN_80029a40.c
// Som conforme o tipo em 0x800B434C do personagem param_1: 0x20 e 0x32 -> 0xA3; 0x30 -> 0xC2; 0x31 -> 0xAF;
// 0xE -> 0xCF com tom 0x1600; resto nao toca (som 0). Tom = base - rand&0xFF.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80029A40)]
    public static void FUN_80029a40(int param_1)
    {
        short sVar1 = S16(0x800B434Cu + (uint)param_1 * 0x7A * 2);
        int iVar4 = 0x1800;
        int iVar3;
        if (sVar1 == 0x20)
        {
            // LAB_80029ac0 por 0x20 e 0x32
            iVar3 = 0xA3;
        }
        else if (sVar1 == 0x30)
        {
            iVar3 = 0xC2;
        }
        else if (sVar1 == 0x31)
        {
            iVar3 = 0xAF;
        }
        else if (sVar1 == 0x32)
        {
            iVar3 = 0xA3;
        }
        else if (sVar1 == 0xE)
        {
            iVar3 = 0xCF;
            iVar4 = 0x1600;
        }
        else
        {
            iVar3 = 0;
        }
        // LAB_80029ac0
        if (iVar3 != 0)
        {
            uint uVar2 = (uint)rand();
            FUN_80056670(iVar3, 0xFF, unchecked(iVar4 - (int)(uVar2 & 0xFFu)));
        }
    }
}
