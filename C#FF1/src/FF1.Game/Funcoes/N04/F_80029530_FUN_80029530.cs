// PS1 0x80029530  FUN_80029530
// Traduzido de: referencia/GAME/80029530_FUN_80029530.c
// Som de morte conforme o tipo em 0x800B434C do personagem param_1. Ordem dos rand:
// primeiro o volume (0xC0 - rand&0x3F), depois possivelmente o som sorteado e por fim o tom.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80029530)]
    public static void FUN_80029530(int param_1)
    {
        short sVar1 = S16(0x800B434Cu + (uint)param_1 * 0x7A * 2);
        int iVar5 = 0x1740;
        uint uVar2 = (uint)rand();
        int iVar4 = 0xC0 - (int)(uVar2 & 0x3Fu);
        int iVar3;
        if (sVar1 == 0)
        {
            iVar3 = 0x2A;
        }
        else if (sVar1 == 1)
        {
            iVar3 = 0x45;
        }
        else if (sVar1 == 2)
        {
            iVar3 = 0x52;
        }
        else if (sVar1 == 3)
        {
            iVar3 = 0x68;
        }
        else if (sVar1 == 0x30)
        {
            iVar3 = 0xC1;
        }
        else if (sVar1 == 0xC || sVar1 == 0x1D || sVar1 == 0x1E || sVar1 == 0x26)
        {
            // cai no rotulo comum com o som 0xE
            iVar3 = 0xE;
        }
        else if (sVar1 == 0x31 || sVar1 == 0x32)
        {
            iVar3 = 0xAE;
            iVar4 = 0xFF;
        }
        else if (sVar1 == 0x20)
        {
            iVar3 = 0xA0;
            iVar4 = 0xFF;
        }
        else if (sVar1 == 0xE)
        {
            iVar3 = 0xAE;
            iVar4 = 0xFF;
            iVar5 = 0x1640;
        }
        else
        {
            uVar2 = (uint)rand();
            iVar3 = (int)(uVar2 & 1u) + 0xC;
        }
        // LAB_8002964c: cauda comum, sorteia o tom e toca
        uVar2 = (uint)rand();
        FUN_80056670(iVar3, iVar4, iVar5 + (int)(uVar2 & 0xFFu));
    }
}
