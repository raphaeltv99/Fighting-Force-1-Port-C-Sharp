// PS1 0x8002225C  FUN_8002225c
// Traduzido de: referencia/GAME/8002225C_FUN_8002225c.c
// Projetil com raio (8x FUN_80031894) no estado != 0x290: ao zerar o contador de param_1+0x10
// dispara 0x37D + 0x10 estilhacos 0x386..0x389 e cria itens 499/0x1F0 (se param_2[1] < 0) ou
// 0x24B..0x24D (sorteado) com o estado em param_2[0] avancado de 1.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002225C)]
    public static uint FUN_8002225c(uint param_1, uint param_2, uint param_3, uint param_4)
    {
        int iVar7 = 0;
        if (param_4 != 0)
        {
            iVar7 = S16(param_4 + 0x38);
        }
        W16(param_2 + 0x16, 0x10);
        if (S32(param_2) != 0x290)
        {
            int iVar5 = 0;
            FUN_8001697c(0x361, S32(param_3), S32(param_3 + 4), S32(param_3 + 2 * 4));
            do
            {
                iVar5 = iVar5 + 1;
                FUN_80031894(U32(param_3), U32(param_3 + 4), U32(param_3 + 2 * 4), (short)iVar7);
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
            iVar7 = S32(param_2 + 4);
            iVar5 = S32(param_2 + 0xC);
            ushort uVar1 = unchecked((ushort)(S16(param_1 + 0x10) - 1));
            W16(param_1 + 0x10, uVar1);
            if ((int)((uint)uVar1 << 0x10) < 0)
            {
                int iVar6 = 0;
                W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
                FUN_80056670(0x13, 0xFF, 0x1800);
                FUN_80031c50(0x37D, unchecked((uint)iVar7), 0xFFC00000u, unchecked((uint)iVar5));
                do
                {
                    iVar6 = iVar6 + 1;
                    uint uVar2 = (uint)rand();
                    FUN_80031cd8(unchecked((uVar2 & 3u) + 0x386u), U32(param_2 + 4),
                                 U32(param_2 + 2 * 4), U32(param_2 + 0xC));
                } while (iVar6 < 0x10);
                W32(0x800941A8u, 0x10);
                W32(0x80094190u, 4);
                W32(param_2, S32(param_2) + 1);
                if (S32(param_2 + 4) < 0)
                {
                    uint uVar2 = (uint)rand();
                    iVar6 = FUN_800167c4(499, iVar7, unchecked((int)0xFFC00000u), iVar5,
                                         unchecked((ushort)((uVar2 & 0x1FFFu) + 0x3000u)));
                    ushort uVar1b = (ushort)rand();
                    W16(0x8009A3E0u + (uint)iVar6 * 0x12 * 2, unchecked((ushort)((uVar1b & 0xFu) + 0x32u)));
                    uVar1b = (ushort)rand();
                    W16(0x8009A3E8u + (uint)iVar6 * 0x24, unchecked((ushort)((uVar1b & 0xFu) + 0x3Cu)));
                    W16(0x8009A3EAu + (uint)iVar6 * 0x24, 1);
                    uVar2 = (uint)rand();
                    iVar7 = FUN_800167c4(0x1F0, iVar7, unchecked((int)0xFFB00000u), iVar5,
                                         unchecked((ushort)((uVar2 & 0x1FFFu) + 0x3000u)));
                    uVar1b = (ushort)rand();
                    W16(0x8009A3E0u + (uint)iVar7 * 0x12 * 2, unchecked((ushort)((uVar1b & 0xFu) + 0x32u)));
                    uVar1b = (ushort)rand();
                    W16(0x8009A3E8u + (uint)iVar7 * 0x24, unchecked((ushort)((uVar1b & 0xFu) + 0x3Cu)));
                    W16(0x8009A3EAu + (uint)iVar7 * 0x24, 1);
                }
                else
                {
                    iVar6 = (int)rand();
                    uint uVar2 = (uint)rand();
                    iVar7 = FUN_800167c4(iVar6 % 3 + 0x24B, iVar7, unchecked((int)0xFFB00000u), iVar5,
                                         unchecked((ushort)((uVar2 & 0xFFFu) + 0xB800u)));
                    ushort uVar1b = (ushort)rand();
                    W16(0x8009A3E0u + (uint)iVar7 * 0x12 * 2, unchecked((ushort)((uVar1b & 0xFu) + 0x32u)));
                    uVar1b = (ushort)rand();
                    W16(0x8009A3E8u + (uint)iVar7 * 0x24, unchecked((ushort)((uVar1b & 0xFu) + 0x3Cu)));
                    W16(0x8009A3EAu + (uint)iVar7 * 0x24, 1);
                }
            }
        }
        return 2;
    }
}
