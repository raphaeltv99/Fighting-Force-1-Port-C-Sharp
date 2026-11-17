// PS1 0x80061ADC  FUN_80061adc
// Traduzido de: referencia/GAME/80061ADC_FUN_80061adc.c
// Centraliza a string param_1 na tela: a largura vem de FUN_8005efb8(param_1) (a0 chega intacto
// ao jal) e o x usado em FUN_80061b7c e 0xa0 - (largura >> 1), com sra (aritmetico).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80061ADC)]
    public static void FUN_80061adc(uint param_1, uint param_2)
    {
        int iVar1 = FUN_8005efb8(param_1);

        FUN_80061b7c(param_1, 0xa0 - (iVar1 >> 1), param_2);
        return;
    }
}
