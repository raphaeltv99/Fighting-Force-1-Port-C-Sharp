// PS1 0x800364AC  FUN_800364ac
// Traduzido de: referencia/GAME/800364AC_FUN_800364ac.c
// Conjunto do estagio: abre a area 0x5D, troca "DUMMY.DAT" (0x8008E53C) em 0x800947F0 e carrega
// GENMALE.ADT (0x8008E548), MONKEY.ADT (0x8008F44C), CASBIKER.ADT (0x8008ED5C), BIKE.ADT
// (0x8008ED6C) e TRAMP.ADT (0x8008F458), todos -1; depois FUN_8001425c, FUN_80013fdc,
// FUN_80013df0, FUN_80013e1c e FUN_800143b4.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800364AC)]
    public static void FUN_800364ac()
    {
        FUN_80061448(0x5D, U32(0x800947F0u));
        W32(0x800947F0u, (uint)FUN_800611f8(0x8008E53Cu));
        FUN_8001721c(0x8008E548u, -1);
        FUN_8001721c(0x8008F44Cu, -1);
        FUN_8001721c(0x8008ED5Cu, -1);
        FUN_8001721c(0x8008ED6Cu, -1);
        FUN_8001721c(0x8008F458u, -1);
        FUN_8001425c();
        FUN_80013fdc();
        FUN_80013df0();
        FUN_80013e1c();
        FUN_800143b4();
        return;
    }
}
