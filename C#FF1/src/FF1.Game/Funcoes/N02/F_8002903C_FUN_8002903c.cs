// PS1 0x8002903C  FUN_8002903c
// Traduzido de: referencia/GAME/8002903C_FUN_8002903c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002903C)]
    public static void FUN_8002903c()
    {
        using var quadro = new Quadro(24);   // moldura original (addiu sp,sp,-24)
        W32(0x80094664, 0xFEC00000u);
        W16(0x8009419C, (ushort)((-0x1800000 - S32(0x80094004)) >> 0xD));
        FUN_800476e8();
        FUN_800474b8();
        return;
    }
}
