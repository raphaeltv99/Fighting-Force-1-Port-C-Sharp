// PS1 0x80035184  FUN_80035184
// Traduzido de: referencia/GAME/80035184_FUN_80035184.c
// Conjunto do estagio: abre a area 0x58, troca "DUMMY.DAT" (0x8008E53C) em 0x800947F0 e carrega
// "GENMALE.ADT" (0x8008E548) como -1 e "GENBIGMA.ADT" (0x8008E554) como -3; depois FUN_800140c8
// e FUN_80014008.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80035184)]
    public static void FUN_80035184()
    {
        FUN_80061448(0x58, U32(0x800947F0u));
        W32(0x800947F0u, (uint)FUN_800611f8(0x8008E53Cu));
        FUN_8001721c(0x8008E548u, -1);
        FUN_8001721c(0x8008E554u, -3);
        FUN_800140c8();
        FUN_80014008();
        return;
    }
}
