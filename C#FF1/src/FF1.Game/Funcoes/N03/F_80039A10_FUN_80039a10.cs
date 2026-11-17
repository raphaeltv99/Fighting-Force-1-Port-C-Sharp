// PS1 0x80039A10  FUN_80039a10
// Traduzido de: referencia/GAME/80039A10_FUN_80039a10.c
// Carrega os modelos da area 0x44 (rua, carros) e as texturas C3_*.CCT.
// Cada FUN_8005ff2c leva o endereco da string .MOD (lui 0x8009 + addiu -N), a area e o flag.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80039A10)]
    public static void FUN_80039a10()
    {
        FUN_80061448(0x44, U32(0x80094844));
        W32(0x80094844, U32(0x80094844) + U32(0x800947D0));
        FUN_8005ff2c(0x80090564u,0x25b,0);
        FUN_8005ff2c(0x8008EDB4u,0x9c,0xd);
        FUN_8005ff2c(0x8008EDC4u,0x9d,0xd);
        FUN_8005ff2c(0x8008ED9Cu,0x9a,0xd);
        FUN_8005ff2c(0x8008ED90u,0x99,0xd);
        FUN_8005ff2c(0x8008ED78u,0x95,0xd);
        FUN_8005ff2c(0x8008ED84u,0x96,0xd);
        FUN_8005ff2c(0x8008EF7Cu,0x98,0xd);
        FUN_8005ff2c(0x8008EFA0u,0x97,0xd);
        FUN_8005ff2c(0x8008EDE0u,0x349,0x46);
        FUN_8005ff2c(0x8008EE24u,0x34a,0x46);
        FUN_8005ff2c(0x8008EE6Cu,0x34c,0x46);
        FUN_8005ff2c(0x8008EE78u,0x34b,0x46);
        FUN_8005ff2c(0x8008EE84u,0x34d,0x46);
        FUN_8005ff2c(0x80090570u,0x34e,0x46);
        FUN_8005ff2c(0x80090580u,0x34f,0x46);
        FUN_8005ff2c(0x8008E7C0u,0x350,0x46);
        FUN_8005ff2c(0x8008F040u,0x351,0x46);
        FUN_8005ff2c(0x80090590u,0x352,0x46);
        W32(0x800942CC, 500u);
        W32(0x800941C0, 400u);
        W32(0x80094348, (uint)FUN_800611f8(0x8009059Cu));
        W32(0x8009434C, (uint)FUN_800611f8(0x800905A8u));
        W32(0x80094350, (uint)FUN_800611f8(0x800905B4u));
        W32(0x80094354, (uint)FUN_800611f8(0x800905C0u));
        W32(0x80094358, (uint)FUN_800611f8(0x800905CCu));
        W32(0x8009435C, (uint)FUN_800611f8(0x800905D8u));
        W32(0x80094360, (uint)FUN_800611f8(0x800905E4u));
        W32(0x80094364, (uint)FUN_800611f8(0x800905F0u));
        return;
    }
}
