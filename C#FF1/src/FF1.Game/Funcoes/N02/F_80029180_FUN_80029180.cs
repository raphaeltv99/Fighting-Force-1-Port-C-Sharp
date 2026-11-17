// PS1 0x80029180  FUN_80029180
// Traduzido de: referencia/GAME/80029180_FUN_80029180.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80029180)]
    public static void FUN_80029180()
    {
        using var quadro = new Quadro(24);   // moldura original (addiu sp,sp,-24)
        W16(0x8009419C, (ushort)((-0x1800000 - S32(0x80094004)) >> 0xD));
        FUN_800476e8();
        if (S32(0x80094668) < -0x19A00000)
        {
            W32(0x80094668, 0xE6600000u);
        }
        FUN_800474b8();
        return;
    }
}
