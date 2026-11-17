// PS1 0x800289C0  FUN_800289c0
// Traduzido de: referencia/GAME/800289C0_FUN_800289c0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800289C0)]
    public static void FUN_800289c0()
    {
        using var quadro = new Quadro(24);   // moldura original (addiu sp,sp,-24)
        if ((((sbyte)U32(0x80093DD0)) == 0) && (S32(0x800941A8) == 0))
        {
            W32(0x800941A8, 8u);
        }
        W16(0x8009419C, ((short)((-S32(0x80094004)) >> 0xD)) + (((short)(U16(0x800802D0 + ((U32(0x80093DD0) & 0xFFu) * 8u) * 2))) >> 6));
        FUN_800476e8();
        if (S32(0x80094668) < -0x1F400000)
        {
            W32(0x80094668, 0xE0C00000u);
        }
        W32(0x80094660, 0u);
        FUN_800474b8();
        return;
    }
}
