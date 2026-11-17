// PS1 0x800351F4  FUN_800351f4
// Traduzido de: referencia/GAME/800351F4_FUN_800351f4.c
// Carrega os modelos do andar 14 (sala 14, portas e fonte).
// Cada FUN_8005ff2c leva o endereco da string .MOD (lui 0x8009 + addiu -N), a area e o flag.
// FUN_80061448 avanca 0x80094844 com 0x800947d0 (lw 0x4844 + lw 0x47d0).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800351F4)]
    public static void FUN_800351f4()
    {
        FUN_80061448(0x2C, U32(0x80094844));
        W32(0x80094844, U32(0x80094844) + U32(0x800947D0));
        FUN_8005ff2c(0x8008EBFCu,0x88,0xb);
        FUN_8005ff2c(0x8008E960u,0x1d1,0xb);
        FUN_8005ff2c(0x8008EC08u,0x29f,0x46);
        FUN_8005ff2c(0x8008EC14u,0x2a0,0x46);
        FUN_8005ff2c(0x8008EC24u,0x2a1,0x46);
        FUN_8005ff2c(0x8008EC34u,0x2a2,0x46);
        FUN_8005ff2c(0x8008EBB0u,0x20c,0x47);
        FUN_8005ff2c(0x8008EBA4u,0x249,0x47);
        FUN_8005ff2c(0x8008EC44u,0x89,0xb);
        FUN_8005ff2c(0x8008EC54u,0x8a,0xb);
        FUN_8005ff2c(0x8008EC64u,0x8b,0xb);
        FUN_8005ff2c(0x8008EC70u,0x8c,0xb);
        return;
    }
}
