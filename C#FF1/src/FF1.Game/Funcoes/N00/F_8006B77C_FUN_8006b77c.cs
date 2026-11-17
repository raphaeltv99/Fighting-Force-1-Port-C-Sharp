// PS1 0x8006B77C  FUN_8006b77c
// Traduzido de: referencia/GAME/8006B77C_FUN_8006b77c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006B77C)]
    public static uint FUN_8006b77c(byte param_1, uint param_2, uint param_3)
    {
        int iVar1;
        int iVar2;

        // sprintf em DAT_80093f60 com s_bu_2_2x__s_80093cd0 ("bu:%2.2x:%s" em 0x80093CD0).
        sprintf(0x80093F60u, 0x80093CD0u, param_1, param_2);
        iVar1 = open(0x80093F60u, 1);
        if (iVar1 != -1)
        {
            iVar2 = read(iVar1, param_3, 0x2000);
            if (iVar2 == 0x2000)
            {
                close(iVar1);
                return 1u;
            }
            close(iVar1);
        }
        return 0u;
    }
}
