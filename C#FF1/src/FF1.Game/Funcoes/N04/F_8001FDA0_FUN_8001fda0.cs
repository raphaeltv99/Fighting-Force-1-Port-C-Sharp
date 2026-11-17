// PS1 0x8001FDA0  FUN_8001fda0
// Traduzido de: referencia/GAME/8001FDA0_FUN_8001fda0.c
// Projetil com raio (8x FUN_80031894): contador em +0x10; ao estourar dispara o impacto, zera
// 0x80093DD9 e toca a voz 0x17 (ou 0x21 quando a altura em param_3[3] e zero).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001FDA0)]
    public static uint FUN_8001fda0(uint param_1, uint param_2, uint param_3, uint param_4)
    {
        int iVar6 = 0;
        if (param_4 != 0)
        {
            iVar6 = S16(param_4 + 0x38);
        }
        FUN_8001697c(0x361, S32(param_3), S32(param_3 + 4), S32(param_3 + 8));
        int iVar5 = 0;
        ushort uVar1 = unchecked((ushort)(S16(param_1 + 0x10) - 1));
        W16(param_1 + 0x10, uVar1);
        if ((int)((uint)uVar1 << 0x10) < 0)
        {
            W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
            W16(param_1 + 0xC, 0);
            W32(param_2, 0x37);
            FUN_80056670(0x13, 0xFF, 0x1800);
            iVar5 = 0;
            FUN_80031c50(0x37D, U32(param_2 + 4), 0xFFE00000u, U32(param_2 + 0xC));
            W32(0x800941A8u, 0x10);
            W32(0x80094190u, 4);
            do
            {
                iVar5 = iVar5 + 1;
                uint uVar2 = (uint)rand();
                FUN_80031cd8(unchecked((uVar2 & 3u) + 0x386u), U32(param_2 + 4), U32(param_2 + 8),
                             U32(param_2 + 0xC));
            } while (iVar5 < 8);
            W8(0x80093DD9u, 0);
        }
        iVar5 = 0;
        do
        {
            iVar5 = iVar5 + 1;
            FUN_80031894(U32(param_3), U32(param_3 + 4), U32(param_3 + 8), (short)iVar6);
        } while (iVar5 < 8);
        uint uVar3 = 0x17;
        uint uVar4;
        if (U32(param_3 + 0xC) == 0)
        {
            uVar3 = 0x21;
            uVar4 = 0xFF;
        }
        else
        {
            uVar4 = 0xC0;
        }
        FUN_80056670((int)uVar3, (int)uVar4, 0x1800);
        return 2;
    }
}
