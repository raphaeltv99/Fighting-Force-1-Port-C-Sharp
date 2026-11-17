// PS1 0x80038C70  FUN_80038c70
// Traduzido de: referencia/GAME/80038C70_FUN_80038c70.c
// Abre a area 0x3C sobre 0x80094844, avanca 0x80094844 com 0x800947D0 e chama FUN_80037ba0.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80038C70)]
    public static void FUN_80038c70()
    {
        FUN_80061448(0x3C, U32(0x80094844u));
        W32(0x80094844u, U32(0x80094844u) + U32(0x800947D0u));
        FUN_80037ba0();
        return;
    }
}
