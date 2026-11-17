// PS1 0x80016438  FUN_80016438
// Traduzido de: referencia/GAME/80016438_FUN_80016438.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80016438)]
    public static void FUN_80016438(int param_1, int param_2, int param_3, int param_4)
    {
        FUN_80012b5c(((param_3 - param_1) * (param_3 - param_1)) + ((param_4 - param_2) * (param_4 - param_2)));
        return;
    }
}
