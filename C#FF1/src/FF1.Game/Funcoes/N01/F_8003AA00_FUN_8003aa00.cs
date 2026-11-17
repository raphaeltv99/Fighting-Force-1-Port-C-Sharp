// PS1 0x8003AA00  FUN_8003aa00
// Traduzido de: referencia/GAME/8003AA00_FUN_8003aa00.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003AA00)]
    public static void FUN_8003aa00(uint param_1)
    {
        W16(0x8008D492, U16(0x8008D492) + -0x800);
        W32(0x8009403C, 0x11u);
        W32(0x800B8C30, 0x358u);
        FUN_80047a40((int)param_1, -0x7FF473D0, 1);
        return;
    }
}
