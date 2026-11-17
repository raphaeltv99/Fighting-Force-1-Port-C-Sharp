// PS1 0x8006351C  FUN_8006351c
// Traduzido de: referencia/GAME/8006351C_FUN_8006351c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_8008d4b0 (cursor da OT: +0x24 G4 e +0x18 F4), DAT_8008d4b4 (base da OT,
// FUN_80011e40 recebe base + 0x1ffc), DAT_8009ad3e e DAT_800af4a8.
// Quadro(72) cobre o frame inteiro (addiu sp,sp,-72): local_38 em sp+0x10, local_34 em
// sp+0x14 e local_30 em sp+0x18 (sw zero,0x18(sp)); &local_38 (addiu a0,sp,16 em 80063818)
// é o primeiro argumento de FUN_80012390.
// FUN_80012390 no C# declarada com 2 parâmetros: o terceiro argumento (a2 = 0 no assembly)
// não é usado pela função portada.
// Divisão de C:128 já protegida pelos traps do C (divisor 0 em C:121 e int.MinValue / -1
// em C:123), emitidos antes da divisão.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006351C)]
    public static void FUN_8006351c(uint param_1, int param_2)
    {
        using var quadro = new Quadro(72);   // local_38 +0x10, local_34 +0x14, local_30 +0x18
        bool bVar1;
        short sVar2;
        short sVar3;
        short sVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        short sVar10;
        int iVar11;
        int iVar12;
        int iVar13;
        int iVar14;

iVar5 = S32(0x8008D4B0);
        iVar9 = (((int)(((uint)(U16((uint)(param_2 + 0x48)))) << 0x10)) >> 0x12) << 0x10;
        iVar14 = iVar9 >> 0x10;
        iVar8 = (((int)(((uint)(U16((uint)(param_2 + 0x46)))) << 0x10)) >> 0x12) << 0x10;
        iVar13 = iVar8 >> 0x10;
        iVar7 = (((int)(((uint)(U16((uint)(param_2 + 0x44)))) << 0x10)) >> 0x12) << 0x10;
        iVar12 = iVar7 >> 0x10;
        iVar6 = (((int)(((uint)(U16((uint)(param_2 + 0x42)))) << 0x10)) >> 0x12) << 0x10;
        bVar1 = iVar14 < 0x81;
        iVar11 = iVar6 >> 0x10;
        if (!(bVar1))
        {
            iVar14 = iVar9 >> 0x11;
            iVar13 = iVar8 >> 0x11;
            iVar12 = iVar7 >> 0x11;
            iVar11 = iVar6 >> 0x11;
        }
        W32(quadro.Endereco + 0x10, param_1 & 0xFFFFu);
        W32(quadro.Endereco + 0x14, ((int)param_1) >> 0x10);
        W32(quadro.Endereco + 0x18, 0u);
        sVar2 = (short)(param_1 >> 0x10);
        sVar10 = (short)(sVar2 + 2);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x24);
        SetPolyG4((uint)iVar5);
        if ((S16((uint)(param_2 + 0x34))) == 0x35)
        {
            if (bVar1)
            {
                W8((uint)(iVar5 + 4), (byte)0x80);
                W8((uint)(iVar5 + 5), (byte)0);
                W8((uint)(iVar5 + 6), (byte)0x80);
                W8((uint)(iVar5 + 0xC), (byte)0x80);
                W8((uint)(iVar5 + 0xD), (byte)0);
            }
            else
            {
                W8((uint)(iVar5 + 4), (byte)0);
                W8((uint)(iVar5 + 5), (byte)0x80);
                W8((uint)(iVar5 + 6), (byte)0x80);
                W8((uint)(iVar5 + 0xC), (byte)0);
                W8((uint)(iVar5 + 0xD), (byte)0x80);
            }
            W8((uint)(iVar5 + 0xE), (byte)0x80);
            W8((uint)(iVar5 + 0x14), (byte)0xFF);
            W8((uint)(iVar5 + 0x15), (byte)0x80);
            W8((uint)(iVar5 + 0x16), (byte)0xFF);
            W8((uint)(iVar5 + 0x1C), (byte)0xFF);
            W8((uint)(iVar5 + 0x1D), (byte)0x80);
            W8((uint)(iVar5 + 0x1E), (byte)0xFF);
        }
        else
        {
            if (bVar1)
            {
                W8((uint)(iVar5 + 4), (byte)0x80);
                W8((uint)(iVar5 + 5), (byte)0);
                W8((uint)(iVar5 + 6), (byte)0);
                W8((uint)(iVar5 + 0xC), (byte)0x80);
                W8((uint)(iVar5 + 0xD), (byte)0);
            }
            else
            {
                W8((uint)(iVar5 + 4), (byte)0);
                W8((uint)(iVar5 + 5), (byte)0x80);
                W8((uint)(iVar5 + 6), (byte)0);
                W8((uint)(iVar5 + 0xC), (byte)0);
                W8((uint)(iVar5 + 0xD), (byte)0x80);
            }
            W8((uint)(iVar5 + 0xE), (byte)0);
            W8((uint)(iVar5 + 0x14), (byte)0xFF);
            W8((uint)(iVar5 + 0x15), (byte)0xFF);
            W8((uint)(iVar5 + 0x16), (byte)0x80);
            W8((uint)(iVar5 + 0x1C), (byte)0xFF);
            W8((uint)(iVar5 + 0x1D), (byte)0xFF);
            W8((uint)(iVar5 + 0x1E), (byte)0x80);
        }
        sVar4 = (short)param_1;
        W16((uint)(iVar5 + 8), sVar4);
        W16((uint)(iVar5 + 0xA), sVar10);
        W16((uint)(iVar5 + 0x10), sVar4);
        W16((uint)(iVar5 + 0x12), sVar2 + 6);
        sVar3 = (short)(sVar4 - ((short)iVar12));
        W16((uint)(iVar5 + 0x18), sVar3);
        W16((uint)(iVar5 + 0x1A), sVar10);
        W16((uint)(iVar5 + 0x20), sVar3);
        W16((uint)(iVar5 + 0x22), sVar2 + 6);
        FUN_80011e40((uint)(S32(0x8008D4B4) + 0x1FFC), (uint)iVar5);
        iVar6 = S32(0x8008D4B0);
        iVar5 = iVar13 - iVar11;
        if (iVar5 < 0)
        {
            iVar5 = -iVar5;
        }
        if (0 < iVar5)
        {
            iVar7 = (iVar12 - iVar11) * 0xFF;
            if (iVar7 < 0)
            {
                iVar7 = (iVar12 - iVar11) * -0xFF;
            }
            if (iVar5 == 0)
            {
                trap(0x1C00u);
            }
            if ((iVar5 == -1) && ((uint)iVar7 == 0x80000000u))
            {
                trap(0x1800u);
            }
            W32(0x8008D4B0, S32(0x8008D4B0) + 0x18);
            SetPolyF4((uint)iVar6);
            W8((uint)(iVar6 + 4), (sbyte)(iVar7 / iVar5));
            W8((uint)(iVar6 + 5), (byte)0);
            W8((uint)(iVar6 + 6), (byte)0);
            sVar3 = (short)(sVar4 - ((short)iVar12));
            W16((uint)(iVar6 + 8), sVar3);
            W16((uint)(iVar6 + 0xA), sVar10);
            W16((uint)(iVar6 + 0xC), sVar3);
            W16((uint)(iVar6 + 0xE), sVar2 + 6);
            sVar4 = (short)(sVar4 - ((short)iVar13));
            W16((uint)(iVar6 + 0x10), sVar4);
            W16((uint)(iVar6 + 0x12), sVar10);
            W16((uint)(iVar6 + 0x14), sVar4);
            W16((uint)(iVar6 + 0x16), sVar2 + 6);
            FUN_80011e40((uint)(S32(0x8008D4B4) + 0x1FFC), (uint)iVar6);
        }
        for (iVar14 = iVar14 >> 3; 0 < iVar14; iVar14 = iVar14 + -1)
        {
            W32(quadro.Endereco + 0x10, U32(quadro.Endereco + 0x10) - 8u);
            FUN_80012390(quadro.Endereco + 0x10, (int)(S16(0x8009AD3E + (uint)(S16(0x800AF4A8) * 2))));
        }
        return;
    }
}
