// PS1 0x80035CD8  FUN_80035cd8
// Traduzido de: referencia/GAME/80035CD8_FUN_80035cd8.c
// Conjunto do estagio: abre a area 0x5C, troca "DUMMY.DAT" (0x8008E53C) em 0x800947F0 e carrega
// "GENMALE.ADT" (0x8008E548) como -1; depois FUN_80013c8c, FUN_80013dc4, FUN_80013ea0,
// FUN_80014008 e FUN_80013d40.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80035CD8)]
    public static void FUN_80035cd8()
    {
        FUN_80061448(0x5C, U32(0x800947F0u));
        W32(0x800947F0u, (uint)FUN_800611f8(0x8008E53Cu));
        FUN_8001721c(0x8008E548u, -1);
        FUN_80013c8c();
        FUN_80013dc4();
        FUN_80013ea0();
        FUN_80014008();
        FUN_80013d40();
        return;
    }
}
