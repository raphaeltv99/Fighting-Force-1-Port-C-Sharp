// PS1 0x800664F0  FUN_800664f0
// Traduzido de: referencia/GAME/800664F0_FUN_800664f0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// 0x8008D4D0 com lw na condicao (blez, com sinal) e lhu nos campos Y; 0x8008D490
// com lhu + srl 5 + andi 0xFF; 0x8008D4C8 com lbu/lw. Cursor OT: +0x24 (G4),
// +0x14 (Sprt) x3 e +0xC (DrawMode).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800664F0)]
    public static void FUN_800664f0()
    {
        int iVar1;
        ushort sVar2;
        ushort sVar3;
        byte bVar4;
        ushort uVar5;
        byte bVar6;
        sbyte cVar7;

        iVar1 = S32(0x8008D4B0);
        if (0 < (S32(0x8008D4D0) + -0x80))
        {
            cVar7 = (sbyte)(((sbyte)U32(0x8008D4C8)) << 3);
            bVar6 = (byte)(((byte)(U32(0x8008D4C8) >> 2)) & 0xF8);
            bVar4 = (byte)(((byte)(U32(0x8008D4C8) >> 7)) & 0xF8);
            W32(0x8008D4B0, S32(0x8008D4B0) + 0x24);
            SetPolyG4((uint)iVar1);
            W8((uint)(iVar1 + 4), (byte)0);
            W8((uint)(iVar1 + 5), (byte)0);
            W8((uint)(iVar1 + 6), (byte)0);
            W8((uint)(iVar1 + 0xC), (byte)0);
            W8((uint)(iVar1 + 0xD), (byte)0);
            W8((uint)(iVar1 + 0xE), (byte)0);
            W8((uint)(iVar1 + 0x14), cVar7);
            W8((uint)(iVar1 + 0x15), bVar6);
            W8((uint)(iVar1 + 0x16), bVar4);
            W8((uint)(iVar1 + 0x1C), cVar7);
            W8((uint)(iVar1 + 0x1D), bVar6);
            W8((uint)(iVar1 + 0x1E), bVar4);
            W16((uint)(iVar1 + 8), (ushort)0);
            sVar2 = U16(0x8008D4D0);
            sVar3 = (ushort)(U16(0x8008D4D0) + 0xFF00);
            W16((uint)(iVar1 + 0xA), sVar3);
            W16((uint)(iVar1 + 0x10), (ushort)0x140);
            W16((uint)(iVar1 + 0x12), sVar3);
            W16((uint)(iVar1 + 0x18), (ushort)0);
            W16((uint)(iVar1 + 0x1A), (ushort)(sVar2 + 0xFF80));
            W16((uint)(iVar1 + 0x20), (ushort)0x140);
            W16((uint)(iVar1 + 0x22), (ushort)(sVar2 + 0xFF80));
            FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar1);
        }
        iVar1 = S32(0x8008D4B0);
        uVar5 = (ushort)((U16(0x8008D490) >> 5) & 0xFF);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
        SetSprt((uint)iVar1);
        W16((uint)(iVar1 + 0xE), (ushort)0x7C00);
        SetShadeTex((uint)iVar1, 1);
        W16((uint)(iVar1 + 8), uVar5 - 0x100);
        W16((uint)(iVar1 + 0xA), (ushort)(U16(0x8008D4D0) + 0xFF80));
        W8((uint)(iVar1 + 0xC), (byte)0);
        W8((uint)(iVar1 + 0xD), (byte)0);
        W16((uint)(iVar1 + 0x10), (ushort)0x100);
        W16((uint)(iVar1 + 0x12), (ushort)0x100);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar1);
        iVar1 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
        SetSprt((uint)iVar1);
        W16((uint)(iVar1 + 0xE), (ushort)0x7C00);
        SetShadeTex((uint)iVar1, 1);
        W16((uint)(iVar1 + 8), uVar5);
        W16((uint)(iVar1 + 0xA), (ushort)(U16(0x8008D4D0) + 0xFF80));
        W8((uint)(iVar1 + 0xC), (byte)0);
        W8((uint)(iVar1 + 0xD), (byte)0);
        W16((uint)(iVar1 + 0x10), (ushort)0x100);
        W16((uint)(iVar1 + 0x12), (ushort)0x100);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar1);
        iVar1 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
        SetSprt((uint)iVar1);
        W16((uint)(iVar1 + 0xE), (ushort)0x7C00);
        SetShadeTex((uint)iVar1, 1);
        W16((uint)(iVar1 + 8), uVar5 + 0x100);
        W16((uint)(iVar1 + 0xA), (ushort)(U16(0x8008D4D0) + 0xFF80));
        W8((uint)(iVar1 + 0xC), (byte)0);
        W8((uint)(iVar1 + 0xD), (byte)0);
        W16((uint)(iVar1 + 0x10), (ushort)0x100);
        W16((uint)(iVar1 + 0x12), (ushort)0x100);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar1);
        iVar1 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0xC);
        SetDrawMode((uint)iVar1, 1u, 0u, (ushort)0x8E, 0u);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar1);
        return;
    }
}
