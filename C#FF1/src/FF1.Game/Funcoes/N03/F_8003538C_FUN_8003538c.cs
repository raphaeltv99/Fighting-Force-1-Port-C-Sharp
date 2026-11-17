// PS1 0x8003538C  FUN_8003538c
// Traduzido de: referencia/GAME/8003538C_FUN_8003538c.c
// Carrega os modelos do andar 15 / heliponto (sala do chefe, helicoptero, ponte).
// Cada FUN_8005ff2c leva o endereco da string .MOD (lui 0x8009 + addiu -N), a area e o flag.
// FUN_80061448 avanca 0x80094844 com 0x800947d0 (lw 0x4844 + lw 0x47d0).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003538C)]
    public static void FUN_8003538c()
    {
        FUN_80061448(0x2D, U32(0x80094844));
        W32(0x80094844, U32(0x80094844) + U32(0x800947D0));
        FUN_8005ff2c(0x8008EC8Cu,0x8d,0xc);
        FUN_8005ff2c(0x8008EC98u,0x8e,0xc);
        FUN_8005ff2c(0x8008ECA4u,0x2a7,0xc);
        FUN_8005ff2c(0x8008ECB4u,0x2a8,0xc);
        FUN_8005ff2c(0x8008ECC4u,0x2a9,0xc);
        FUN_8005ff2c(0x8008ECD4u,0x2aa,0xc);
        FUN_8005ff2c(0x8008ECE4u,0x91,0xc);
        FUN_8005ff2c(0x8008ECF4u,0x8f,0xc);
        FUN_8005ff2c(0x8008EBB0u,0x20c,0x46);
        FUN_8005ff2c(0x8008ED04u,0x2a3,0x46);
        FUN_8005ff2c(0x8008ED10u,0x2a4,0x46);
        FUN_8005ff2c(0x8008ED1Cu,0x2a5,0x46);
        FUN_8005ff2c(0x8008ED28u,0x2a6,0x46);
        FUN_8005ff2c(0x8008ED34u,0x92,0x46);
        FUN_8005ff2c(0x8008ED40u,0x93,0x46);
        FUN_8005ff2c(0x8008ED50u,0x94,0x2e);
        FUN_8005ff2c(0x8008EC08u,0x29f,0x46);
        return;
    }
}
