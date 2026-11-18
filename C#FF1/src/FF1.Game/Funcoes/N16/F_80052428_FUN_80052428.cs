// PS1 0x80052428  FUN_80052428
// Traduzido de: referencia/GAME/80052428_FUN_80052428.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80052428)]
    public static void FUN_80052428()
    {
        using var quadro = new Quadro(24);   // moldura MIPS; a chamada aninhada usa buffers locais
        W32(0x80093D3C, 0u);
        do_memorycard_load();
        W32(0x80092734, 1u);
        return;
    }
}
