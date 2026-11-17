// PS1 0x800523F8  FUN_800523f8
// Traduzido de: referencia/GAME/800523F8_FUN_800523f8.c
// FUN_80051e14(s_WELL_YOU_CANT_80092920, FUN_80050d98): a string "WELL YOU CANT ..." está em
// 0x80092920 e o argumento função é o endereço de FUN_80050d98 (0x80050D98).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800523F8)]
    public static void FUN_800523f8()
    {
        FUN_80051e14(0x80092920u, 0x80050D98u);
        return;
    }
}
