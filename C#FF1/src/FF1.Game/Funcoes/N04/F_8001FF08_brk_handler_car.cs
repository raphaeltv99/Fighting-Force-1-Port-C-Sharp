// PS1 0x8001FF08  brk_handler_car
// Traduzido de: referencia/GAME/8001FF08_brk_handler_car.c
// Handler do projetil de carro: contador em param_1+0x10; quando fica negativo dispara o impacto
// (0x37C/0x25B e 0x10 estilhacos 0x386..0x389). Com o estado 0x5F/0x6D empurra e gera escombros
// nos dois sentidos; com 0x60/0x6E gera os quatro estilhacos 0x69 e o item 0x1F7/0x1F8/0x1FA.
// local_38[2]/local_30 ficam em Quadro(0x18): FUN_800614f4 escreve os tres words.
// Offsets de param_2/param_3 escritos como "N * 4" quando o C indexa o int*.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001FF08)]
    public static uint brk_handler_car(uint param_1, uint param_2, uint param_3, uint param_4)
    {
        using var quadro = new Quadro(0x18);
        uint local38 = quadro.Endereco;
        uint local30 = quadro.Endereco + 8;

        int iVar8 = 0;
        if (param_4 != 0)
        {
            iVar8 = S16(param_4 + 0x38);
        }
        if (S16(param_1 + 0x10) < 0)
        {
            if (S16(param_2 + 0x1E) != 0)
            {
                FUN_800567f8(unchecked((uint)(S16(param_2 + 0x1E) - 1)));
                W16(param_2 + 0x1E, 0);
            }
            W16(param_1 + 0xC, 3);
            W32(param_2, 100);
            W16(param_2 + 8 * 4, 0xFF80);
            W16(param_2 + 0x16, 1);
            int iVar9a = S32(param_2 + 10 * 4);
            int iVar10a = S32(param_2 + 0xC * 4);
            W32(param_2 + 9 * 4, 0x35D);
            iVar8 = 0;
            W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
            FUN_80056670(0x13, 0xFF, 0x1800);
            FUN_80031c50(0x37C, unchecked((uint)iVar9a), U32(param_3 + 4), unchecked((uint)iVar10a));
            FUN_80031c50(0x25B, unchecked((uint)iVar9a), 0, unchecked((uint)iVar10a));
            do
            {
                iVar8 = iVar8 + 1;
                uint uVar3 = (uint)rand();
                FUN_80031cd8(unchecked((uVar3 & 3u) + 0x386u), U32(param_2 + 10 * 4),
                             U32(param_2 + 0xB * 4), U32(param_2 + 0xC * 4));
            } while (iVar8 < 0x10);
            W32(0x80094190u, 8);
            W32(0x800941A8u, 0x10);
            return 2;
        }

        int iVar9b = 0;
        FUN_8001697c(0x361, S32(param_3), S32(param_3 + 4), S32(param_3 + 8));
        do
        {
            iVar9b = iVar9b + 1;
            FUN_80031894(U32(param_3), U32(param_3 + 4), U32(param_3 + 8), (short)iVar8);
        } while (iVar9b < 8);
        iVar8 = S32(param_2);
        uint uVar5 = 0x17;
        uint uVar7;
        if (S32(param_3 + 3 * 4) == 0)
        {
            uVar5 = 0x21;
            uVar7 = 0xFF;
        }
        else
        {
            uVar7 = 0xC0;
        }
        FUN_80056670((int)uVar5, (int)uVar7, 0x1800);
        if ((iVar8 == 0x60) || (iVar8 == 0x6E))
        {
            W32(0x8009411Cu, 4);
            W16(param_1 + 0x10, 1);
        }
        else if ((S32(0x80093D58u) == 0) || (S32(0x80093D58u) == 7))
        {
            if (S16(param_2 + 0x1E) == 0)
            {
                short sVar0 = (short)FUN_80056670(0x6B, 0xFF, 0x1800);
                W16(param_2 + 0x1E, (ushort)(sVar0 + 1));
            }
            W16(param_2 + 8 * 4, 300);
        }
        short sVar1 = 0x180;
        short sVar6 = 0x300;
        if ((iVar8 == 0x5F) || (iVar8 == 0x6D))
        {
            sVar1 = 0x300;
            sVar6 = 0x600;
        }
        if (S32(0x8009411Cu) == 0)
        {
            W16(param_2 + 0x1A, (ushort)sVar1);
        }
        if (S32(0x8009411Cu) == 1)
        {
            W16(param_2 + 0x16, (ushort)sVar6);
        }
        if (S32(0x8009411Cu) == 2)
        {
            W16(param_2 + 0x1A, unchecked((ushort)(-sVar1)));
        }
        if (S32(0x8009411Cu) == 3)
        {
            W16(param_2 + 0x16, unchecked((ushort)(-sVar6)));
        }
        ushort uVar2 = unchecked((ushort)(S16(param_1 + 0x10) - 1));
        W16(param_1 + 0x10, uVar2);
        if ((int)((uint)uVar2 << 0x10) >= 0)
        {
            return 2;
        }
        W32(param_2, S32(param_2) + 1);
        W16(param_1 + 0x10, S16(param_1 + 0x10) + 4);
        iVar8 = S32(param_2);
        int iVar9 = (short)S32(param_2 + 4 * 4);
        if ((iVar8 == 0x5F) || (iVar8 == 0x6D))
        {
            FUN_80056670(0x72, 0xFF, 0x1800);
            int iVar10 = S32(param_2 + 4);
            int iVar11 = S32(param_2 + 0xC);
            iVar8 = 0;
            FUN_80010040();
            FUN_80011d20();
            FUN_800101cc(0x8000);
            FUN_8001033c(iVar9);
            do
            {
                iVar8 = iVar8 + 1;
                uint uVar3 = (uint)rand();
                uint uVar4 = (uint)rand();
                FUN_800614f4(unchecked(((uVar3 & 0xFFu) + unchecked((uint)((int)(uVar3 & 0xFF) >> 3)) - 0x90u) * 0x10000u),
                             0, unchecked(((uVar4 & 0x7Fu) - 0x13Cu) * 0x10000u), param_3);
                FUN_80031b20(0x366, iVar10 + (int)U32(param_3), unchecked((int)0xFF600000u),
                             iVar11 + S32(param_3 + 2 * 4), 0, 0, 0);
            } while (iVar8 < 0x18);
            iVar8 = 0;
            do
            {
                iVar8 = iVar8 + 1;
                uint uVar3 = (uint)rand();
                uint uVar4 = (uint)rand();
                FUN_800614f4(unchecked(((uVar3 & 0xFFu) + unchecked((uint)((int)(uVar3 & 0xFF) >> 3)) - 0x90u) * 0x10000u),
                             0, unchecked(((uVar4 & 0x7Fu) + 0xD8u) * 0x10000u), param_3);
                FUN_80031b20(0x366, iVar10 + (int)U32(param_3), unchecked((int)0xFF600000u),
                             iVar11 + S32(param_3 + 2 * 4), 0, 0, 0);
            } while (iVar8 < 0x10);
            FUN_80010028();
            iVar8 = S32(param_2);
        }
        if ((iVar8 != 0x60) && (iVar8 != 0x6E))
        {
            return 2;
        }
        W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
        FUN_80056670(0x73, 0xFF, 0x1800);
        int iVar11b = S32(param_2 + 4);
        int iVar12 = S32(param_2 + 0xC);
        FUN_80010040();
        FUN_80011d20();
        FUN_800101cc(0x8000);
        FUN_8001033c(iVar9);
        FUN_800614f4(0, 0, 0xFEF80000, local38);
        FUN_800168bc(0x216, unchecked((int)(iVar11b + S32(local38))), 0,
                     unchecked((int)(iVar12 + S32(local30))), (ushort)iVar9);
        FUN_800614f4(0x900000, 0, 0xD80000, local38);
        iVar8 = FUN_800168bc(0x69, unchecked((int)(iVar11b + S32(local38))), 0,
                             unchecked((int)(iVar12 + S32(local30))), unchecked((ushort)(iVar9 - 0x4000)));
        W16(0x8009A3DAu + (uint)(iVar8 * 0x24), 0x4000);
        FUN_800614f4(0x900000, 0, 0xFF040000, local38);
        iVar8 = FUN_800168bc(0x69, unchecked((int)(iVar11b + S32(local38))), 0,
                             unchecked((int)(iVar12 + S32(local30))), unchecked((ushort)(iVar9 - 0x4000)));
        W16(0x8009A3DAu + (uint)(iVar8 * 0x24), 0x4000);
        FUN_800614f4(0xFF700000, 0, 0xD80000, local38);
        iVar8 = FUN_800168bc(0x69, unchecked((int)(iVar11b + S32(local38))), 0,
                             unchecked((int)(iVar12 + S32(local30))), unchecked((ushort)(iVar9 + 0x4000)));
        W16(0x8009A3DAu + (uint)(iVar8 * 0x24), 0x4000);
        FUN_800614f4(0xFF700000, 0, 0xFF040000, local38);
        int iVar10b = FUN_800168bc(0x69, unchecked((int)(iVar11b + S32(local38))), 0,
                                   unchecked((int)(iVar12 + S32(local30))), unchecked((ushort)(iVar9 + 0x4000)));
        iVar8 = S32(0x80093D58u);
        W16(0x8009A3DAu + (uint)(iVar10b * 0x24), 0x4000);
        bool gerarItem = true;
        uint idItem = 0;
        if (iVar8 == 0)
        {
            idItem = 0x1F8;
            if (S32(param_2) == 0x6E)
            {
                idItem = 0x1FA;
            }
        }
        else if (iVar8 == 10)
        {
            idItem = 0x1F8;
            if (S32(param_2 + 3 * 4) < 0)
            {
                idItem = 0x1F7;
            }
        }
        else
        {
            gerarItem = false;
        }
        if (gerarItem)
        {
            FUN_800614f4(0, 0, 0x1000000, local38);
            iVar8 = FUN_800167c4((int)idItem, unchecked((int)(iVar11b + S32(local38))),
                                 unchecked((int)0xFFB00000u),
                                 unchecked((int)(iVar12 + S32(local30))), (ushort)iVar9);
            W16(0x8009A3E0u + (uint)(iVar8 * 0x12 * 2), 0x46);
            W16(0x8009A3E8u + (uint)(iVar8 * 0x24), 0x60);
            W16(0x8009A3EAu + (uint)(iVar8 * 0x24), 1);
        }
        // LAB_80020588: estados fora de 0/10 pulam a criacao do item
        W32(param_2 + 9 * 4, 0x37);
        FUN_80010028();
        return 2;
    }
}
