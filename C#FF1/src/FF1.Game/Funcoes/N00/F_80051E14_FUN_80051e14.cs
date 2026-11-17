// PS1 0x80051E14  FUN_80051e14
// Traduzido de: referencia/GAME/80051E14_FUN_80051e14.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80051E14)]
    public static void FUN_80051e14(uint param_1, uint param_2)   // param_2: byte*
    {
        W32(0x800927F0, param_2);
        strcpy(0x80094848u, param_1);
        W32(0x800927EC, 0x80051E50u);
        return;
    }
}
