// PS1 0x80029684  char_fall_sfx
// Traduzido de: referencia/GAME/80029684_char_fall_sfx.c
// Som de queda conforme o tipo em 0x800B434C do personagem param_1: 1/0xC/0x1D/0x1E/0x26/0x30 -> 0x44;
// 3 -> 0x65; 0x31 -> 0xA8; 0xE -> 0xD1; resto -> 0x32. Tom = 0x1800 - rand&0xFF.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80029684)]
    public static void char_fall_sfx(int param_1)
    {
        short sVar1 = S16(0x800B434Cu + (uint)param_1 * 0x7A * 2);
        int uVar3;
        if (sVar1 == 1)
        {
            // LAB_80029704
            uVar3 = 0x44;
        }
        else if (sVar1 == 3)
        {
            uVar3 = 0x65;
        }
        else if (sVar1 == 0xC || sVar1 == 0x30 || sVar1 == 0x1D || sVar1 == 0x1E || sVar1 == 0x26)
        {
            uVar3 = 0x44;
        }
        else if (sVar1 == 0x31)
        {
            uVar3 = 0xA8;
        }
        else if (sVar1 == 0xE)
        {
            uVar3 = 0xD1;
        }
        else
        {
            // cobre 0, 2, 0x20 e o resto
            uVar3 = 0x32;
        }
        uint uVar2 = (uint)rand();
        // LAB_80029738
        FUN_80056670(uVar3, 0xFF, unchecked(0x1800 - (int)(uVar2 & 0xFFu)));
    }
}
