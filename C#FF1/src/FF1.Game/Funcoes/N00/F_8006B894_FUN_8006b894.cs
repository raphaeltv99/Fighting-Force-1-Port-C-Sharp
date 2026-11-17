// PS1 0x8006B894  FUN_8006b894
// Traduzido de: referencia/GAME/8006B894_FUN_8006b894.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006B894)]
    public static void FUN_8006b894()
    {
        // Handles em DAT_80093cb0, DAT_80093cb4, DAT_80093cb8 e DAT_80093cbc.
        TestEvent(U32(0x80093CB0));
        TestEvent(U32(0x80093CB4));
        TestEvent(U32(0x80093CB8));
        TestEvent(U32(0x80093CBC));
        return;
    }
}
