// PS1 0x800600F0  FUN_800600f0
// Traduzido de: referencia/GAME/800600F0_FUN_800600f0.c
// Encaminha os tres argumentos vivos no jal (a0-a2) para FUN_8005ff2c
// 800600F0: jal 0x8005ff2c sem tocar em a0/a1/a2.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800600F0)]
    public static void FUN_800600f0(uint param_1, int param_2, int param_3)
    {
        FUN_8005ff2c(param_1, param_2, param_3);
        return;
    }
}
