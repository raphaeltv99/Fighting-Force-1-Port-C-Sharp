// PS1 0x80063900  FUN_80063900
// Traduzido de: referencia/GAME/80063900_FUN_80063900.c
// Constrói o atlas de fonte: copia 0x200 bytes do bloco de param_1 para 0x800B4CB8 (paleta, com os
// dois primeiros bytes zerados) e o resto para a VRAM (LoadImage em 0x80093A78); reduz 0x80x0x80 a
// 8bpp (passo 2, buraco de 0x100 por linha) e 0x40x0x40 a 8bpp (passo 4, buraco de 0x300) no buffer
// apontado por 0x800947F0, que avança FUN_80011f20(*(*(0x80094038))) * 0x14 + 4; depois carrega o
// bloco de param_2, roda FUN_800173b0, copia 0x2000 bytes para 0x8009F870 e expande 0x40x0x40
// nibbles para 0x80x0x80 bytes de 8bpp em 0x800A3290 (0xFC quando o nibble é negativo).
// A primeira chamada a FUN_800611f8 não escreve a0 no MIPS: recebe param_1 vivo (a0 de entrada).
// O teste de alinhamento é (ptr | 0x800B4CB8) & 3 / (ptr | 0x8009F870) & 3 no assembly, idêntico ao
// ((uint)ptr & 3) == 0 do C porque as bases são alinhadas; os dois ramos são iguais e ficam duplicados.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80063900)]
    public static void FUN_80063900(uint param_1, uint param_2)
    {
        uint puVar2 = (uint)FUN_800611f8(param_1);
        uint puVar14;
        uint puVar13;
        int iVar12;

        if ((puVar2 & 3) == 0)
        {
            puVar13 = puVar2;
            puVar14 = 0x800B4CB8u;
            do
            {
                uint uVar7 = U32(puVar13 + 4);
                uint uVar9 = U32(puVar13 + 8);
                uint uVar11 = U32(puVar13 + 0xC);
                W32(puVar14, U32(puVar13));
                W32(puVar14 + 4, uVar7);
                W32(puVar14 + 8, uVar9);
                W32(puVar14 + 0xC, uVar11);
                puVar13 = puVar13 + 0x10;
                puVar14 = puVar14 + 0x10;
            } while (puVar13 != puVar2 + 0x80 * 4);
        }
        else
        {
            puVar13 = puVar2;
            puVar14 = 0x800B4CB8u;
            do
            {
                uint uVar7 = U32(puVar13 + 4);
                uint uVar9 = U32(puVar13 + 8);
                uint uVar11 = U32(puVar13 + 0xC);
                W32(puVar14, U32(puVar13));
                W32(puVar14 + 4, uVar7);
                W32(puVar14 + 8, uVar9);
                W32(puVar14 + 0xC, uVar11);
                puVar13 = puVar13 + 0x10;
                puVar14 = puVar14 + 0x10;
            } while (puVar13 != puVar2 + 0x80 * 4);
        }
        W8(0x800B4CB9u, 0);
        W8(0x800B4CB8u, 0);
        puVar2 = puVar2 + 0x80 * 4;
        LoadImage(0x80093A78u, puVar2);
        int iVar3 = (int)FUN_80011f20(U32(U32(0x80094038)));
        uint puVar4 = (uint)(iVar3 * 0x14 + 4) + U32(0x800947F0);
        iVar3 = 0;
        puVar14 = puVar2;
        W32(0x800947F0, puVar4);
        do
        {
            iVar12 = 0;
            do
            {
                puVar13 = puVar14;
                W8(puVar4, U8(puVar13));
                puVar4 = puVar4 + 1;
                iVar12 = iVar12 + 1;
                puVar14 = puVar13 + 2;
            } while (iVar12 < 0x80);
            iVar3 = iVar3 + 1;
            puVar14 = puVar13 + 0x102;
        } while (iVar3 < 0x80);
        LoadImage(0x80093A80u, U32(0x800947F0));
        iVar3 = 0;
        puVar14 = puVar2;
        puVar4 = U32(0x800947F0);
        do
        {
            iVar12 = 0;
            do
            {
                puVar13 = puVar14;
                W8(puVar4, U8(puVar13));
                puVar4 = puVar4 + 1;
                iVar12 = iVar12 + 1;
                puVar14 = puVar13 + 4;
            } while (iVar12 < 0x40);
            iVar3 = iVar3 + 1;
            puVar14 = puVar13 + 0xC1 * 4;
        } while (iVar3 < 0x40);
        LoadImage(0x80093A88u, U32(0x800947F0));
        puVar14 = (uint)FUN_800611f8(param_2);
        FUN_800173b0((int)puVar14);
        puVar13 = 0x8009F870u;
        uint puVar15 = puVar14 + 0x800 * 4;
        if ((puVar14 & 3) == 0)
        {
            do
            {
                uint uVar7 = U32(puVar14 + 4);
                uint uVar9 = U32(puVar14 + 8);
                uint uVar11 = U32(puVar14 + 0xC);
                W32(puVar13, U32(puVar14));
                W32(puVar13 + 4, uVar7);
                W32(puVar13 + 8, uVar9);
                W32(puVar13 + 0xC, uVar11);
                puVar14 = puVar14 + 0x10;
                puVar13 = puVar13 + 0x10;
            } while (puVar14 != puVar15);
        }
        else
        {
            do
            {
                uint uVar7 = U32(puVar14 + 4);
                uint uVar9 = U32(puVar14 + 8);
                uint uVar11 = U32(puVar14 + 0xC);
                W32(puVar13, U32(puVar14));
                W32(puVar13 + 4, uVar7);
                W32(puVar13 + 8, uVar9);
                W32(puVar13 + 0xC, uVar11);
                puVar14 = puVar14 + 0x10;
                puVar13 = puVar13 + 0x10;
            } while (puVar14 != puVar15);
        }
        uint puVar10 = 0;
        iVar3 = 0;
        puVar4 = 0x800A3290u;
        do
        {
            iVar12 = 0;
            do
            {
                puVar10 = puVar4;
                uint uVar5 = (uint)((int)((uint)U16(0x8009F870u + (uint)(iVar3 * 0x40 + iVar12) * 2) << 0x10) >> 0x12);
                uint uVar8 = uVar5 & 7;
                if ((int)uVar5 < 0)
                {
                    W8(puVar10 + 0x81, 0xFC);
                    W8(puVar10 + 0x80, 0xFC);
                    W8(puVar10 + 1, 0xFC);
                    W8(puVar10, 0xFC);
                }
                else
                {
                    int iVar6 = (int)((uint)U16(0x8009F870u + (uint)(iVar3 * 0x40 + iVar12) * 2) << 0x10) >> 0x15;
                    int iVar1 = iVar6 * 0x2000 + (int)(uVar8 * 0x20);
                    W8(puVar10, U8(puVar2 + (uint)iVar1 + 0xA0A));
                    W8(puVar10 + 1, U8(puVar2 + (uint)(uVar8 * 8) * 4 + (uint)(iVar6 * 0x800) * 4 + 0x285 * 4));
                    W8(puVar10 + 0x80, U8(puVar2 + (uint)iVar1 + 0x140A));
                    W8(puVar10 + 0x81, U8(puVar2 + (uint)(uVar8 * 8) * 4 + (uint)(iVar6 * 0x800) * 4 + 0x505 * 4));
                }
                iVar12 = iVar12 + 1;
                puVar4 = puVar10 + 2;
            } while (iVar12 < 0x40);
            iVar3 = iVar3 + 1;
            puVar4 = puVar10 + 0x82;
        } while (iVar3 < 0x40);
        return;
    }
}
