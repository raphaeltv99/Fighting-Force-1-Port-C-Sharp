// PS1 0x80034C20  FUN_80034c20
// Traduzido de: referencia/GAME/80034C20_FUN_80034c20.c
// Conjunto do estagio: abre a area 0x56, troca "DUMMY.DAT" (0x8008E53C) em 0x800947F0 e carrega
// "GENMALE.ADT" (0x8008E548) como -1; depois FUN_80013c8c e FUN_80013d40.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80034C20)]
    public static void FUN_80034c20()
    {
        FUN_80061448(0x56, U32(0x800947F0u));
        W32(0x800947F0u, (uint)FUN_800611f8(0x8008E53Cu));
        FUN_8001721c(0x8008E548u, -1);
        FUN_80013c8c();
        FUN_80013d40();
        return;
    }
}
