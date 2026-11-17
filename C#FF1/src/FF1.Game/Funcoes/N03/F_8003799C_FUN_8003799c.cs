// PS1 0x8003799C  FUN_8003799c
// Traduzido de: referencia/GAME/8003799C_FUN_8003799c.c
// Carrega os modelos do trem da area 0x36 (carros TRAIN01..04 e trilhos).
// Cada FUN_8005ff2c leva o endereco da string .MOD (lui 0x8009 + addiu -N), a area e o flag.
// FUN_80061448 avanca 0x80094844 com 0x800947d0 (lw 0x4844 + lw 0x47d0).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003799C)]
    public static void FUN_8003799c()
    {
        FUN_80061448(0x36, U32(0x80094844));
        W32(0x80094844, U32(0x80094844) + U32(0x800947D0));
        FUN_8005ff2c(0x8008FA0Cu,0x133,0x14);
        FUN_8005ff2c(0x8008FA1Cu,0x135,0x14);
        FUN_8005ff2c(0x8008FA2Cu,0x137,0x14);
        FUN_8005ff2c(0x8008FA3Cu,0x139,0x14);
        FUN_8005ff2c(0x8008FA4Cu,0x134,0x14);
        FUN_8005ff2c(0x8008FA5Cu,0x136,0x14);
        FUN_8005ff2c(0x8008FA6Cu,0x138,0x14);
        FUN_8005ff2c(0x8008FA7Cu,0x13a,0x14);
        FUN_8005ff2c(0x8008FA8Cu,0x13b,0x14);
        FUN_8005ff2c(0x8008FA98u,0x13c,0x14);
        FUN_8005ff2c(0x8008F8BCu,0x221,0x46);
        FUN_8005ff2c(0x8008F8C8u,0x222,0x46);
        FUN_8005ff2c(0x8008F8D4u,0x225,0x46);
        FUN_8005ff2c(0x8008F8E0u,0x226,0x46);
        FUN_8005ff2c(0x8008EE9Cu,0x146,0x46);
        W32(0x800820A0, U32(0x80081C38));
        W32(0x800820B0, U32(0x80081C38));
        W32(0x800820A8, U32(0x80081C38));
        return;
    }
}
