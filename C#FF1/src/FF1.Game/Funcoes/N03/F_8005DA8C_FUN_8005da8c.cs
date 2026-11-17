// PS1 0x8005DA8C  FUN_8005da8c
// Traduzido de: referencia/GAME/8005DA8C_FUN_8005da8c.c
// Encaminha para FUN_8005d820 (que ignora o segundo argumento morto do C).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005DA8C)]
    public static void FUN_8005da8c(uint param_1)
    {
        FUN_8005d820(param_1);
        return;
    }
}
