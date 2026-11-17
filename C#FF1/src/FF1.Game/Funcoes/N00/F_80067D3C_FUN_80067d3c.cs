// PS1 0x80067D3C  FUN_80067d3c
// Traduzido de: referencia/GAME/80067D3C_FUN_80067d3c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80067D3C)]
    public static void FUN_80067d3c()
    {
        W8(0x80093BE6, (sbyte)(((short)(U16(0x800802D0 + (uint)(S32(0x80093BFC) * 2)))) >> 0xB));
        W8(0x80093BE5, U8(0x80093BE6));
        W8(0x80093BE4, U8(0x80093BE6));
        W8(0x80093BE9, (sbyte)(((short)(U16(0x800802D0 + (uint)(((S32(0x80093BFC) + 0x200) & 0x7FF) * 2)))) >> 0xB));
        W8(0x80093BE8, U8(0x80093BE9));
        W8(0x80093BE7, U8(0x80093BE9));
        W8(0x80093BEF, (sbyte)(((short)(U16(0x800802D0 + (uint)(((S32(0x80093BFC) + 0x400) & 0x7FF) * 2)))) >> 0xB));
        W8(0x80093BEE, U8(0x80093BEF));
        W8(0x80093BED, U8(0x80093BEF));
        W8(0x80093BEC, (sbyte)(((short)(U16(0x800802D0 + (uint)(((S32(0x80093BFC) + 0x600) & 0x7FF) * 2)))) >> 0xB));
        W8(0x80093BEB, U8(0x80093BEC));
        W8(0x80093BEA, U8(0x80093BEC));
        W32(0x80093BFC, (S32(0x80093BFC) + 0x20) & 0x7FF);
        return;
    }
}
