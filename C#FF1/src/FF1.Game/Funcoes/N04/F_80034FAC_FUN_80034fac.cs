// PS1 0x80034FAC  FUN_80034fac
// Traduzido de: referencia/GAME/80034FAC_FUN_80034fac.c
// Conjunto do estagio: abre a area 0x57, troca "DUMMY.DAT" (0x8008E53C) em 0x800947F0 e carrega
// "GENMALE.ADT" (0x8008E548) como -1 e "GENBIGMA.ADT" (0x8008E554) como -3; depois FUN_80013c8c,
// FUN_800140c8 e FUN_80014008.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80034FAC)]
    public static void FUN_80034fac()
    {
        FUN_80061448(0x57, U32(0x800947F0u));
        W32(0x800947F0u, (uint)FUN_800611f8(0x8008E53Cu));
        FUN_8001721c(0x8008E548u, -1);
        FUN_8001721c(0x8008E554u, -3);
        FUN_80013c8c();
        FUN_800140c8();
        FUN_80014008();
        return;
    }
}
