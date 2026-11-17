// PS1 0x80038F6C  FUN_80038f6c
// Traduzido de: referencia/GAME/80038F6C_FUN_80038f6c.c
// Conjunto do estagio: abre a area 0x6B, troca "DUMMY.DAT" (0x8008E53C) em 0x800947F0,
// registra GENMALE (0x8008E548) e CRYO (0x8009025C) ambos com -1 e chama os tres sub-loaders.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80038F6C)]
    public static void FUN_80038f6c()
    {
        FUN_80061448(0x6B, U32(0x800947F0u));
        W32(0x800947F0u, (uint)FUN_800611f8(0x8008E53Cu));
        FUN_8001721c(0x8008E548u, unchecked((int)0xFFFFFFFF));
        FUN_8001721c(0x8009025Cu, unchecked((int)0xFFFFFFFF));
        FUN_800141c8();
        FUN_800141f4();
        FUN_800143e0();
        return;
    }
}
