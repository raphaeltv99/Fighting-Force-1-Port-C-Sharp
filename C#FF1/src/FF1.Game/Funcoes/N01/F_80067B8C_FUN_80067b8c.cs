// PS1 0x80067B8C  FUN_80067b8c
// Traduzido de: referencia/GAME/80067B8C_FUN_80067b8c.c
// FUN_80010b18() sem argumentos no C: a callee le a0/a1/a2. Os tres viram parametros explicitos para
// que o chamador repasse o que o assembly poe nos registradores (800451A0: lw a0,0x4(s0); a1=a2=0).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80067B8C)]
    public static void FUN_80067b8c(uint param_1, uint param_2, int param_3)
    {
        FUN_80010b18(param_1, param_2, param_3);
        return;
    }
}
