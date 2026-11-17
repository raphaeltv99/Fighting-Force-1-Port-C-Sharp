// PS1 0x8002A00C  FUN_8002a00c
// Traduzido de: referencia/GAME/8002A00C_FUN_8002a00c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002A00C)]
    public static void FUN_8002a00c(uint param_1)   // param_1: int*
    {
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0x100);
        return;
    }
}
