// PS1 0x80038B0C  FUN_80038b0c
// Traduzido de: referencia/GAME/80038B0C_FUN_80038b0c.c
// Carrega os modelos da area 0x3b (nave, caixote, tambores, paleta e empilhadeira).
// Cada FUN_8005ff2c leva o endereco da string .MOD (lui 0x8009 + addiu -N), a area e o flag.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80038B0C)]
    public static void FUN_80038b0c()
    {
        FUN_80061448(0x3b, U32(0x80094844));
        W32(0x80094844, U32(0x80094844) + U32(0x800947D0));
        FUN_8005ff2c(0x80090214u,0x16d,0x16);
        FUN_8005ff2c(0x8008EE9Cu,0x16f,0x46);
        FUN_8005ff2c(0x8008EFDCu,0x229,0x46);
        FUN_8005ff2c(0x8008EFCCu,0x21f,0x46);
        FUN_8005ff2c(0x8008FE78u,0x17f,0x46);
        FUN_8005ff2c(0x80090220u,0x188,0x46);
        FUN_8005ff2c(0x80090230u,0x189,0x46);
        FUN_8005ff2c(0x80090240u,0x18a,0x46);
        FUN_8005ff2c(0x8008FE58u,0x17d,0x46);
        FUN_8005ff2c(0x8008FE68u,0x17e,0x47);
        W32(0x800820A0, U32(0x80081CDC));
        return;
    }
}
