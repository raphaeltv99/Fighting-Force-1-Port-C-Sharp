// PS1 0x80032774  FUN_80032774
// Traduzido de: referencia/GAME/80032774_FUN_80032774.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80032774)]
    public static void FUN_80032774(uint param_1)   // param_1: int*
    {
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0x200);
        return;
    }
}
