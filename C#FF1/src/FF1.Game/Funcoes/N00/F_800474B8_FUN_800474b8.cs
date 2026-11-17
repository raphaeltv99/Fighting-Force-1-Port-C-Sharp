// PS1 0x800474B8  FUN_800474b8
// Traduzido de: referencia/GAME/800474B8_FUN_800474b8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800474B8)]
    public static void FUN_800474b8()
    {
        W32(0x800942C8, S32(0x800942C8) + (((S32(0x80094660) - S32(0x8008D4A4)) - S32(0x800942C8)) >> 1));
        W32(0x8008D4A4, S32(0x8008D4A4) + (S32(0x800942C8) >> 2));
        W32(0x800942D0, S32(0x800942D0) + (((S32(0x80094664) - S32(0x8008D4A8)) - S32(0x800942D0)) >> 4));
        W32(0x8008D4A8, S32(0x8008D4A8) + (S32(0x800942D0) >> 5));
        W32(0x800942D8, S32(0x800942D8) + (((S32(0x80094668) - S32(0x8008D4AC)) - S32(0x800942D8)) >> 1));
        W32(0x8008D4AC, S32(0x8008D4AC) + (S32(0x800942D8) >> 2));
        W32(0x80094334, (-S32(0x8008D4A4)) >> 0xC);
        W32(0x8009433C, S32(0x8008D4A8) >> 0xC);
        W32(0x80094340, (-S32(0x8008D4AC)) >> 0xC);
        W16(0x8008D490, U16(0x8008D490) + (((short)(U16(0x8009419C) - U16(0x8008D490))) >> 3));
        W16(0x8008D492, U16(0x8008D492) + (((short)((U16(0x800941A6) - U16(0x8008D492)) + 0xF)) >> 5));
        return;
    }
}
