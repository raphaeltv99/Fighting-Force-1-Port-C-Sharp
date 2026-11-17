// PS1 0x80038C28  FUN_80038c28
// Traduzido de: referencia/GAME/80038C28_FUN_80038c28.c
// Conjunto do estagio: abre a area 0x69, troca "DUMMY.DAT" (0x8008E53C) em 0x800947F0 e chama
// FUN_800142f0.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80038C28)]
    public static void FUN_80038c28()
    {
        FUN_80061448(0x69, U32(0x800947F0u));
        W32(0x800947F0u, (uint)FUN_800611f8(0x8008E53Cu));
        FUN_800142f0();
        return;
    }
}
