// PS1 0x8006471C  FUN_8006471c
// Traduzido de: referencia/GAME/8006471C_FUN_8006471c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_8001000c/0e/10 (cor de fundo lida em bytes, lbu 0xc/0xe/0x10 em 80064758–78,
// por isso U8 e não U16), DAT_8008d4b0 (cursor da OT: +0x18 F4 e +0xc DrawMode) e
// DAT_8008d4b4 (base da OT, FUN_80011e40 recebe base + 0x1ffc).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006471C)]
    public static void FUN_8006471c()
    {
        int iVar1;

        iVar1 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x18);
        SetPolyF4((uint)iVar1);
        SetSemiTrans((uint)iVar1, 1);
        W8((uint)(iVar1 + 4), (byte)U8(0x8001000C));
        W8((uint)(iVar1 + 5), (byte)U8(0x8001000E));
        W8((uint)(iVar1 + 6), (byte)U8(0x80010010));
        W16((uint)(iVar1 + 8), (ushort)0);
        W16((uint)(iVar1 + 0xA), (ushort)0);
        W16((uint)(iVar1 + 0xC), (ushort)0x140);
        W16((uint)(iVar1 + 0xE), (ushort)0);
        W16((uint)(iVar1 + 0x10), (ushort)0);
        W16((uint)(iVar1 + 0x12), (ushort)0x100);
        W16((uint)(iVar1 + 0x14), (ushort)0x140);
        W16((uint)(iVar1 + 0x16), (ushort)0x100);
        FUN_80011e40((uint)(S32(0x8008D4B4) + 0x1FFC), (uint)iVar1);
        iVar1 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0xC);
        SetDrawMode((uint)iVar1, 1u, 0u, (ushort)0xCE, 0u);
        FUN_80011e40((uint)(S32(0x8008D4B4) + 0x1FFC), (uint)iVar1);
        return;
    }
}
