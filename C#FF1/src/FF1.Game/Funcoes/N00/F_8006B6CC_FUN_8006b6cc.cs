// PS1 0x8006B6CC  FUN_8006b6cc
// Traduzido de: referencia/GAME/8006B6CC_FUN_8006b6cc.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006B6CC)]
    public static void FUN_8006b6cc(byte param_1)
    {
        // sprintf em DAT_80093f60 com s_bu_2_2x__80093cdc ("bu:%2.2x" em 0x80093CDC).
        sprintf(0x80093F60u, 0x80093CDCu, param_1);
        format(0x80093F60u);
        return;
    }
}
