// PS1 0x80063100  FUN_80063100
// Traduzido de: referencia/GAME/80063100_FUN_80063100.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_8008d4b0 (cursor da OT: +0x24 G4, +0x18 F4, +0x28 o pacote final), DAT_8008d4b4
// (base da OT, FUN_80011e28/80011e40 recebem base + 0x1ffc), DAT_8009ad3e/DAT_800af4a8 e a
// tabela de 0xc bytes por variante em DAT_800a8768 (endereços consecutivos 8768/876c/8770/8772).
// Divisão de C:129 já protegida pelos traps do C (divisor 0 em C:122 e int.MinValue / -1
// em C:124), emitidos antes da divisão.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80063100)]
    public static void FUN_80063100(uint param_1, int param_2)
    {
        uint puVar1;   // uint*
        bool bVar2;
        short sVar3;
        short sVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        short sVar11;
        short sVar12;
        int iVar13;
        int iVar14;
        int iVar15;
        int local_30;

        iVar7 = S32(0x8008D4B0);
        iVar5 = (S16(0x8009AD3E + (uint)(S16(0x800AF4A8) * 2))) * 0xC;
        iVar10 = (((int)(((uint)(U16((uint)(param_2 + 0x48)))) << 0x10)) >> 0x12) << 0x10;
        local_30 = iVar10 >> 0x10;
        iVar9 = (((int)(((uint)(U16((uint)(param_2 + 0x46)))) << 0x10)) >> 0x12) << 0x10;
        iVar15 = iVar9 >> 0x10;
        iVar8 = (((int)(((uint)(U16((uint)(param_2 + 0x44)))) << 0x10)) >> 0x12) << 0x10;
        iVar14 = iVar8 >> 0x10;
        iVar6 = (((int)(((uint)(U16((uint)(param_2 + 0x42)))) << 0x10)) >> 0x12) << 0x10;
        bVar2 = local_30 < 0x81;
        iVar13 = iVar6 >> 0x10;
        if (!(bVar2))
        {
            local_30 = iVar10 >> 0x11;
            iVar15 = iVar9 >> 0x11;
            iVar14 = iVar8 >> 0x11;
            iVar13 = iVar6 >> 0x11;
        }
        sVar3 = (short)(param_1 >> 0x10);
        sVar11 = (short)(sVar3 + 2);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x24);
        SetPolyG4((uint)iVar7);
        if ((S16((uint)(param_2 + 0x34))) == 0x35)
        {
            if (bVar2)
            {
                W8((uint)(iVar7 + 4), (byte)0x80);
                W8((uint)(iVar7 + 5), (byte)0);
                W8((uint)(iVar7 + 6), (byte)0x80);
                W8((uint)(iVar7 + 0xC), (byte)0x80);
                W8((uint)(iVar7 + 0xD), (byte)0);
            }
            else
            {
                W8((uint)(iVar7 + 4), (byte)0);
                W8((uint)(iVar7 + 5), (byte)0x80);
                W8((uint)(iVar7 + 6), (byte)0x80);
                W8((uint)(iVar7 + 0xC), (byte)0);
                W8((uint)(iVar7 + 0xD), (byte)0x80);
            }
            W8((uint)(iVar7 + 0xE), (byte)0x80);
            W8((uint)(iVar7 + 0x14), (byte)0xFF);
            W8((uint)(iVar7 + 0x15), (byte)0x80);
            W8((uint)(iVar7 + 0x16), (byte)0xFF);
            W8((uint)(iVar7 + 0x1C), (byte)0xFF);
            W8((uint)(iVar7 + 0x1D), (byte)0x80);
            W8((uint)(iVar7 + 0x1E), (byte)0xFF);
        }
        else
        {
            if (bVar2)
            {
                W8((uint)(iVar7 + 4), (byte)0x80);
                W8((uint)(iVar7 + 5), (byte)0);
                W8((uint)(iVar7 + 6), (byte)0);
                W8((uint)(iVar7 + 0xC), (byte)0x80);
                W8((uint)(iVar7 + 0xD), (byte)0);
            }
            else
            {
                W8((uint)(iVar7 + 4), (byte)0);
                W8((uint)(iVar7 + 5), (byte)0x80);
                W8((uint)(iVar7 + 6), (byte)0);
                W8((uint)(iVar7 + 0xC), (byte)0);
                W8((uint)(iVar7 + 0xD), (byte)0x80);
            }
            W8((uint)(iVar7 + 0xE), (byte)0);
            W8((uint)(iVar7 + 0x14), (byte)0xFF);
            W8((uint)(iVar7 + 0x15), (byte)0xFF);
            W8((uint)(iVar7 + 0x16), (byte)0x80);
            W8((uint)(iVar7 + 0x1C), (byte)0xFF);
            W8((uint)(iVar7 + 0x1D), (byte)0xFF);
            W8((uint)(iVar7 + 0x1E), (byte)0x80);
        }
        sVar12 = (short)param_1;
        W16((uint)(iVar7 + 8), sVar12);
        W16((uint)(iVar7 + 0xA), sVar11);
        W16((uint)(iVar7 + 0x10), sVar12);
        W16((uint)(iVar7 + 0x12), sVar3 + 6);
        sVar4 = (short)(sVar12 + ((short)iVar14));
        W16((uint)(iVar7 + 0x18), sVar4);
        W16((uint)(iVar7 + 0x1A), sVar11);
        W16((uint)(iVar7 + 0x20), sVar4);
        W16((uint)(iVar7 + 0x22), sVar3 + 6);
        FUN_80011e40((uint)(S32(0x8008D4B4) + 0x1FFC), (uint)iVar7);
        iVar6 = S32(0x8008D4B0);
        iVar7 = iVar15 - iVar13;
        if (iVar7 < 0)
        {
            iVar7 = -iVar7;
        }
        if (0 < iVar7)
        {
            iVar8 = (iVar14 - iVar13) * 0xFF;
            if (iVar8 < 0)
            {
                iVar8 = (iVar14 - iVar13) * -0xFF;
            }
            if (iVar7 == 0)
            {
                trap(0x1C00u);
            }
            if ((iVar7 == -1) && ((uint)iVar8 == 0x80000000u))
            {
                trap(0x1800u);
            }
            W32(0x8008D4B0, S32(0x8008D4B0) + 0x18);
            SetPolyF4((uint)iVar6);
            W8((uint)(iVar6 + 4), (sbyte)(iVar8 / iVar7));
            W8((uint)(iVar6 + 5), (byte)0);
            W8((uint)(iVar6 + 6), (byte)0);
            sVar4 = (short)(sVar12 + ((short)iVar14));
            W16((uint)(iVar6 + 8), sVar4);
            W16((uint)(iVar6 + 0xA), sVar11);
            W16((uint)(iVar6 + 0xC), sVar4);
            W16((uint)(iVar6 + 0xE), sVar3 + 6);
            sVar4 = (short)(sVar12 + ((short)iVar15));
            W16((uint)(iVar6 + 0x10), sVar4);
            W16((uint)(iVar6 + 0x12), sVar11);
            W16((uint)(iVar6 + 0x14), sVar4);
            W16((uint)(iVar6 + 0x16), sVar3 + 6);
            FUN_80011e40((uint)(S32(0x8008D4B4) + 0x1FFC), (uint)iVar6);
        }
        iVar7 = S32(0x8008D4B0);
        puVar1 = (uint)(S32(0x8008D4B0) + 4);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x28);
        W32(puVar1, 0x2D808080u);
        W32((uint)(iVar7 + 0xC), (U32(0x800A8768 + (uint)iVar5)) & 0xFFFFFFFEu);
        W32((uint)(iVar7 + 0x14), U32(0x800A876C + (uint)iVar5));
        W16((uint)(iVar7 + 0x1C), U16(0x800A8770 + (uint)iVar5));
        W16((uint)(iVar7 + 0x24), U16(0x800A8772 + (uint)iVar5));
        W16((uint)(iVar7 + 8), sVar12);
        W16((uint)(iVar7 + 0xA), sVar3);
        W16((uint)(iVar7 + 0x10), sVar12 + ((short)local_30));
        W16((uint)(iVar7 + 0x12), sVar3);
        W16((uint)(iVar7 + 0x18), sVar12);
        W16((uint)(iVar7 + 0x1A), sVar3 + 0xB);
        W16((uint)(iVar7 + 0x20), sVar12 + ((short)local_30));
        W16((uint)(iVar7 + 0x22), sVar3 + 0xB);
        FUN_80011e28((uint)(S32(0x8008D4B4) + 0x1FFC), (uint)iVar7, 0x9000000u);
        return;
    }
}
