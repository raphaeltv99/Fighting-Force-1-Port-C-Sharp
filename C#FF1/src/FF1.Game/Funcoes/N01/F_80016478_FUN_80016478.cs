// PS1 0x80016478  FUN_80016478
// Traduzido de: referencia/GAME/80016478_FUN_80016478.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80016478)]
    public static void FUN_80016478(int param_1, int param_2, int param_3, int param_4)
    {
        int iVar1;

        param_4 = param_4 - param_2;
        if (param_4 < 0)
        {
            param_4 = -param_4;
        }
        param_3 = param_3 - param_1;
        iVar1 = param_3 * param_3;
        if (param_3 < 0)
        {
            iVar1 = (-param_3) * (-param_3);
        }
        FUN_800164cc((uint)(iVar1 + (param_4 * param_4)));
        return;
    }
}
