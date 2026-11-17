// PS1 0x8003532C  FUN_8003532c
// Traduzido de: referencia/GAME/8003532C_FUN_8003532c.c
// Conjunto do estagio: abre a area 0x59, troca "DUMMY.DAT" (0x8008E53C) em 0x800947F0 e carrega
// "GENFMALE.ADT" (0x8008EC7C) como -2; depois FUN_80013f74 e FUN_80013f0c.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003532C)]
    public static void FUN_8003532c()
    {
        FUN_80061448(0x59, U32(0x800947F0u));
        W32(0x800947F0u, (uint)FUN_800611f8(0x8008E53Cu));
        FUN_8001721c(0x8008EC7Cu, -2);
        FUN_80013f74();
        FUN_80013f0c();
        return;
    }
}
