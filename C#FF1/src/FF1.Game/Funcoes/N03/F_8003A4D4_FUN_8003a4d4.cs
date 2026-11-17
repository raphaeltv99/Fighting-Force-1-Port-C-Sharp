// PS1 0x8003A4D4  FUN_8003a4d4
// Traduzido de: referencia/GAME/8003A4D4_FUN_8003a4d4.c
// Carrega os modelos da area 0x4a (prisao e SeaHawk) e as texturas C11_*.CCT.
// Cada FUN_8005ff2c leva o endereco da string .MOD (lui 0x8009 + addiu -N), a area e o flag.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003A4D4)]
    public static void FUN_8003a4d4()
    {
        FUN_80061448(0x4a, U32(0x80094844));
        W32(0x80094844, U32(0x80094844) + U32(0x800947D0));
        FUN_8005ff2c(0x800907FCu,0x1c2,0x46);
        FUN_8005ff2c(0x8009080Cu,0x1c1,7);
        FUN_8005ff2c(0x80090818u,0x1c3,7);
        FUN_8005ff2c(0x80090828u,0x1c4,0x46);
        FUN_8005ff2c(0x80090208u,0x356,0x46);
        FUN_8005ff2c(0x8008FC88u,0x342,0x46);
        FUN_8005ff2c(0x8008EED4u,0x234,0x47);
        FUN_8005ff2c(0x80090838u,0x1c5,0x2e);
        W32(0x800941C0, 600u);
        W32(0x800942CC, 600u);
        W32(0x80094348, (uint)FUN_800611f8(0x80090844u));
        W32(0x8009434C, (uint)FUN_800611f8(0x80090850u));
        W32(0x80094350, (uint)FUN_800611f8(0x8009085Cu));
        W32(0x80094354, (uint)FUN_800611f8(0x80090868u));
        W32(0x80094358, (uint)FUN_800611f8(0x80090874u));
        W32(0x8009435C, (uint)FUN_800611f8(0x80090880u));
        W32(0x80094360, (uint)FUN_800611f8(0x8009088Cu));
        W32(0x80094364, (uint)FUN_800611f8(0x80090898u));
        return;
    }
}
