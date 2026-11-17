// PS1 0x8001F41C  FUN_8001f41c
// Traduzido de: referencia/GAME/8001F41C_FUN_8001f41c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001F41C)]
    public static void FUN_8001f41c(uint param_1, uint param_2, int param_3)
    {
        if ((param_1 < 9u) && (param_2 < 9u))
        {
            FUN_8001f230((int)param_1, param_2, (U16(0x800B39A0 + (uint)(param_3 * 2))) >> 8);
        }
        return;
    }
}
