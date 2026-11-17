// PS1 0x80039E18  FUN_80039e18
// Traduzido de: referencia/GAME/80039E18_FUN_80039e18.c
// Carrega os modelos da area 0x46 (cercas, hangares, muro) e as texturas C6_*.CCT.
// Cada FUN_8005ff2c leva o endereco da string .MOD (lui 0x8009 + addiu -N), a area e o flag.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80039E18)]
    public static void FUN_80039e18()
    {
        FUN_80061448(0x46, U32(0x80094844));
        W32(0x80094844, U32(0x80094844) + U32(0x800947D0));
        FUN_8005ff2c(0x8008FAA4u,0x147,0x15);
        FUN_8005ff2c(0x8008FAB0u,0x148,0x15);
        FUN_8005ff2c(0x8008FABCu,0x149,0x15);
        FUN_8005ff2c(0x8008FAC8u,0x14a,0x15);
        FUN_8005ff2c(0x80090644u,0x15c,0x15);
        FUN_8005ff2c(0x8008FAECu,0x14d,0x15);
        FUN_8005ff2c(0x8008FAFCu,0x14e,0x15);
        FUN_8005ff2c(0x8008FB0Cu,0x14f,0x15);
        FUN_8005ff2c(0x8008FB1Cu,0x150,0x15);
        FUN_8005ff2c(0x8008FB2Cu,0x151,0x15);
        FUN_8005ff2c(0x8008FB3Cu,0x152,0x15);
        FUN_8005ff2c(0x8008FB4Cu,0x153,0x15);
        FUN_8005ff2c(0x8008FAD4u,0x14b,0x15);
        FUN_8005ff2c(0x8008FB58u,0x154,0x15);
        FUN_8005ff2c(0x80090650u,0x358,0x46);
        W32(0x800941C0, 500u);
        W32(0x800942CC, 500u);
        W32(0x80094348, (uint)FUN_800611f8(0x8009065Cu));
        W32(0x8009434C, (uint)FUN_800611f8(0x80090668u));
        return;
    }
}
