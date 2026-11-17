// PS1 0x800286A0  FUN_800286a0
// Traduzido de: referencia/GAME/800286A0_FUN_800286a0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800286A0)]
    public static void FUN_800286a0()
    {
        using var quadro = new Quadro(24);   // moldura original (addiu sp,sp,-24)
        W16(0x8009419C, (ushort)((-S32(0x80094004)) >> 0xD));
        FUN_800476e8();
        if (S32(0x80094668) < -0x1EF00000)
        {
            W32(0x80094668, 0xE1100000u);
        }
        FUN_800474b8();
        return;
    }
}
