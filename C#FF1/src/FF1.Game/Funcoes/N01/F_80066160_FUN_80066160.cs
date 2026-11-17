// PS1 0x80066160  FUN_80066160
// Traduzido de: referencia/GAME/80066160_FUN_80066160.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// 0x80093DB8 lido com lw e sra 9 (offset vertical animado); 0x8008D490 com lhu
// (sll 16 / sra 21, +0x100); 0x8008D4C8 e 0x8008D4CC com lbu/lw; 0x8008D4D0 com lw.
// Cursor OT: +0x24 (G4), +0x14 (Sprt) x3, +0xC (DrawMode) e +0x18 (F4).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80066160)]
    public static void FUN_80066160()
    {
        ushort uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        uint uVar5;
        sbyte cVar6;
        byte bVar7;
        byte bVar8;
        short sVar9;
        ushort uVar10;
        int iVar11;

        iVar2 = S32(0x8008D4B0);
        iVar3 = ((S32(0x80093DB8) >> 9) + 0x40) + S32(0x8008D4D0);
        iVar11 = iVar3 + -0x100;
        if (0 < iVar11)
        {
            iVar11 = 0;
        }
        if (0 < (iVar3 + -0x80))
        {
            cVar6 = (sbyte)(((sbyte)U32(0x8008D4C8)) << 3);
            bVar8 = (byte)(((byte)(U32(0x8008D4C8) >> 2)) & 0xF8);
            bVar7 = (byte)(((byte)(U32(0x8008D4C8) >> 7)) & 0xF8);
            W32(0x8008D4B0, S32(0x8008D4B0) + 0x24);
            SetPolyG4((uint)iVar2);
            W8((uint)(iVar2 + 4), (byte)0);
            W8((uint)(iVar2 + 5), (byte)0);
            W8((uint)(iVar2 + 6), (byte)0);
            W8((uint)(iVar2 + 0xC), (byte)0);
            W8((uint)(iVar2 + 0xD), (byte)0);
            W8((uint)(iVar2 + 0xE), (byte)0);
            W8((uint)(iVar2 + 0x14), cVar6);
            W8((uint)(iVar2 + 0x15), bVar8);
            W8((uint)(iVar2 + 0x16), bVar7);
            W8((uint)(iVar2 + 0x1C), cVar6);
            W8((uint)(iVar2 + 0x1D), bVar8);
            W8((uint)(iVar2 + 0x1E), bVar7);
            W16((uint)(iVar2 + 8), (ushort)0);
            W16((uint)(iVar2 + 0xA), (short)iVar11);
            W16((uint)(iVar2 + 0x10), (ushort)0x140);
            W16((uint)(iVar2 + 0x12), (short)iVar11);
            W16((uint)(iVar2 + 0x18), (ushort)0);
            uVar10 = (ushort)(iVar3 + -0x80);
            W16((uint)(iVar2 + 0x1A), uVar10);
            W16((uint)(iVar2 + 0x20), (ushort)0x140);
            W16((uint)(iVar2 + 0x22), uVar10);
            FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        }
        iVar2 = S32(0x8008D4B0);
        uVar5 = (uint)((((int)(((uint)U16(0x8008D490)) << 0x10)) >> 0x15) + 0x100);
        uVar1 = (ushort)(((ushort)uVar5) & 0xFF);
        cVar6 = (sbyte)(((int)(uVar5 & 0x100u)) >> 1);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
        SetSprt((uint)iVar2);
        W16((uint)(iVar2 + 0xE), (ushort)0x7C00);
        SetShadeTex((uint)iVar2, 1);
        W16((uint)(iVar2 + 8), uVar1 - 0x100);
        sVar9 = (short)(((short)iVar3) + -0x80);
        W16((uint)(iVar2 + 0xA), sVar9);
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
        W16((uint)(iVar2 + 0xA), sVar9);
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
        W16((uint)(iVar2 + 0xA), sVar9);
        W8((uint)(iVar2 + 0xC), (byte)0);
        W8((uint)(iVar2 + 0xD), cVar6);
        W16((uint)(iVar2 + 0x10), (ushort)0x100);
        W16((uint)(iVar2 + 0x12), (ushort)0x80);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        iVar2 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0xC);
        SetDrawMode((uint)iVar2, 1u, 0u, (ushort)0x8E, 0u);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        iVar2 = S32(0x8008D4B0);
        cVar6 = (sbyte)(((sbyte)U32(0x8008D4CC)) << 3);
        iVar4 = (int)(U32(0x8008D4CC) >> 2);
        iVar11 = (int)(U32(0x8008D4CC) >> 7);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x18);
        SetPolyF4((uint)iVar2);
        W8((uint)(iVar2 + 4), cVar6);
        W8((uint)(iVar2 + 5), ((byte)iVar4) & 0xF8);
        W8((uint)(iVar2 + 6), ((byte)iVar11) & 0xF8);
        W16((uint)(iVar2 + 8), (ushort)0);
        W16((uint)(iVar2 + 0xA), (ushort)0x100);
        W16((uint)(iVar2 + 0xC), (ushort)0x140);
        W16((uint)(iVar2 + 0xE), (ushort)0x100);
        W16((uint)(iVar2 + 0x10), (ushort)0);
        sVar9 = (short)(((short)iVar3) + -0x100);
        W16((uint)(iVar2 + 0x12), sVar9);
        W16((uint)(iVar2 + 0x14), (ushort)0x140);
        W16((uint)(iVar2 + 0x16), sVar9);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        return;
    }
}
