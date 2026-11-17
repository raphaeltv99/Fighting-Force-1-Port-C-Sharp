// PS1 0x80013B60  FUN_80013b60
// Traduzido de: referencia/GAME/80013B60_FUN_80013b60.c
// Conjunto da fase MACE: FUN_80061448(0x4D, ...), nova area de "DUMMY.DAT" (0x8008D508),
// "MACE.ACH" (0x8008D544) na area 1 com 0x25 e "MACE.ADT" (0x8008D550) no destino 1.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80013B60)]
    public static void FUN_80013b60()
    {
        FUN_80061448(0x4D, U32(0x800947F0));
        W32(0x800947F0, (uint)FUN_800611f8(0x8008D508u));
        FUN_80060110(0x8008D544u, 1, 0x25);
        FUN_8001721c(0x8008D550u, 1);
        return;
    }
}
