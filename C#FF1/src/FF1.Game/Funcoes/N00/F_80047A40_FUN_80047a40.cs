// PS1 0x80047A40  FUN_80047a40
// Traduzido de: referencia/GAME/80047A40_FUN_80047a40.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80047A40)]
    public static void FUN_80047a40(int param_1, int param_2, int param_3)
    {
        uint psVar1;   // short*

        psVar1 = ((U32(0x80094348 + (uint)(param_3 * 4))) + 2u) + (uint)(param_1 * 0xC);
        W32((uint)(param_2 + 4), ((int)S16(psVar1)) << 0x10);
        W32((uint)(param_2 + 8), S16(psVar1 + 1 * 2) * -0x10000);
        W32((uint)(param_2 + 0xC), S16(psVar1 + 2 * 2) * -0x10000);
        W16((uint)(param_2 + 0x10), S16(psVar1 + 3 * 2));
        W16((uint)(param_2 + 0x12), S16(psVar1 + 4 * 2));
        W16((uint)(param_2 + 0x14), S16(psVar1 + 5 * 2));
        return;
    }
}
