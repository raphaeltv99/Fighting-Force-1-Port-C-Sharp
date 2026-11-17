// PS1 0x80064150  FUN_80064150
// Traduzido de: referencia/GAME/80064150_FUN_80064150.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80064150)]
    public static void FUN_80064150()
    {
        uint uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        uint puVar9;   // byte*
        uint puVar10;   // byte*
        int iVar11;
        int iVar12;
        uint uVar13;
        uint uVar14;
        int iVar15;

// Metades altas: DAT_8008d4a4._2_2_ em 0x8008D4A6, DAT_8008d4a8._2_2_ em 0x8008D4AA e
        // DAT_8008d4ac._2_2_ em 0x8008D4AE; o assembly usa lh (com sinal).
        puVar9 = 0x800A1990u;
        uVar13 = (uint)S16(0x8008D4A6);
        iVar11 = S16(0x8008D4AA);
        uVar14 = (uint)S16(0x8008D4AE);
        uVar1 = (uint)(((int)(((uint)U16(0x8008D490)) << 0x10)) >> 0x15);
        iVar4 = S16(0x800802D0 + (uVar1 & 0x7FFu) * 2);
        iVar3 = S16(0x800802D0 + ((uVar1 + 0x200u) & 0x7FFu) * 2);
        if ((S32(0x8008D4C4) & 1) != 0)
        {
            puVar9 = 0x800A1AD0u;
        }
        iVar12 = 1;
        do
        {
            iVar2 = iVar12 + (S32(0x8008D4C4) & 1);
            iVar15 = (iVar11 << 8) / iVar2;
            if (iVar2 == 0)
            {
                trap(0x1C00u);
            }
            if ((iVar2 == -1) && ((uint)(iVar11 << 8) == 0x80000000u))
            {
                trap(0x1800u);
            }
            iVar7 = (iVar15 * (((iVar3 * -0xA0) + (iVar4 * -0x100)) >> 0xF)) >> 8;
            iVar5 = (iVar15 * (((iVar3 * 0x100) + (iVar4 * -0xA0)) >> 0xF)) >> 8;
            iVar8 = (int)(((uint)iVar7 + (~uVar13)) * 0x10000u);
            iVar6 = (int)(((uint)iVar5 + (~uVar14)) * 0x10000u);
            iVar2 = 0x140;
            do
            {
                puVar10 = puVar9;
                W8(puVar10, U8(0x800A3290 + ((uint)(iVar8 >> 0x17) & 0x7Fu) + ((uint)(iVar6 >> 0x10) & 0x3F80u)));
                iVar8 = iVar8 + ((((((iVar15 * (((iVar3 * 0xA0) + (iVar4 * -0x100)) >> 0xF)) >> 8) - iVar7) * 0x4000) / 0xA0) * 2);
                iVar2 = iVar2 + -1;
                iVar6 = iVar6 + ((((((iVar15 * (((iVar4 * 0xA0) + (iVar3 * 0x100)) >> 0xF)) >> 8) - iVar5) * 0x4000) / 0xA0) * 2);
                puVar9 = puVar10 + 1;
            } while (iVar2 != 0);
            iVar12 = iVar12 + 2;
            puVar9 = puVar10 + 0x141;
        } while (iVar12 < 0x14);
        return;
    }
}
