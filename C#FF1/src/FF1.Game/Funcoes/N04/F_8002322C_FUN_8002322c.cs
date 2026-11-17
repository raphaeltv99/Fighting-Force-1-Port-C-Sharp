// PS1 0x8002322C  FUN_8002322c
// Traduzido de: referencia/GAME/8002322C_FUN_8002322c.c
// Ao fim do contador de param_1+0x10 vira 0x37, solta 0x37D + 0x10 estilhacos 0x386..0x389 e
// cria o item da tabela 0x8007AEEC no indice 0x8008E500 (que avanca e volta a 0 em 6); o item
// 0x1F0 gera tres copias (uma deslocada em X e outra em Z por 0x140000).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002322C)]
    public static uint FUN_8002322c(uint param_1, uint param_2, uint param_3)
    {
        FUN_8001697c(0x361, S32(param_3), S32(param_3 + 4), S32(param_3 + 2 * 4));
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
        int iVar6 = S32(param_2 + 4);
        int iVar7 = S32(param_2 + 0xC);
        ushort uVar1 = unchecked((ushort)(S16(param_1 + 0x10) - 1));
        W16(param_1 + 0x10, uVar1);
        if ((int)((uint)uVar1 << 0x10) < 0)
        {
            W16(param_1 + 0x10, 0);
            W16(param_1 + 0xC, 0);
            W32(param_2, 0x37);
            W16(param_2 + 0x16, 0);
            W16(param_2 + 0x1A, 0);
            FUN_80056670(0x13, 0xFF, 0x1800);
            FUN_80031c50(0x37D, unchecked((uint)iVar6), 0xFFC00000u, unchecked((uint)iVar7));
            int iVar5 = 0;
            do
            {
                iVar5 = iVar5 + 1;
                uint uVar2 = (uint)rand();
                FUN_80031cd8(unchecked((uVar2 & 3u) + 0x386u), U32(param_2 + 4),
                             U32(param_2 + 2 * 4), U32(param_2 + 0xC));
            } while (iVar5 < 0x10);
            W32(0x800941A8u, 0x10);
            W32(0x80094190u, 4);
            int item = S32(0x8007AEECu + (uint)S32(0x8008E500u) * 4);
            if (item == 0x1F0)
            {
                uint uVar2 = (uint)rand();
                iVar5 = FUN_800167c4(item, iVar6, unchecked((int)0xFFC00000u), iVar7,
                                     unchecked((ushort)((uVar2 & 0x1FFFu) + 0xB000u)));
                W16(0x8009A3EAu + (uint)iVar5 * 0x24, 1);
                uVar2 = (uint)rand();
                iVar5 = FUN_800167c4(item, unchecked(iVar6 + 0x140000), unchecked((int)0xFFC00000u), iVar7,
                                     unchecked((ushort)((uVar2 & 0x1FFFu) + 0xB000u)));
                W16(0x8009A3EAu + (uint)iVar5 * 0x24, 1);
                uVar2 = (uint)rand();
                iVar6 = FUN_800167c4(item, iVar6, unchecked((int)0xFFC00000u),
                                     unchecked(iVar7 + 0x140000),
                                     unchecked((ushort)((uVar2 & 0x1FFFu) + 0xB000u)));
                W16(0x8009A3EAu + (uint)iVar6 * 0x24, 1);
            }
            else
            {
                uint uVar2 = (uint)rand();
                iVar6 = FUN_800167c4(item, iVar6, unchecked((int)0xFFC00000u), iVar7,
                                     unchecked((ushort)((uVar2 & 0x1FFFu) + 0xB000u)));
                W16(0x8009A3EAu + (uint)iVar6 * 0x24, 1);
            }
            W32(0x8008E500u, S32(0x8008E500u) + 1);
            if (S32(0x8008E500u) == 6)
            {
                W32(0x8008E500u, 0);
            }
        }
        return 2;
    }
}
