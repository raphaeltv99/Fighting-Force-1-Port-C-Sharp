// PS1 0x8003262C  FUN_8003262c
// Traduzido de: referencia/GAME/8003262C_FUN_8003262c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003262C)]
    public static void FUN_8003262c(uint param_1)   // param_1: int*
    {
        FUN_8001033c((int)((short)S32(param_1 + 4 * 4)));
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0x80);
        return;
    }
}
