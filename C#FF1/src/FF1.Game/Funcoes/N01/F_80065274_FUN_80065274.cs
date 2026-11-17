// PS1 0x80065274  FUN_80065274
// Traduzido de: referencia/GAME/80065274_FUN_80065274.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// g_level 0x80093D58 lido com lw: niveis 8 e 9 deslocam as barras (iVar9 +0x18, iVar10 -0xE8).
// 0x8008D4D0 e 0x8008D4C8 lidos com lw; o primeiro byte de 0x8008D4C8 vem de lbu (sll 3).
// 0x8008D490 lido com lhu: sll 16, sra 21, +0xA0 (posicao das tres sprites).
// Cursor OT DAT_8008D4B0: +0x24 (G4), +0x18 (F4), +0x14 (Sprt) x3 e +0xC (DrawMode).
// FUN_80011e40 recebe DAT_8008D4B4 direto (sem +0x1FFC).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80065274)]
    public static void FUN_80065274()
    {
        ushort uVar1;
        int iVar2;
        uint uVar3;
        byte bVar4;
        byte bVar5;
        sbyte cVar6;
        short sVar7;
        ushort uVar8;
        int iVar9;
        int iVar10;

        iVar2 = S32(0x8008D4B0);
        iVar10 = S32(0x8008D4D0) + -0x100;
        iVar9 = S32(0x8008D4D0);
        if (((uint)S32(Enderecos.g_level) - 8u) < 2u)
        {
            iVar9 = S32(0x8008D4D0) + 0x18;
            iVar10 = S32(0x8008D4D0) + -0xE8;
        }
        if (0 < iVar10)
        {
            iVar10 = 0;
        }
        if (0 < (iVar9 + -0x80))
        {
            cVar6 = (sbyte)(((sbyte)U32(0x8008D4C8)) << 3);
            bVar5 = (byte)(((byte)(U32(0x8008D4C8) >> 2)) & 0xF8);
            bVar4 = (byte)(((byte)(U32(0x8008D4C8) >> 7)) & 0xF8);
            W32(0x8008D4B0, S32(0x8008D4B0) + 0x24);
            SetPolyG4((uint)iVar2);
            W8((uint)(iVar2 + 4), (byte)0);
            W8((uint)(iVar2 + 5), (byte)0);
            W8((uint)(iVar2 + 6), (byte)0);
            W8((uint)(iVar2 + 0xC), (byte)0);
            W8((uint)(iVar2 + 0xD), (byte)0);
            W8((uint)(iVar2 + 0xE), (byte)0);
            W8((uint)(iVar2 + 0x14), cVar6);
            W8((uint)(iVar2 + 0x15), bVar5);
            W8((uint)(iVar2 + 0x16), bVar4);
            W8((uint)(iVar2 + 0x1C), cVar6);
            W8((uint)(iVar2 + 0x1D), bVar5);
            W8((uint)(iVar2 + 0x1E), bVar4);
            W16((uint)(iVar2 + 8), (ushort)0);
            W16((uint)(iVar2 + 0xA), (short)iVar10);
            W16((uint)(iVar2 + 0x10), (ushort)0x140);
            W16((uint)(iVar2 + 0x12), (short)iVar10);
            W16((uint)(iVar2 + 0x18), (ushort)0);
            uVar8 = (ushort)(iVar9 + -0x80);
            W16((uint)(iVar2 + 0x1A), uVar8);
            W16((uint)(iVar2 + 0x20), (ushort)0x140);
            W16((uint)(iVar2 + 0x22), uVar8);
            FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        }
        iVar2 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x18);
        SetPolyF4((uint)iVar2);
        W8((uint)(iVar2 + 4), (byte)0);
        W8((uint)(iVar2 + 5), (byte)0);
        W8((uint)(iVar2 + 6), (byte)0);
        W16((uint)(iVar2 + 8), (ushort)0);
        sVar7 = (short)iVar9;
        W16((uint)(iVar2 + 0xA), sVar7);
        W16((uint)(iVar2 + 0xC), (ushort)0x140);
        W16((uint)(iVar2 + 0xE), sVar7);
        W16((uint)(iVar2 + 0x10), (ushort)0);
        W16((uint)(iVar2 + 0x12), (ushort)0x100);
        W16((uint)(iVar2 + 0x14), (ushort)0x140);
        W16((uint)(iVar2 + 0x16), (ushort)0x100);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        iVar2 = S32(0x8008D4B0);
        uVar3 = (uint)((((int)(((uint)U16(0x8008D490)) << 0x10)) >> 0x15) + 0xA0);
        uVar1 = (ushort)(((ushort)uVar3) & 0xFF);
        cVar6 = (sbyte)(((int)(uVar3 & 0x100u)) >> 1);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
        SetSprt((uint)iVar2);
        W16((uint)(iVar2 + 0xE), (ushort)0x7C00);
        SetShadeTex((uint)iVar2, 1);
        W16((uint)(iVar2 + 8), uVar1 - 0x100);
        sVar7 = (short)(sVar7 + -0x80);
        W16((uint)(iVar2 + 0xA), sVar7);
        W8((uint)(iVar2 + 0xC), (byte)0);
        W8((uint)(iVar2 + 0xD), cVar6);
        W16((uint)(iVar2 + 0x10), (ushort)0x100);
        W16((uint)(iVar2 + 0x12), (ushort)0x80);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        iVar2 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
        SetSprt((uint)iVar2);
        W16((uint)(iVar2 + 0xE), (ushort)0x7C00);
        SetShadeTex((uint)iVar2, 1);
        W16((uint)(iVar2 + 8), uVar1);
        W16((uint)(iVar2 + 0xA), sVar7);
        W8((uint)(iVar2 + 0xC), (byte)0);
        W8((uint)(iVar2 + 0xD), -0x80 - cVar6);
        W16((uint)(iVar2 + 0x10), (ushort)0x100);
        W16((uint)(iVar2 + 0x12), (ushort)0x80);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        iVar2 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
        SetSprt((uint)iVar2);
        W16((uint)(iVar2 + 0xE), (ushort)0x7C00);
        SetShadeTex((uint)iVar2, 1);
        W16((uint)(iVar2 + 8), uVar1 + 0x100);
        W16((uint)(iVar2 + 0xA), sVar7);
        W8((uint)(iVar2 + 0xC), (byte)0);
        W8((uint)(iVar2 + 0xD), cVar6);
        W16((uint)(iVar2 + 0x10), (ushort)0x100);
        W16((uint)(iVar2 + 0x12), (ushort)0x80);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        iVar2 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0xC);
        SetDrawMode((uint)iVar2, 1u, 0u, (ushort)0x8E, 0u);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        return;
    }
}
