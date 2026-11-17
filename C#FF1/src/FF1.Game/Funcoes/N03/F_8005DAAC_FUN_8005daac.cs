// PS1 0x8005DAAC  FUN_8005daac
// Traduzido de: referencia/GAME/8005DAAC_FUN_8005daac.c
// Encaminha para FUN_8005d820 (que ignora o segundo argumento morto do C).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005DAAC)]
    public static void FUN_8005daac(uint param_1)
    {
        FUN_8005d820(param_1);
        return;
    }
}
