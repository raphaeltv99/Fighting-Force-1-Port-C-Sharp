// PS1 0x800387C8  FUN_800387c8
// Traduzido de: referencia/GAME/800387C8_FUN_800387c8.c
// Conjunto do estagio: abre a area 0x67, troca "DUMMY.DAT" (0x8008E53C) em 0x800947F0 e carrega
// "GENMALE.ADT" (0x8008E548) como -1 e "GENFMALE.ADT" (0x8008EC7C) como -2; depois FUN_8001419c,
// FUN_80014130, FUN_8001409c, FUN_80014170 e FUN_800142c4.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800387C8)]
    public static void FUN_800387c8()
    {
        FUN_80061448(0x67, U32(0x800947F0u));
        W32(0x800947F0u, (uint)FUN_800611f8(0x8008E53Cu));
        FUN_8001721c(0x8008E548u, -1);
        FUN_8001721c(0x8008EC7Cu, -2);
        FUN_8001419c();
        FUN_80014130();
        FUN_8001409c();
        FUN_80014170();
        FUN_800142c4();
        return;
    }
}
