// PS1 0x800292F8  FUN_800292f8
// Traduzido de: referencia/GAME/800292F8_FUN_800292f8.c
// Toca a voz conforme o tipo em 0x800B434C do personagem param_1: 0->0x2F, 2/0x20->0x53, 3->0x67,
// 0x30->0xC3, 0x31->0xB0, 0xE->0x53 com tom 0x1700, 1/0xC/0x1D/0x1E/0x26->0x43 e o resto 0x2F.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800292F8)]
    public static void FUN_800292f8(int param_1)
    {
        short sVar1 = S16(0x800B434Cu + (uint)param_1 * 0x7A * 2);
        uint uVar3 = 0x1800;
        uint uVar2;
        if (sVar1 == 0)
        {
            uVar2 = 0x2F;
        }
        // LAB_800293c0: toca a voz escolhida
        else if (sVar1 == 1 || sVar1 == 0xC || sVar1 == 0x1D || sVar1 == 0x1E || sVar1 == 0x26)
        {
            uVar2 = 0x43;
        }
        // LAB_80029390: caso 2 e 0x20
        else if (sVar1 == 2 || sVar1 == 0x20)
        {
            uVar2 = 0x53;
        }
        else if (sVar1 == 3)
        {
            uVar2 = 0x67;
        }
        else if (sVar1 == 0x30)
        {
            uVar2 = 0xC3;
        }
        else if (sVar1 == 0x31)
        {
            uVar2 = 0xB0;
        }
        else if (sVar1 == 0xE)
        {
            uVar2 = 0x53;
            uVar3 = 0x1700;
        }
        else
        {
            uVar2 = 0x2F;
        }
        FUN_80056670((int)uVar2, 0xFF, (int)uVar3);
    }
}
