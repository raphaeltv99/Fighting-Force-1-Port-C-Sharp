// PS1 0x8003A2C0  FUN_8003a2c0
// Traduzido de: referencia/GAME/8003A2C0_FUN_8003a2c0.c
// Carrega os modelos da area 0x49 (destrocos, ilha e SeaHawk) e as texturas C9_*.CCT.
// Cada FUN_8005ff2c leva o endereco da string .MOD (lui 0x8009 + addiu -N), a area e o flag.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003A2C0)]
    public static void FUN_8003a2c0()
    {
        FUN_80061448(0x49, U32(0x80094844));
        W32(0x80094844, U32(0x80094844) + U32(0x800947D0));
        FUN_8005ff2c(0x800906D8u,0x382,0x47);
        FUN_8005ff2c(0x8008F64Cu,899,0x47);
        FUN_8005ff2c(0x800906E4u,900,0x47);
        FUN_8005ff2c(0x800906F0u,0x385,0x47);
        FUN_8005ff2c(0x80090564u,0x25b,0);
        W32(0x80082088, U32(0x8008208C));
        FUN_8005ff2c(0x80090768u,0x1bc,0x1f);
        FUN_8005ff2c(0x80090778u,0x1be,0x1f);
        FUN_8005ff2c(0x80090788u,0x1bf,0x1f);
        FUN_8005ff2c(0x80090794u,0x1c0,0x1f);
        FUN_8005ff2c(0x80090718u,0x35a,0x46);
        FUN_8005ff2c(0x80090728u,0x35b,0x46);
        FUN_8005ff2c(0x80090208u,0x356,0x46);
        FUN_8005ff2c(0x800907A4u,0x357,0x46);
        FUN_8005ff2c(0x8008FC88u,0x342,0x46);
        FUN_8005ff2c(0x8008EED4u,0x234,0x47);
        W32(0x800942CC, 800u);
        W32(0x800941C0, 600u);
        W32(0x80094348, (uint)FUN_800611f8(0x800907B4u));
        W32(0x8009434C, (uint)FUN_800611f8(0x800907C0u));
        W32(0x80094350, (uint)FUN_800611f8(0x800907CCu));
        W32(0x80094354, (uint)FUN_800611f8(0x800907D8u));
        W32(0x80094358, (uint)FUN_800611f8(0x800907E4u));
        W32(0x8009435C, (uint)FUN_800611f8(0x800907F0u));
        return;
    }
}
