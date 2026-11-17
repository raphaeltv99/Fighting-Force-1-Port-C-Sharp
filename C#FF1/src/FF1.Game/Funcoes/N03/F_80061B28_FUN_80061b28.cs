// PS1 0x80061B28  FUN_80061b28
// Traduzido de: referencia/GAME/80061B28_FUN_80061b28.c
// O C chama FUN_8005efb8() sem argumentos, mas 80061B38 poe a0 em s0 antes do jal
// 0x8005efb8 (80061B3C), entao param_1 (ponteiro de string) vai explicito.
// Centraliza o texto: x = 0xA0 - (largura >> 1) e chama FUN_80062c0c com 0x80093BE4.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80061B28)]
    public static void FUN_80061b28(uint param_1, uint param_2)
    {
        int iVar1;

        iVar1 = FUN_8005efb8(param_1);
        FUN_80062c0c(param_1, 0xA0 - (iVar1 >> 1), param_2, 0x80093BE4u);
        return;
    }
}
