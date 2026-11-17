// PS1 0x800293D8  char_hit_sfx
// Traduzido de: referencia/GAME/800293D8_char_hit_sfx.c
// Som de impacto conforme o tipo em 0x800B434C do personagem param_1: 0->0x28; 1/0xC/0x1D/0x1E/0x26
// -> 0x40 + rand&1; 2/0x31->0x54; 3->99 + rand&1; 0x30->0xBE + rand&1; 0x20->0x9F; 0xE->0xD0;
// resto aleatorio em 9..11. Volume e tom variam com rand.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800293D8)]
    public static void char_hit_sfx(int param_1)
    {
        short sVar1 = S16(0x800B434Cu + (uint)param_1 * 0x7A * 2);
        int iVar4;
        if (sVar1 == 0)
        {
            iVar4 = 0x28;
        }
        // LAB_800294f0: toca o som sorteado
        else if (sVar1 == 1 || sVar1 == 0xC || sVar1 == 0x1D || sVar1 == 0x1E || sVar1 == 0x26)
        {
            iVar4 = (int)((uint)rand() & 1u) + 0x40;
        }
        // LAB_800294b0: caso 2 e 0x31
        else if (sVar1 == 2 || sVar1 == 0x31)
        {
            iVar4 = 0x54;
        }
        else if (sVar1 == 3)
        {
            iVar4 = (int)((uint)rand() & 1u) + 99;
        }
        else if (sVar1 == 0x30)
        {
            iVar4 = (int)((uint)rand() & 1u) + 0xBE;
        }
        else if (sVar1 == 0x20)
        {
            iVar4 = 0x9F;
        }
        else if (sVar1 == 0xE)
        {
            iVar4 = 0xD0;
        }
        else
        {
            iVar4 = (int)rand() % 3 + 9;
        }
        uint uVar2 = (uint)rand();
        uint uVar3 = (uint)rand();
        FUN_80056670(iVar4, unchecked((int)(0xFFu - (uVar2 & 0x3Fu))),
                     unchecked((int)((uVar3 & 0xFFu) + 0x1740u)));
    }
}
