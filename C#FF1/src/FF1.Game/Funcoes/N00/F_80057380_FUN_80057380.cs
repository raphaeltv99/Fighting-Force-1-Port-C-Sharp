// PS1 0x80057380  FUN_80057380
// Traduzido de: referencia/GAME/80057380_FUN_80057380.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80057380)]
    public static void FUN_80057380()
    {
        StopPAD2();
        StopCARD();
        return;
    }
}
