// PS1 0x8003A12C  FUN_8003a12c
// Traduzido de: referencia/GAME/8003A12C_FUN_8003a12c.c
// Carrega os modelos da area 0x48 (destrocos, ilha e helibike) e as texturas C8_*.CCT.
// Cada FUN_8005ff2c leva o endereco da string .MOD (lui 0x8009 + addiu -N), a area e o flag.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003A12C)]
    public static void FUN_8003a12c()
    {
        FUN_80061448(0x48, U32(0x80094844));
        W32(0x80094844, U32(0x80094844) + U32(0x800947D0));
        FUN_8005ff2c(0x800906D8u,0x382,0x47);
        FUN_8005ff2c(0x8008F64Cu,899,0x47);
        FUN_8005ff2c(0x800906E4u,900,0x47);
        FUN_8005ff2c(0x800906F0u,0x385,0x47);
        FUN_8005ff2c(0x80090564u,0x25b,0);
        W32(0x80082088, U32(0x8008208C));
        FUN_8005ff2c(0x80090674u,0x1bd,0x1f);
        FUN_8005ff2c(0x800906FCu,0x358,0x1f);
        FUN_8005ff2c(0x80090708u,0x359,0x1f);
        FUN_8005ff2c(0x80090718u,0x35a,0x46);
        FUN_8005ff2c(0x80090728u,0x35b,0x46);
        W32(0x800941C0, 0x1c2u);
        W32(0x800942CC, 0x1c2u);
        W32(0x80094348, (uint)FUN_800611f8(0x80090738u));
        W32(0x8009434C, (uint)FUN_800611f8(0x80090744u));
        W32(0x80094350, (uint)FUN_800611f8(0x80090750u));
        W32(0x80094354, (uint)FUN_800611f8(0x8009075Cu));
        return;
    }
}
