// PS1 0x80036804  FUN_80036804
// Traduzido de: referencia/GAME/80036804_FUN_80036804.c
// Conjunto do estagio: abre a area 0x5E, troca "DUMMY.DAT" (0x8008E53C) em 0x800947F0 e carrega
// GENMALE.ADT (0x8008E548), MONKEY.ADT (0x8008F44C), CASBIKER.ADT (0x8008ED5C), BIKE.ADT
// (0x8008ED6C) e TRAMP.ADT (0x8008F458), todos -1; depois FUN_80013fdc, FUN_80013df0,
// FUN_80013e1c, FUN_8001425c e FUN_800143b4.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80036804)]
    public static void FUN_80036804()
    {
        FUN_80061448(0x5E, U32(0x800947F0u));
        W32(0x800947F0u, (uint)FUN_800611f8(0x8008E53Cu));
        FUN_8001721c(0x8008E548u, -1);
        FUN_8001721c(0x8008F44Cu, -1);
        FUN_8001721c(0x8008ED5Cu, -1);
        FUN_8001721c(0x8008ED6Cu, -1);
        FUN_8001721c(0x8008F458u, -1);
        FUN_80013fdc();
        FUN_80013df0();
        FUN_80013e1c();
        FUN_8001425c();
        FUN_800143b4();
        return;
    }
}
