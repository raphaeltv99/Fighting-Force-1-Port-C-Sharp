// PS1 0x8004F4B8  FUN_8004f4b8
// Traduzido de: referencia/GAME/8004F4B8_FUN_8004f4b8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004F4B8)]
    public static uint FUN_8004f4b8(int param_1, uint param_2, int param_3)   // param_2: int*
    {
        int iVar1;

        iVar1 = 0;
        if (0 < param_3)
        {
            do
            {
                iVar1 = iVar1 + 1;
                if (S32(param_2) == param_1)
                {
                    return 0u;
                }
                param_2 = param_2 + 1 * 4;
            } while (iVar1 < param_3);
        }
        return 1u;
    }
}
