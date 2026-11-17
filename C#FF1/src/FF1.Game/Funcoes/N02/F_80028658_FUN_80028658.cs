// PS1 0x80028658  FUN_80028658
// Traduzido de: referencia/GAME/80028658_FUN_80028658.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80028658)]
    public static void FUN_80028658()
    {
        using var quadro = new Quadro(24);   // moldura original (addiu sp,sp,-24)
        W16(0x8009419C, (ushort)((-0x2000000 - S32(0x80094004)) >> 0xD));
        FUN_800476e8();
        FUN_800474b8();
        return;
    }
}
