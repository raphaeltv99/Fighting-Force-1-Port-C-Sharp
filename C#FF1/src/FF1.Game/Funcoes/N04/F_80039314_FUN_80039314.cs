// PS1 0x80039314  FUN_80039314
// Traduzido de: referencia/GAME/80039314_FUN_80039314.c
// Conjunto do estagio: abre a area 0x6C, troca "DUMMY.DAT" (0x8008E53C) em 0x800947F0,
// registra GENMALE (0x8008E548) com -1 e chama os tres sub-loaders.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80039314)]
    public static void FUN_80039314()
    {
        FUN_80061448(0x6C, U32(0x800947F0u));
        W32(0x800947F0u, (uint)FUN_800611f8(0x8008E53Cu));
        FUN_8001721c(0x8008E548u, unchecked((int)0xFFFFFFFF));
        FUN_80014130();
        FUN_80014170();
        FUN_800142c4();
        return;
    }
}
