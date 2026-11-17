// PS1 0x8003EE7C  FUN_8003ee7c
// Traduzido de: referencia/GAME/8003EE7C_FUN_8003ee7c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003EE7C)]
    public static void FUN_8003ee7c(uint param_1)   // param_1: int*
    {
        FUN_8001033c(0xC000);
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        return;
    }
}
