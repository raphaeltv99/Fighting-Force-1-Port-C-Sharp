// PS1 0x80056530  FUN_80056530
// Traduzido de: referencia/GAME/80056530_FUN_80056530.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80056530)]
    public static void FUN_80056530(int param_1)
    {
        if ((S16(0x800B4368 + (uint)((param_1 * 0x7A) * 2))) != 0)
        {
            W16(0x800B4368 + (uint)((param_1 * 0x7A) * 2), S16(0x800B4368 + (uint)((param_1 * 0x7A) * 2)) - 1);
        }
        if ((S16(0x800B4370 + (uint)((param_1 * 0x7A) * 2))) == -1)
        {
            FUN_80052944(param_1);
        }
        return;
    }
}
