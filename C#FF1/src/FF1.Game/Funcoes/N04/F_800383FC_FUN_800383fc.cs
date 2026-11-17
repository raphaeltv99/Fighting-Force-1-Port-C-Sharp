// PS1 0x800383FC  FUN_800383fc
// Traduzido de: referencia/GAME/800383FC_FUN_800383fc.c
// Conjunto do estagio: abre a area 0x66, troca "DUMMY.DAT" (0x8008E53C) em 0x800947F0 e carrega
// "GENMALE.ADT" (0x8008E548) como -1 e "GENFMALE.ADT" (0x8008EC7C) como -2; depois FUN_80014130,
// FUN_8001409c, FUN_80014170 e FUN_800142c4.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800383FC)]
    public static void FUN_800383fc()
    {
        FUN_80061448(0x66, U32(0x800947F0u));
        W32(0x800947F0u, (uint)FUN_800611f8(0x8008E53Cu));
        FUN_8001721c(0x8008E548u, -1);
        FUN_8001721c(0x8008EC7Cu, -2);
        FUN_80014130();
        FUN_8001409c();
        FUN_80014170();
        FUN_800142c4();
        return;
    }
}
