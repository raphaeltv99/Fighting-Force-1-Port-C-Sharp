// PS1 0x80036B5C  FUN_80036b5c
// Traduzido de: referencia/GAME/80036B5C_FUN_80036b5c.c
// Conjunto do estagio: abre a area 0x5F, troca "DUMMY.DAT" (0x8008E53C) em 0x800947F0 e carrega
// "GENMALE.ADT" (0x8008E548) como -1 e "GENFMALE.ADT" (0x8008EC7C) como -2; depois FUN_80014070
// e FUN_80013ecc.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80036B5C)]
    public static void FUN_80036b5c()
    {
        FUN_80061448(0x5F, U32(0x800947F0u));
        W32(0x800947F0u, (uint)FUN_800611f8(0x8008E53Cu));
        FUN_8001721c(0x8008E548u, -1);
        FUN_8001721c(0x8008EC7Cu, -2);
        FUN_80014070();
        FUN_80013ecc();
        return;
    }
}
