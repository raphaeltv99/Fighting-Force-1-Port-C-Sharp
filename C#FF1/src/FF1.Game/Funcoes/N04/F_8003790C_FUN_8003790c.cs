// PS1 0x8003790C  FUN_8003790c
// Traduzido de: referencia/GAME/8003790C_FUN_8003790c.c
// Conjunto do estagio: abre a area 0x63, troca "DUMMY.DAT" (0x8008E53C) em 0x800947F0 e carrega
// GENMALE.ADT (0x8008E548) e TRAMP.ADT (0x8008F458) como -1 e GENFMALE.ADT (0x8008EC7C) como -2;
// depois FUN_800143b4, FUN_80014070, FUN_80013df0 e FUN_80013e1c.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003790C)]
    public static void FUN_8003790c()
    {
        FUN_80061448(0x63, U32(0x800947F0u));
        W32(0x800947F0u, (uint)FUN_800611f8(0x8008E53Cu));
        FUN_8001721c(0x8008E548u, -1);
        FUN_8001721c(0x8008EC7Cu, -2);
        FUN_8001721c(0x8008F458u, -1);
        FUN_800143b4();
        FUN_80014070();
        FUN_80013df0();
        FUN_80013e1c();
        return;
    }
}
