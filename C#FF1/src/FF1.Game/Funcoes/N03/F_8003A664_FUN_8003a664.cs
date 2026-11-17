// PS1 0x8003A664  FUN_8003a664
// Traduzido de: referencia/GAME/8003A664_FUN_8003a664.c
// Carrega a area 0x4b (nenhum modelo; so avanca o contador 0x80094844).
// Cada FUN_8005ff2c leva o endereco da string .MOD (lui 0x8009 + addiu -N), a area e o flag.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003A664)]
    public static void FUN_8003a664()
    {
        FUN_80061448(0x4b, U32(0x80094844));
        W32(0x80094844, U32(0x80094844) + U32(0x800947D0));
        return;
    }
}
