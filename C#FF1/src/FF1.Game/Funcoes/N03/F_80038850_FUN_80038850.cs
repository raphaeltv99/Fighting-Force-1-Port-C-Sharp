// PS1 0x80038850  FUN_80038850
// Traduzido de: referencia/GAME/80038850_FUN_80038850.c
// Carrega os modelos da area 0x3a (hovercraft, caixas de municao, tambores e misseis).
// Cada FUN_8005ff2c leva o endereco da string .MOD (lui 0x8009 + addiu -N), a area e o flag.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80038850)]
    public static void FUN_80038850()
    {
        FUN_80061448(0x3a, U32(0x80094844));
        W32(0x80094844, U32(0x80094844) + U32(0x800947D0));
        FUN_8005ff2c(0x800900F4u,0x18e,0x18);
        FUN_8005ff2c(0x80090104u,399,0x18);
        FUN_8005ff2c(0x80090114u,400,0x47);
        FUN_8005ff2c(0x8009011Cu,0x32f,0x46);
        FUN_8005ff2c(0x8008EE9Cu,0x330,0x46);
        FUN_8005ff2c(0x8008EFCCu,0x220,0x46);
        FUN_8005ff2c(0x8009012Cu,0x1f9,0x46);
        FUN_8005ff2c(0x8009013Cu,0x331,0x46);
        FUN_8005ff2c(0x8008FDB8u,0x332,0x46);
        FUN_8005ff2c(0x8009014Cu,0x333,0x46);
        FUN_8005ff2c(0x8009015Cu,0x334,0x46);
        FUN_8005ff2c(0x8009016Cu,0x335,0x46);
        W32(0x800820A0, U32(0x800823F4));
        W32(0x800820A8, U32(0x800823E0));
        FUN_8005ff2c(0x80090178u,0x336,0x46);
        FUN_8005ff2c(0x80090188u,0x337,0x46);
        FUN_8005ff2c(0x80090198u,0x338,0x46);
        FUN_8005ff2c(0x800901A8u,0x339,0x46);
        FUN_8005ff2c(0x800901B8u,0x33a,0x46);
        FUN_8005ff2c(0x800901C8u,0x33c,0x46);
        FUN_8005ff2c(0x800901D8u,0x33d,0x47);
        FUN_8005ff2c(0x800901E8u,0x33e,0x46);
        FUN_8005ff2c(0x800901F8u,0x33f,0x47);
        FUN_8005ff2c(0x800900B4u,0x1cc,0x46);
        FUN_8005ff2c(0x800900C4u,0x1cd,0x46);
        FUN_8005ff2c(0x80090208u,0x155,0x46);
        FUN_8005ff2c(0x8008EED4u,0x234,0x47);
        return;
    }
}
