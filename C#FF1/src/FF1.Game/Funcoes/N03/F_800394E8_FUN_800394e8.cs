// PS1 0x800394E8  FUN_800394e8
// Traduzido de: referencia/GAME/800394E8_FUN_800394e8.c
// Carrega os modelos da area 0x40 (portao final e caixote) e reinicia as cinco entradas 0x800820A0..0xB4.
// Cada FUN_8005ff2c leva o endereco da string .MOD (lui 0x8009 + addiu -N), a area e o flag.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800394E8)]
    public static void FUN_800394e8()
    {
        FUN_80061448(0x40, U32(0x80094844));
        W32(0x80094844, U32(0x80094844) + U32(0x800947D0));
        FUN_8005ff2c(0x800904C4u,0x1bb,0x1c);
        FUN_8005ff2c(0x8008EE9Cu,0x197,0x1c);
        W32(0x800820A0, U32(0x80081D7C));
        W32(0x800820A8, U32(0x80081D7C));
        W32(0x800820B4, U32(0x80081D7C));
        W32(0x800820A4, U32(0x80081D7C));
        W32(0x800820AC, U32(0x80081D7C));
        return;
    }
}
