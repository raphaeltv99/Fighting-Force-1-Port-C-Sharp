// PS1 0x80035024  FUN_80035024
// Traduzido de: referencia/GAME/80035024_FUN_80035024.c
// Carrega os modelos do andar 13 (paredes, elevador, extintores e moveis).
// Cada FUN_8005ff2c leva o endereco da string .MOD (lui 0x8009 + addiu -N), a area e o flag.
// FUN_80061448 avanca 0x80094844 com 0x800947d0 (lw 0x4844 + lw 0x47d0).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80035024)]
    public static void FUN_80035024()
    {
        FUN_80061448(0x2B, U32(0x80094844));
        W32(0x80094844, U32(0x80094844) + U32(0x800947D0));
        FUN_8005ff2c(0x8008EB54u,0x85,10);
        FUN_8005ff2c(0x8008EB64u,0x86,10);
        FUN_8005ff2c(0x8008E990u,0x87,9);
        FUN_8005ff2c(0x8008EB74u,0x297,0x46);
        FUN_8005ff2c(0x8008EB84u,0x1ee,0x46);
        FUN_8005ff2c(0x8008EB94u,0x298,0x46);
        FUN_8005ff2c(0x8008EBA4u,0x249,0x47);
        FUN_8005ff2c(0x8008EAC0u,0x20f,0x47);
        FUN_8005ff2c(0x8008EBB0u,0x20c,0x47);
        FUN_8005ff2c(0x8008EBBCu,0x1ec,0x47);
        FUN_8005ff2c(0x8008EBC8u,0x245,0x47);
        FUN_8005ff2c(0x8008EBD4u,0x246,0x47);
        FUN_8005ff2c(0x8008EBE4u,0x247,9);
        FUN_8005ff2c(0x8008EBF0u,0x84,9);
        return;
    }
}
