// PS1 0x8001DDBC  FUN_8001ddbc
// Traduzido de: referencia/GAME/8001DDBC_FUN_8001ddbc.c
// Efeitos de camera: na entrada 0xD2 dispara o tremor e a chuva de detritos (FUN_800168bc /
// FUN_80031968 / FUN_80016654 com posicoes sorteadas); depois sorteia detritos avulsos e vozes.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001DDBC)]
    public static void FUN_8001ddbc()
    {
        if (S32(0x80093DD0u) == 0xD2)
        {
            W16(0x8009463Cu, FUN_80056670(0x82, 0xFF, 0x1800));
            W32(0x800941A8u, 0x10);
            W32(0x80094190u, 4);
            FUN_80056670(0x13, 0xFF, 0x1800);
            FUN_80056670(0x7F, 0xFF, 0x1900);
            int iVar5 = -0xA8;
            W32(0x800B89F0u, S32(0x800B89F0u) + 1);
            do
            {
                int iVar3 = iVar5 << 0x10;
                uint uVar1 = (uint)rand();
                FUN_800168bc((int)((uVar1 & 3u) + 0x2A7u), unchecked((int)0xFD800000u), iVar3,
                             unchecked((int)0x0DC80000u), 0);
                iVar5 = iVar5 - 0x150;
                uVar1 = (uint)rand();
                FUN_800168bc((int)((uVar1 & 3u) + 0x2A7u), unchecked((int)0xFE800000u), iVar3,
                             unchecked((int)0x0DC80000u), 0);
                uVar1 = (uint)rand();
                FUN_800168bc((int)((uVar1 & 3u) + 0x2A7u), unchecked((int)0xFF800000u), iVar3,
                             unchecked((int)0x0DC80000u), 0);
                uVar1 = (uint)rand();
                FUN_800168bc((int)((uVar1 & 3u) + 0x2A7u), 0x800000, iVar3,
                             unchecked((int)0x0DC80000u), 0);
                uVar1 = (uint)rand();
                FUN_800168bc((int)((uVar1 & 3u) + 0x2A7u), 0x1800000, iVar3,
                             unchecked((int)0x0DC80000u), 0);
                uVar1 = (uint)rand();
                FUN_800168bc((int)((uVar1 & 3u) + 0x2A7u), 0x2800000, iVar3,
                             unchecked((int)0x0DC80000u), 0);
            } while (-0x349 < iVar5);
            iVar5 = 0;
            do
            {
                iVar5 = iVar5 + 1;
                uint uVar1 = (uint)rand();
                uint uVar2 = (uint)rand();
                uint uVar4 = unchecked((uVar1 & 0x7Fu) + ((uVar2 & 0x3Fu) - 0x60u));
                uVar1 = (uint)rand();
                uVar2 = (uint)rand();
                FUN_80031968(unchecked(uVar4 * 0x80000u),
                             unchecked((0u - (uVar2 & 0xFFu) - (uVar1 & 0x1FFu)) * 0x10000u),
                             0x0DC80000u, (ushort)(uVar4 & 0x7FFu));
            } while (iVar5 < 0x60);
            iVar5 = 0;
            do
            {
                iVar5 = iVar5 + 1;
                int iVar3 = (int)rand();
                uint uVar1 = (uint)rand();
                uint uVar2 = (uint)rand();
                FUN_80016654(iVar3 % 3 + 0x2A3,
                             unchecked((int)(((uVar1 & 0x1Fu) - 0x10u) * 0x80000u)),
                             unchecked((int)0xFF800000u),
                             unchecked((int)(((uVar2 & 0xFu) + 0x180u) * 0x80000u)));
            } while (iVar5 < 0x10);
            iVar5 = 0;
            do
            {
                iVar5 = iVar5 + 1;
                uint uVar1 = (uint)rand();
                uint uVar2 = (uint)rand();
                int iVar3 = (int)rand();
                uint uVar4 = (uint)rand();
                FUN_80016654(iVar3 % 3 + 0x2A3,
                             unchecked((int)(((uVar1 & 0x7Fu) +
                                              ((uVar2 & 0x3Fu) - 0x60u)) * 0x80000u)),
                             unchecked((int)((uVar4 & 0x1FFu) * 0xFFFF0000u)),
                             0x8000000);
            } while (iVar5 < 0x10);
        }
        if ((0xD2 < S32(0x80093DD0u)) && ((uint)rand() & 0x1Fu) == 0)
        {
            int iVar5 = (int)rand();
            uint uVar1 = (uint)rand();
            uint uVar2 = (uint)rand();
            uint uVar4 = (uint)rand();
            FUN_80016654(iVar5 % 3 + 0x2A3,
                         unchecked((int)(((uVar1 & 0x7Fu) + ((uVar2 & 0x3Fu) - 0x60u)) * 0x80000u)),
                         unchecked((int)((uVar4 & 0x1FFu) * 0xFFFF0000u)),
                         0x8000000);
            uVar1 = (uint)rand();
            uVar2 = (uint)rand();
            FUN_80056670((int)((uVar1 & 1u) + 0x80u), 0xFF,
                         (int)((uVar2 & 0x1FFu) + 0x1700u));
        }
    }
}
