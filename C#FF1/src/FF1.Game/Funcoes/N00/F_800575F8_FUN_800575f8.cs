// PS1 0x800575F8  FUN_800575f8
// Traduzido de: referencia/GAME/800575F8_FUN_800575f8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800575F8)]
    public static void FUN_800575f8()
    {
        W16(0x800947A8, U16(0x80093D38));
        W16(0x800947BC, U16(0x80093D38));
        W16(0x800947AA, U16(0x80093D3A));
        W16(0x800947BE, U16(0x80093D3A));
        return;
    }
}
