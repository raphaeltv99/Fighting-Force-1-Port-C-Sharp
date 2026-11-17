// PS1 0x800655C0  FUN_800655c0
// Traduzido de: referencia/GAME/800655C0_FUN_800655c0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// 0x8008D490 lido com lhu: sll 16, sra 21, +0xA0, andi 0xFF (posicao X das sprites);
// o andi 0xFF torna equivalente o deslocamento logico usado aqui.
// 0x8008D4D0: campo Y das sprites vem de lhu (bits baixos, subtracao em 16 bits); a
// condicao usa lw (palavra) com blez (comparacao com sinal).
// Cursor OT DAT_8008D4B0: +0x14 (Sprt) x6 e +0xC (DrawMode); FUN_80011e40 sem +0x1FFC.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800655C0)]
    public static void FUN_800655c0()
    {
        ushort uVar1;
        int iVar2;

        iVar2 = S32(0x8008D4B0);
        uVar1 = (ushort)(((U16(0x8008D490) >> 5) + 0xA0) & 0xFF);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
        SetSprt((uint)iVar2);
        W16((uint)(iVar2 + 0xE), (ushort)0x7C00);
        SetShadeTex((uint)iVar2, 1);
        W16((uint)(iVar2 + 8), uVar1 - 0x100);
        W16((uint)(iVar2 + 0xA), (ushort)(U16(0x8008D4D0) + 0xFF80));
        W8((uint)(iVar2 + 0xC), (byte)0);
        W8((uint)(iVar2 + 0xD), (byte)0x80);
        W16((uint)(iVar2 + 0x10), (ushort)0x100);
        W16((uint)(iVar2 + 0x12), (ushort)0x80);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        iVar2 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
        SetSprt((uint)iVar2);
        W16((uint)(iVar2 + 0xE), (ushort)0x7C00);
        SetShadeTex((uint)iVar2, 1);
        W16((uint)(iVar2 + 8), uVar1);
        W16((uint)(iVar2 + 0xA), (ushort)(U16(0x8008D4D0) + 0xFF80));
        W8((uint)(iVar2 + 0xC), (byte)0);
        W8((uint)(iVar2 + 0xD), (byte)0x80);
        W16((uint)(iVar2 + 0x10), (ushort)0x100);
        W16((uint)(iVar2 + 0x12), (ushort)0x80);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        iVar2 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
        SetSprt((uint)iVar2);
        W16((uint)(iVar2 + 0xE), (ushort)0x7C00);
        SetShadeTex((uint)iVar2, 1);
        W16((uint)(iVar2 + 8), uVar1 + 0x100);
        W16((uint)(iVar2 + 0xA), (ushort)(U16(0x8008D4D0) + 0xFF80));
        W8((uint)(iVar2 + 0xC), (byte)0);
        W8((uint)(iVar2 + 0xD), (byte)0x80);
        W16((uint)(iVar2 + 0x10), (ushort)0x100);
        W16((uint)(iVar2 + 0x12), (ushort)0x80);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        iVar2 = S32(0x8008D4B0);
        if (0 < (S32(0x8008D4D0) + -0x80))
        {
            W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
            SetSprt((uint)iVar2);
            W16((uint)(iVar2 + 0xE), (ushort)0x7C00);
            SetShadeTex((uint)iVar2, 1);
            W16((uint)(iVar2 + 8), uVar1 - 0x100);
            W16((uint)(iVar2 + 0xA), (ushort)(U16(0x8008D4D0) + 0xFF00));
            W8((uint)(iVar2 + 0xC), (byte)0);
            W8((uint)(iVar2 + 0xD), (byte)0);
            W16((uint)(iVar2 + 0x10), (ushort)0x100);
            W16((uint)(iVar2 + 0x12), (ushort)0x80);
            FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
            iVar2 = S32(0x8008D4B0);
            W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
            SetSprt((uint)iVar2);
            W16((uint)(iVar2 + 0xE), (ushort)0x7C00);
            SetShadeTex((uint)iVar2, 1);
            W16((uint)(iVar2 + 8), uVar1);
            W16((uint)(iVar2 + 0xA), (ushort)(U16(0x8008D4D0) + 0xFF00));
            W8((uint)(iVar2 + 0xC), (byte)0);
            W8((uint)(iVar2 + 0xD), (byte)0);
            W16((uint)(iVar2 + 0x10), (ushort)0x100);
            W16((uint)(iVar2 + 0x12), (ushort)0x80);
            FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
            iVar2 = S32(0x8008D4B0);
            W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
            SetSprt((uint)iVar2);
            W16((uint)(iVar2 + 0xE), (ushort)0x7C00);
            SetShadeTex((uint)iVar2, 1);
            W16((uint)(iVar2 + 8), uVar1 + 0x100);
            W16((uint)(iVar2 + 0xA), (ushort)(U16(0x8008D4D0) + 0xFF00));
            W8((uint)(iVar2 + 0xC), (byte)0);
            W8((uint)(iVar2 + 0xD), (byte)0);
            W16((uint)(iVar2 + 0x10), (ushort)0x100);
            W16((uint)(iVar2 + 0x12), (ushort)0x80);
            FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        }
        iVar2 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0xC);
        SetDrawMode((uint)iVar2, 1u, 0u, (ushort)0x8E, 0u);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        return;
    }
}
