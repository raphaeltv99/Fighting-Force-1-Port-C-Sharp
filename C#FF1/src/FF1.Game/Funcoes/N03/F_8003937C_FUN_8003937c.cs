// PS1 0x8003937C  FUN_8003937c
// Traduzido de: referencia/GAME/8003937C_FUN_8003937c.c
// Carrega os modelos da area 0x3f (elevador e bikemen).
// Cada FUN_8005ff2c leva o endereco da string .MOD (lui 0x8009 + addiu -N), a area e o flag.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003937C)]
    public static void FUN_8003937c()
    {
        FUN_80061448(0x3f, U32(0x80094844));
        W32(0x80094844, U32(0x80094844) + U32(0x800947D0));
        FUN_8005ff2c(0x80090464u,0x1b4,7);
        FUN_8005ff2c(0x80090474u,0x1b5,0x1b);
        FUN_8005ff2c(0x80090480u,0x1b6,0x1b);
        FUN_8005ff2c(0x8009048Cu,0x1b7,0x1b);
        FUN_8005ff2c(0x80090498u,0x1b8,0x1b);
        FUN_8005ff2c(0x800904A8u,0x1b9,0x1b);
        FUN_8005ff2c(0x800904B4u,0x1ba,0x1b);
        FUN_8005ff2c(0x800900B4u,0x1cc,0x46);
        FUN_8005ff2c(0x800900C4u,0x1cd,0x46);
        FUN_8005ff2c(0x800900D4u,0x1ce,0x46);
        FUN_8005ff2c(0x800900E4u,0x1cf,0x46);
        return;
    }
}
