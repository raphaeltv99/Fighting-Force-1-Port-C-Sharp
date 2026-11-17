// PS1 0x80036EDC  FUN_80036edc
// Traduzido de: referencia/GAME/80036EDC_FUN_80036edc.c
// Conjunto do estagio: abre a area 0x60, troca "DUMMY.DAT" (0x8008E53C) em 0x800947F0 e carrega
// "GENMALE.ADT" (0x8008E548) como -1; depois FUN_80013ecc, FUN_80013d6c e FUN_80013e48.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80036EDC)]
    public static void FUN_80036edc()
    {
        FUN_80061448(0x60, U32(0x800947F0u));
        W32(0x800947F0u, (uint)FUN_800611f8(0x8008E53Cu));
        FUN_8001721c(0x8008E548u, -1);
        FUN_80013ecc();
        FUN_80013d6c();
        FUN_80013e48();
        return;
    }
}
