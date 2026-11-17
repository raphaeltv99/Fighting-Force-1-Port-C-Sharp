// PS1 0x80040A48  FUN_80040a48
// Traduzido de: referencia/GAME/80040A48_FUN_80040a48.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80040A48)]
    public static void FUN_80040a48()
    {
        using var quadro = new Quadro(24);   // moldura original (addiu sp,sp,-24)
        W16(0x800941A6, 0);
        W32(0x80094664, 0xFDC00000u);
        FUN_800476e8();
        W16(0x8009419C, 0);
        W32(0x80094660, 0xFC000000u);
        FUN_800474b8();
        return;
    }
}
