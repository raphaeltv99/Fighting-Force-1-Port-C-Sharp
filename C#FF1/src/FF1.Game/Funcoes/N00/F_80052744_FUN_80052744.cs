// PS1 0x80052744  FUN_80052744
// Traduzido de: referencia/GAME/80052744_FUN_80052744.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80052744)]
    public static byte FUN_80052744(int param_1)
    {
        return U8(0x80094414 + (uint)param_1);
    }
}
