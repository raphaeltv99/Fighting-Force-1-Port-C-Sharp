// PS1 0x8005D2E4  FUN_8005d2e4
// Traduzido de: referencia/GAME/8005D2E4_FUN_8005d2e4.c
// Chamadas FUN_8005c740 e FUN_80010b18 com os argumentos do C (a2 = 0).
// Globais: 0x80081720.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005D2E4)]
    public static void FUN_8005d2e4(uint param_1)   // param_1: int*
    {
        FUN_80010040();
        FUN_8005c740(param_1);
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        FUN_80010028();
        return;
    }
}
