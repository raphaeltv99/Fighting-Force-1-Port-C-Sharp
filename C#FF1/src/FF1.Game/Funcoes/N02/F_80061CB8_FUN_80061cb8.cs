// PS1 0x80061CB8  FUN_80061cb8
// Traduzido de: referencia/GAME/80061CB8_FUN_80061cb8.c
// Como FUN_80061adc, mas com x = (param_2 + 10) - largura de FUN_8005efb8(param_1)
// (addiu s1,s1,10 seguido de subu a1,s1,v0; a0 chega intacto ao jal).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80061CB8)]
    public static void FUN_80061cb8(uint param_1, int param_2, uint param_3)
    {
        int iVar1 = FUN_8005efb8(param_1);

        FUN_80061b7c(param_1, (param_2 + 10) - iVar1, param_3);
        return;
    }
}
