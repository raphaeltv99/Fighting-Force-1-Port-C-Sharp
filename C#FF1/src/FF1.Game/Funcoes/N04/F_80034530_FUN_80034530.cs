// PS1 0x80034530  FUN_80034530
// Traduzido de: referencia/GAME/80034530_FUN_80034530.c
// Conjunto do estagio: abre a area 0x55, troca "DUMMY.DAT" (0x8008E53C) em 0x800947F0 e carrega
// "GENMALE.ADT" (0x8008E548) como -1 e "GENBIGMA.ADT" (0x8008E554) como -3; depois FUN_800140c8
// e FUN_80013c8c.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80034530)]
    public static void FUN_80034530()
    {
        FUN_80061448(0x55, U32(0x800947F0u));
        W32(0x800947F0u, (uint)FUN_800611f8(0x8008E53Cu));
        FUN_8001721c(0x8008E548u, unchecked((int)0xFFFFFFFF));
        FUN_8001721c(0x8008E554u, unchecked((int)0xFFFFFFFD));
        FUN_800140c8();
        FUN_80013c8c();
        return;
    }
}
