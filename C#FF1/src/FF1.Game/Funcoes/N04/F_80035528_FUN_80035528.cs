// PS1 0x80035528  FUN_80035528
// Traduzido de: referencia/GAME/80035528_FUN_80035528.c
// Conjunto do estagio: abre a area 0x5A, troca "DUMMY.DAT" (0x8008E53C) em 0x800947F0 e carrega
// "GENMALE.ADT" (0x8008E548), "CASBIKER.ADT" (0x8008ED5C) e "BIKE.ADT" (0x8008ED6C), todos -1;
// depois FUN_80013d6c, FUN_80013d98, FUN_80013e48, FUN_80014008 e FUN_8001425c.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80035528)]
    public static void FUN_80035528()
    {
        FUN_80061448(0x5A, U32(0x800947F0u));
        W32(0x800947F0u, (uint)FUN_800611f8(0x8008E53Cu));
        FUN_8001721c(0x8008E548u, -1);
        FUN_8001721c(0x8008ED5Cu, -1);
        FUN_8001721c(0x8008ED6Cu, -1);
        FUN_80013d6c();
        FUN_80013d98();
        FUN_80013e48();
        FUN_80014008();
        FUN_8001425c();
        return;
    }
}
