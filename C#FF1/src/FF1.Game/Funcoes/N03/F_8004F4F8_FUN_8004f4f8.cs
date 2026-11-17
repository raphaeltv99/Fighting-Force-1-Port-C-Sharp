// PS1 0x8004F4F8  FUN_8004f4f8
// Traduzido de: referencia/GAME/8004F4F8_FUN_8004f4f8.c
// Passa o texto de DAT_800924D0 para FUN_80061adc (centralizado na tela).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004F4F8)]
    public static void FUN_8004f4f8(uint param_1)
    {
        FUN_80061adc(U32(0x800924D0u), param_1);
        return;
    }
}
