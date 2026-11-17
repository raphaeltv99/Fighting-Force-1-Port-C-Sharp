// PS1 0x8006B1C8  FUN_8006b1c8
// Traduzido de: referencia/GAME/8006B1C8_FUN_8006b1c8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006B1C8)]
    public static bool FUN_8006b1c8(byte param_1, uint param_2)
    {
        int iVar1;

        // sprintf em DAT_80093f60 com s_bu_2_2x__s_80093cd0 ("bu:%2.2x:%s" em 0x80093CD0).
        sprintf(0x80093F60u, 0x80093CD0u, param_1, param_2);
        iVar1 = open(0x80093F60u, 1);
        if (iVar1 != -1)
        {
            close(iVar1);
        }
        return iVar1 != -1;
    }
}
