// PS1 0x8006494C  FUN_8006494c
// Traduzido de: referencia/GAME/8006494C_FUN_8006494c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_8008d490 (largura do fade, lida como U16 e deslocada 0x10), DAT_8008d4b0
// (cursor da OT: +0x24 G4, +0x14 sprites, +0xc DrawMode), DAT_8008d4b4 (base passada direto
// à FUN_80011e40, sem o +0x1ffc usado em outras funções), DAT_8008d4c8 e DAT_8008d4d0
// (deslocamento vertical, deslocado em 0x80/0x84 no nível 4) e g_level (Enderecos.g_level).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006494C)]
    public static void FUN_8006494c()
    {
        ushort uVar1;
        int iVar2;
        short sVar3;
        uint uVar4;
        byte bVar5;
        byte bVar6;
        sbyte cVar7;
        int iVar8;
        int iVar9;

        iVar2 = S32(0x8008D4B0);
        iVar8 = S32(0x8008D4D0) + -0x80;
        iVar9 = S32(0x8008D4D0);
        if (S32(Enderecos.g_level) == 4)
        {
            iVar9 = S32(0x8008D4D0) + 0x84;
            iVar8 = S32(0x8008D4D0) + 4;
        }
        if (0 < iVar8)
        {
            cVar7 = (sbyte)(((sbyte)U32(0x8008D4C8)) << 3);
            bVar6 = (byte)(((byte)(U32(0x8008D4C8) >> 2)) & 0xF8);
            bVar5 = (byte)(((byte)(U32(0x8008D4C8) >> 7)) & 0xF8);
            W32(0x8008D4B0, S32(0x8008D4B0) + 0x24);
            SetPolyG4((uint)iVar2);
            W8((uint)(iVar2 + 4), (byte)0);
            W8((uint)(iVar2 + 5), (byte)0);
            W8((uint)(iVar2 + 6), (byte)0);
            W8((uint)(iVar2 + 0xC), (byte)0);
            W8((uint)(iVar2 + 0xD), (byte)0);
            W8((uint)(iVar2 + 0xE), (byte)0);
            W8((uint)(iVar2 + 0x14), cVar7);
            W8((uint)(iVar2 + 0x15), bVar6);
            W8((uint)(iVar2 + 0x16), bVar5);
            W8((uint)(iVar2 + 0x1C), cVar7);
            W8((uint)(iVar2 + 0x1D), bVar6);
            W8((uint)(iVar2 + 0x1E), bVar5);
            W16((uint)(iVar2 + 8), (ushort)0);
            sVar3 = (short)(((short)iVar9) + -0x120);
            W16((uint)(iVar2 + 0xA), sVar3);
            W16((uint)(iVar2 + 0x10), (ushort)0x140);
            W16((uint)(iVar2 + 0x12), sVar3);
            W16((uint)(iVar2 + 0x18), (ushort)0);
            W16((uint)(iVar2 + 0x1A), (short)iVar8);
            W16((uint)(iVar2 + 0x20), (ushort)0x140);
            W16((uint)(iVar2 + 0x22), (short)iVar8);
            FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        }
        iVar2 = S32(0x8008D4B0);
        uVar4 = (uint)((((int)(((uint)U16(0x8008D490)) << 0x10)) >> 0x15) + 0xA0);
        uVar1 = (ushort)(((ushort)uVar4) & 0xFF);
        cVar7 = (sbyte)(((int)(uVar4 & 0x100u)) >> 1);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
        SetSprt((uint)iVar2);
        W16((uint)(iVar2 + 0xE), (ushort)0x7C00);
        SetShadeTex((uint)iVar2, 1);
        W16((uint)(iVar2 + 8), uVar1 - 0x100);
        sVar3 = (short)(((short)iVar9) + -0x80);
        W16((uint)(iVar2 + 0xA), sVar3);
        W8((uint)(iVar2 + 0xC), (byte)0);
        W8((uint)(iVar2 + 0xD), cVar7);
        W16((uint)(iVar2 + 0x10), (ushort)0x100);
        W16((uint)(iVar2 + 0x12), (ushort)0x80);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        iVar2 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
        SetSprt((uint)iVar2);
        W16((uint)(iVar2 + 0xE), (ushort)0x7C00);
        SetShadeTex((uint)iVar2, 1);
        W16((uint)(iVar2 + 8), uVar1);
        W16((uint)(iVar2 + 0xA), sVar3);
        W8((uint)(iVar2 + 0xC), (byte)0);
        W8((uint)(iVar2 + 0xD), -0x80 - cVar7);
        W16((uint)(iVar2 + 0x10), (ushort)0x100);
        W16((uint)(iVar2 + 0x12), (ushort)0x80);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        iVar2 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
        SetSprt((uint)iVar2);
        W16((uint)(iVar2 + 0xE), (ushort)0x7C00);
        SetShadeTex((uint)iVar2, 1);
        W16((uint)(iVar2 + 8), uVar1 + 0x100);
        W16((uint)(iVar2 + 0xA), sVar3);
        W8((uint)(iVar2 + 0xC), (byte)0);
        W8((uint)(iVar2 + 0xD), cVar7);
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
