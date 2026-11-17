// PS1 0x80039FDC  FUN_80039fdc
// Traduzido de: referencia/GAME/80039FDC_FUN_80039fdc.c
// Carrega os modelos da area 0x47 (ilha, barcos e SeaHawk) e as texturas C7_*.CCT.
// Cada FUN_8005ff2c leva o endereco da string .MOD (lui 0x8009 + addiu -N), a area e o flag.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80039FDC)]
    public static void FUN_80039fdc()
    {
        FUN_80061448(0x47, U32(0x80094844));
        W32(0x80094844, U32(0x80094844) + U32(0x800947D0));
        FUN_8005ff2c(0x80090674u,0x1bd,0x1f);
        FUN_8005ff2c(0x80090684u,0x354,0x1f);
        FUN_8005ff2c(0x8008FEB8u,0x355,0x46);
        FUN_8005ff2c(0x80090208u,0x356,0x46);
        FUN_8005ff2c(0x8008FC88u,0x342,0x46);
        FUN_8005ff2c(0x8008EED4u,0x234,0x47);
        W32(0x800941C0, 500u);
        W32(0x800942CC, 500u);
        W32(0x80094348, (uint)FUN_800611f8(0x80090690u));
        W32(0x8009434C, (uint)FUN_800611f8(0x8009069Cu));
        W32(0x80094350, (uint)FUN_800611f8(0x800906A8u));
        W32(0x80094354, (uint)FUN_800611f8(0x800906B4u));
        W32(0x80094358, (uint)FUN_800611f8(0x800906C0u));
        W32(0x8009435C, (uint)FUN_800611f8(0x800906CCu));
        return;
    }
}
