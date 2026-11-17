// PS1 0x800394A0  FUN_800394a0
// Traduzido de: referencia/GAME/800394A0_FUN_800394a0.c
// Conjunto do estagio: abre a area 0x6D, troca "DUMMY.DAT" (0x8008E53C) em 0x800947F0 e chama
// FUN_80013f0c.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800394A0)]
    public static void FUN_800394a0()
    {
        FUN_80061448(0x6D, U32(0x800947F0u));
        W32(0x800947F0u, (uint)FUN_800611f8(0x8008E53Cu));
        FUN_80013f0c();
        return;
    }
}
