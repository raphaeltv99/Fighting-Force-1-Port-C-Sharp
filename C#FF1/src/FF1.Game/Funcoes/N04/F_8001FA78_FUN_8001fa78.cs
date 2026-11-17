// PS1 0x8001FA78  FUN_8001fa78
// Traduzido de: referencia/GAME/8001FA78_FUN_8001fa78.c
// Projetil com raio (8x FUN_80031894) cujo contador em +0x10 sobrevive a alguns estados
// (0x312/0x315/0x318/0x31B mantem 4 quadros com som 0x72); nos demais dispara o impacto e cria
// fragmentos conforme o estado (0x2CE, 0x33C/0x33E, 0x310).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001FA78)]
    public static uint FUN_8001fa78(uint param_1, uint param_2, uint param_3, uint param_4)
    {
        int iVar6 = 0;
        if (param_4 != 0)
        {
            iVar6 = S16(param_4 + 0x38);
        }
        int iVar5 = 0;
        FUN_8001697c(0x361, S32(param_3), S32(param_3 + 4), S32(param_3 + 8));
        do
        {
            iVar5 = iVar5 + 1;
            FUN_80031894(U32(param_3), U32(param_3 + 4), U32(param_3 + 8), (short)iVar6);
        } while (iVar5 < 8);
        FUN_80056670(0x70, 0xFF, 0x1800);
        W16(param_2 + 0x16, 0x10);
        ushort uVar1 = unchecked((ushort)(S16(param_1 + 0x10) - 1));
        W16(param_1 + 0x10, uVar1);
        if ((int)((uint)uVar1 << 0x10) < 0)
        {
            iVar6 = S32(param_2);
            W32(param_2, iVar6 + 1);
            if ((iVar6 == 0x315) || (iVar6 == 0x318) || (iVar6 == 0x31B) || (iVar6 == 0x312))
            {
                W16(param_1 + 0x10, 4);
                FUN_80056670(0x72, 0xFF, 0x1800);
            }
            else
            {
                W16(param_1 + 0xC, 3);
                W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
                FUN_80056670(0x13, 0xFF, 0x1800);
                iVar5 = 0;
                FUN_80031c50(0x37D, U32(param_2 + 4), 0xFFC00000u, U32(param_2 + 0xC));
                W32(0x800941A8u, 0x10);
                W32(0x80094190u, 4);
                do
                {
                    iVar5 = iVar5 + 1;
                    uint uVar2 = (uint)rand();
                    FUN_80031cd8(unchecked((uVar2 & 3u) + 0x386u), U32(param_2 + 4),
                                 U32(param_2 + 8), U32(param_2 + 0xC));
                } while (iVar5 < 8);
                W16(param_2 + 0x1A, 0xF0);
                W16(param_2 + 0x16, 0);
                if (iVar6 == 0x2CE)
                {
                    iVar5 = 0;
                    do
                    {
                        iVar5 = iVar5 + 1;
                        int iVar3 = (int)rand();
                        iVar3 = FUN_800167c4(0x24F, S32(param_2 + 4), unchecked((int)0xFF800000u),
                                             S32(param_2 + 0xC), (ushort)(iVar3 << 1));
                        uVar1 = (ushort)rand();
                        W16(0x8009A3E0u + (uint)(iVar3 * 0x12 * 2), (ushort)((uVar1 & 0xFu) + 0x32));
                        uVar1 = (ushort)rand();
                        W16(0x8009A3E8u + (uint)(iVar3 * 0x24), (ushort)((uVar1 & 0xFu) + 0x3C));
                        W16(0x8009A3EAu + (uint)(iVar3 * 0x24), 1);
                    } while (iVar5 < 4);
                }
                if ((iVar6 == 0x33C) || (iVar6 == 0x33E))
                {
                    uint uVar4 = 0x4000;
                    if (0 < S32(param_2 + 4))
                    {
                        uVar4 = 0xFFFFC000;
                    }
                    iVar5 = FUN_800167c4(0x1F9, S32(param_2 + 4), unchecked((int)0xFF000000u),
                                         S32(param_2 + 0xC), (ushort)uVar4);
                    W16(0x8009A3E0u + (uint)(iVar5 * 0x12 * 2), 0x20);
                    W16(0x8009A3EAu + (uint)(iVar5 * 0x24), 1);
                }
                if (iVar6 == 0x310)
                {
                    iVar5 = FUN_800167c4(0x203, unchecked((int)0xF6400000u),
                                         unchecked((int)0xFF100000u), unchecked((int)0xF0C00000u),
                                         0x4000);
                    W16(0x8009A3E0u + (uint)(iVar5 * 0x12 * 2), 0x40);
                    W16(0x8009A3E8u + (uint)(iVar5 * 0x24), 0x40);
                    W16(0x8009A3EAu + (uint)(iVar5 * 0x24), 1);
                    W32(param_2 + 9 * 4, 0x37);
                }
                if ((iVar6 == 0x30D) && (U32(0x800940ACu) == param_2) &&
                    (S16(param_2 + 0x1A) != 0))
                {
                    W16(param_2 + 0x1A, 0);
                    W8(0x80093DD9u, 0);
                }
            }
        }
        return 1;
    }
}
