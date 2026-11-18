// PS1 0x80052484  FUN_80052484
// Traduzido de: referencia/GAME/80052484_FUN_80052484.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80052484)]
    public static void FUN_80052484()
    {
        using var quadro = new Quadro(24);   // moldura MIPS; a chamada aninhada usa buffers locais
        W32(0x80093D3C, 1u);
        FUN_80068d68();
        return;
    }
}
