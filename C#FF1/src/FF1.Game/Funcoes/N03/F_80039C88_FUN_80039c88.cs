// PS1 0x80039C88  FUN_80039c88
// Traduzido de: referencia/GAME/80039C88_FUN_80039c88.c
// Carrega os modelos da area 0x45 (nav, barreira, barcos, hover e SeaHawk) e as texturas C5_*.CCT.
// Cada FUN_8005ff2c leva o endereco da string .MOD (lui 0x8009 + addiu -N), a area e o flag.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80039C88)]
    public static void FUN_80039c88()
    {
        FUN_80061448(0x45, U32(0x80094844));
        W32(0x80094844, U32(0x80094844) + U32(0x800947D0));
        FUN_8005ff2c(0x8008FD5Cu,0x169,0x16);
        FUN_8005ff2c(0x8008FD6Cu,0x16a,0x16);
        FUN_8005ff2c(0x8008FD7Cu,0x16b,0x16);
        FUN_8005ff2c(0x8008FD88u,0x16c,0x16);
        FUN_8005ff2c(0x8008F578u,0x273,0x46);
        FUN_8005ff2c(0x8008FEB8u,0x355,7);
        FUN_8005ff2c(0x800905FCu,0x353,8);
        FUN_8005ff2c(0x80090208u,0x356,0x46);
        FUN_8005ff2c(0x8008FC88u,0x342,0x46);
        FUN_8005ff2c(0x8008EED4u,0x234,0x47);
        W32(0x800941C0, 400u);
        W32(0x800942CC, 400u);
        W32(0x80094348, (uint)FUN_800611f8(0x80090608u));
        W32(0x8009434C, (uint)FUN_800611f8(0x80090614u));
        W32(0x80094350, (uint)FUN_800611f8(0x80090620u));
        W32(0x80094354, (uint)FUN_800611f8(0x8009062Cu));
        W32(0x80094358, (uint)FUN_800611f8(0x80090638u));
        return;
    }
}
