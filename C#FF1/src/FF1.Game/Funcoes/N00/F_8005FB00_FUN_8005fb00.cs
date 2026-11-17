// PS1 0x8005FB00  FUN_8005fb00
// Traduzido de: referencia/GAME/8005FB00_FUN_8005fb00.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005FB00)]
    public static void FUN_8005fb00(int param_1)
    {
// Assembly: base 0x80094100 é char*; deslocamento em bytes (escala 1).
        memset(0x80094100 + (uint)(param_1 * 6), 0, 6);
        return;
    }
}
