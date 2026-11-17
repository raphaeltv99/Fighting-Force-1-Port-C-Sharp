// PS1 0x8006B950  FUN_8006b950
// Traduzido de: referencia/GAME/8006B950_FUN_8006b950.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006B950)]
    public static void FUN_8006b950()
    {
        // Handles em DAT_80093cc0, DAT_80093cc4, DAT_80093cc8 e DAT_80093ccc.
        TestEvent(U32(0x80093CC0));
        TestEvent(U32(0x80093CC4));
        TestEvent(U32(0x80093CC8));
        TestEvent(U32(0x80093CCC));
        return;
    }
}
