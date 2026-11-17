// PS1 0x8003593C  FUN_8003593c
// Traduzido de: referencia/GAME/8003593C_FUN_8003593c.c
// Conjunto do estagio: abre a area 0x5B, troca "DUMMY.DAT" (0x8008E53C) em 0x800947F0 e
// chama FUN_800140f4.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003593C)]
    public static void FUN_8003593c()
    {
        FUN_80061448(0x5B, U32(0x800947F0u));
        W32(0x800947F0u, (uint)FUN_800611f8(0x8008E53Cu));
        FUN_800140f4();
        return;
    }
}
