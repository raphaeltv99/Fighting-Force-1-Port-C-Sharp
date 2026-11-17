// PS1 0x800229C0  FUN_800229c0
// Traduzido de: referencia/GAME/800229C0_FUN_800229c0.c
// Ao estourar (funcao chamada num estado que ja conta) avanca o estado, liga o som 0x71 e solta 0x20
// nuvens 0x367 espalhadas no eixo X: abaixo de 0xE1 usa param_1[3]/param_1[1], senao
// param_1[2]/param_1[0] (shorts) como limites do espalhamento em param_2[3].
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800229C0)]
    public static uint FUN_800229c0(uint param_1, uint param_2, uint param_3, uint param_4)
    {
        W32(param_2, S32(param_2) + 1);
        W16(param_1 + 6 * 2, 3);
        int iVar8 = 0;
        W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
        FUN_80056670(0x71, 0xFF, 0x1800);
        W32(0x80094190u, 4);
        do
        {
            int iVar7;
            int iVar3;
            if (S32(param_2) < 0xE1)
            {
                short sVar1 = S16(param_1 + 3 * 2);
                short sVar2 = S16(param_1 + 1 * 2);
                iVar7 = (int)rand();
                iVar3 = 0;
                iVar7 = ((int)sVar1 - (int)sVar2) * iVar7 * 2 + ((int)sVar1 - (int)sVar2) * -0x8000;
            }
            else
            {
                short sVar1 = S16(param_1 + 2 * 2);
                short sVar2 = S16(param_1);
                iVar3 = (int)rand();
                iVar7 = 0;
                iVar3 = ((int)sVar1 - (int)sVar2) * iVar3 * 2 + ((int)sVar1 - (int)sVar2) * -0x8000;
            }
            iVar8 = iVar8 + 1;
            uint uVar4 = (uint)rand();
            uint uVar5 = (uint)rand();
            uint uVar6 = (uint)rand();
            FUN_80031b20(0x367, unchecked(S32(param_2 + 4) + iVar3),
                         unchecked((int)(0u - ((uVar4 & 0xFFu) + (uVar5 & 0x3Fu)) * 0x10000u)),
                         unchecked(S32(param_2 + 0xC) + iVar7), unchecked((short)(uVar6 & 3u)), 0, 0);
        } while (iVar8 < 0x20);
        return 1;
    }
}
