// PS1 0x80038068  FUN_80038068
// Traduzido de: referencia/GAME/80038068_FUN_80038068.c
// Abre a area 0x37, soma 0x800947D0 em 0x80094844 e chama FUN_80037ba0.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80038068)]
    public static void FUN_80038068()
    {
        FUN_80061448(0x37, U32(0x80094844u));
        W32(0x80094844u, U32(0x80094844u) + U32(0x800947D0u));
        FUN_80037ba0();
        return;
    }
}
