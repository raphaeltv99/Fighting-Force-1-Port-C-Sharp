// PS1 0x80042820  FUN_80042820
// Traduzido de: referencia/GAME/80042820_FUN_80042820.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80042820)]
    public static int FUN_80042820(int param_1, int param_2)
    {
        int iVar1;

        param_1 = param_1 + param_2;
        if (param_1 < 1)
        {
            iVar1 = 0;
        }
        else
        {
            iVar1 = 0xFF;
            if (param_1 < 0xFF)
            {
                iVar1 = param_1;
            }
        }
        return iVar1;
    }
}
