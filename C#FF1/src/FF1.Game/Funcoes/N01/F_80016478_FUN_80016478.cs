// PS1 0x80016478  FUN_80016478
// Traduzido de: referencia/GAME/80016478_FUN_80016478.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80016478)]
    // O C declara void, mas v0 volta intacto de FUN_800164cc e os chamadores usam esse
    // valor como resultado da distancia (ex.: 8001A07C: iVar1 = FUN_80016478(...)).
    // conferir_traducao acusa [chamada] FUN_800164cc 1x no C e 0x no C#: falso positivo,
    // a chamada existe no "return FUN_800164cc(...)" (comando return, nao expr).
    public static int FUN_80016478(int param_1, int param_2, int param_3, int param_4)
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
        return FUN_800164cc((uint)(iVar1 + (param_4 * param_4)));
    }
}
