// PS1 0x8003A6AC  FUN_8003a6ac
// Traduzido de: referencia/GAME/8003A6AC_FUN_8003a6ac.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003A6AC)]
    public static void FUN_8003a6ac(uint param_1)
    {
        W16(0x8008D492, U16(0x8008D492) + -0x400);
        W32(0x8009403C, 0x41u);
        W32(0x800B92F0, 0x76u);
        FUN_80047a40((int)param_1, -0x7FF46D10, 1);
        return;
    }
}
