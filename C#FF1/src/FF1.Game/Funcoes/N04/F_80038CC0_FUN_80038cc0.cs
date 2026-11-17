// PS1 0x80038CC0  FUN_80038cc0
// Traduzido de: referencia/GAME/80038CC0_FUN_80038cc0.c
// Conjunto do estagio: abre a area 0x6A, troca "DUMMY.DAT" (0x8008E53C) em 0x800947F0 e chama
// FUN_80014378.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80038CC0)]
    public static void FUN_80038cc0()
    {
        FUN_80061448(0x6A, U32(0x800947F0u));
        W32(0x800947F0u, (uint)FUN_800611f8(0x8008E53Cu));
        FUN_80014378();
        return;
    }
}
