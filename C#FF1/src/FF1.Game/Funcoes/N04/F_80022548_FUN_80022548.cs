// PS1 0x80022548  FUN_80022548
// Traduzido de: referencia/GAME/80022548_FUN_80022548.c
// Projetil com raio (8x FUN_80031894) enquanto o estado nao e 0x288: solta 0x37E e 0x10 rastros
// de FUN_80031894 com velocidade vertical aleatoria negativa, e avanca o estado em 1.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80022548)]
    public static uint FUN_80022548(uint param_1, uint param_2, uint param_3, uint param_4)
    {
        int iVar6 = 0;
        if (param_4 != 0)
        {
            iVar6 = S16(param_4 + 0x38);
        }
        if (S32(param_2) != 0x288)
        {
            int iVar5 = 0;
            FUN_8001697c(0x361, S32(param_3), S32(param_3 + 4), S32(param_3 + 2 * 4));
            do
            {
                iVar5 = iVar5 + 1;
                FUN_80031894(U32(param_3), U32(param_3 + 4), U32(param_3 + 2 * 4), (short)iVar6);
            } while (iVar5 < 8);
            uint uVar3 = 0x17;
            uint uVar4;
            if (U32(param_3 + 3 * 4) == 0)
            {
                uVar3 = 0x21;
                uVar4 = 0xFF;
            }
            else
            {
                uVar4 = 0xC0;
            }
            FUN_80056670((int)uVar3, (int)uVar4, 0x1800);
            int iVar7 = S32(param_2 + 4);
            iVar5 = S32(param_2 + 0xC);
            iVar6 = 0;
            W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
            FUN_80056670(0x71, 0xFF, 0x1800);
            FUN_80031c50(0x37E, unchecked((uint)iVar7), 0xFF800000u, unchecked((uint)iVar5));
            do
            {
                iVar6 = iVar6 + 1;
                uint uVar1 = (uint)rand();
                uint uVar2 = (uint)rand();
                FUN_80031894(unchecked((uint)iVar7),
                             unchecked((0u - 0x40u - (uVar1 & 0x7Fu)) * 0x10000u),
                             unchecked((uint)iVar5), unchecked((short)(uVar2 & 0x7FFu)));
            } while (iVar6 < 0x10);
            W32(0x800941A8u, 8);
            W32(0x80094190u, 4);
            W32(param_2, S32(param_2) + 1);
        }
        return 2;
    }
}
