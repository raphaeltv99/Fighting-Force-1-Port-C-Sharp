// PS1 0x8001F518  FUN_8001f518
// Traduzido de: referencia/GAME/8001F518_FUN_8001f518.c
// Atualiza um projetil (param_2): contador em param_1[8]; ao estourar, avanca o estado e dispara
// o efeito de impacto (FUN_80031c50/FUN_80031cd8/FUN_80031da8) com som 0x13. Os estados 0x127/0x129,
// 0x12B/0x12C e 0x324/0x326/0x328/0x32A/0x199 tem tratamentos proprios.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001F518)]
    public static uint FUN_8001f518(uint param_1, uint param_2, uint param_3, uint param_4)
    {
        W16(param_2 + 0x16, 0x10);
        int iVar4 = S32(param_2);
        FUN_8001697c(0x361, S32(param_3), S32(param_3 + 4), S32(param_3 + 8));
        FUN_80056670(0x85, 0xA0, 0x1800);
        short sVar1 = S16(param_1 + 8 * 2);
        W16(param_1 + 8 * 2, (ushort)(sVar1 - 1));
        if ((int)((uint)(ushort)(sVar1 - 1) << 0x10) < 0)
        {
            W32(param_2, iVar4 + 1);
            if ((iVar4 == 0x127) || (iVar4 == 0x129))
            {
                W16(param_1 + 6 * 2, 3);
                W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
                FUN_80056670(0x13, 0xFF, 0x1800);
                int iVar3 = 0;
                FUN_80031c50(0x37D, U32(param_2 + 4), 0xFFC00000u, U32(param_2 + 0xC));
                W32(0x800941A8u, 0x10);
                W32(0x80094190u, 4);
                do
                {
                    iVar3 = iVar3 + 1;
                    uint uVar2 = (uint)rand();
                    FUN_80031cd8(unchecked((uVar2 & 3u) + 0x386u), U32(param_2 + 4),
                                 0xFFC00000u, U32(param_2 + 0xC));
                } while (iVar3 < 8);
            }
            if (unchecked((uint)(iVar4 - 299)) < 2u)
            {
                W32(param_2, 0x12D);
                W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
                FUN_80056670(0x13, 0xC0, 0x1800);
                FUN_80031c50(0x37E, U32(param_2 + 4), 0xFF800000u, U32(param_2 + 0xC));
                W32(param_4 + 0x28, S32(param_4 + 0x28) + 0x200000);
                sVar1 = (short)(S16(param_2 + 6) + 0x20);
                W16(param_1 + 2 * 2, (ushort)sVar1);
                W16(param_1, (ushort)sVar1);
                sVar1 = S16(param_2 + 0xE);
                W32(0x800941A8u, 8);
                W32(0x80094190u, 4);
                W16(param_1 + 3 * 2, (ushort)sVar1);
                W16(param_1 + 1 * 2, (ushort)sVar1);
                FUN_8003b77c((int)param_1, 0x12D);
                W32(0x8009479Cu, S32(0x8009479Cu) - 1);
            }
            if ((iVar4 == 0x324) || (iVar4 == 0x326) || (iVar4 == 0x328) || (iVar4 == 0x32A) ||
                (iVar4 == 0x199))
            {
                W16(param_1 + 6 * 2, 3);
                int iVar3 = -0xA0;
                W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
                FUN_80056670(0x13, 0xC0, 0x1800);
                if ((iVar4 == 0x328) || (iVar4 == 0x32A) || (iVar4 == 0x199))
                {
                    iVar3 = -0x120;
                }
                FUN_80031c50(0x37E, U32(param_2 + 4), unchecked((uint)(iVar3 << 0x10)),
                             U32(param_2 + 0xC));
                uint uVar5 = 0x600;
                if (0 < S32(param_2 + 4))
                {
                    uVar5 = 0x200;
                }
                iVar4 = 0;
                do
                {
                    iVar4 = iVar4 + 1;
                    uint uVar2 = (uint)rand();
                    FUN_80031da8((int)((uVar2 & 3u) + 0x386u), S32(param_2 + 4), iVar3 << 0xF,
                                 S32(param_2 + 0xC), (short)uVar5);
                } while (iVar4 < 8);
                W32(0x800941A8u, 8);
                W32(0x80094190u, 4);
            }
        }
        return 1;
    }
}
