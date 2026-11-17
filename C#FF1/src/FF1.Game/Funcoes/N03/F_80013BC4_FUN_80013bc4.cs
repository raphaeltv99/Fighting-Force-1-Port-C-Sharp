// PS1 0x80013BC4  FUN_80013bc4
// Traduzido de: referencia/GAME/80013BC4_FUN_80013bc4.c
// Conjunto da fase SMASHER: FUN_80061448(0x4E, ...), nova area de "DUMMY.DAT" (0x8008D508),
// "SMASHER.ACH" (0x8008D55C) na area 2 com 0x26 e "SMASHER.ADT" (0x8008D568) no destino 2.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80013BC4)]
    public static void FUN_80013bc4()
    {
        FUN_80061448(0x4E, U32(0x800947F0));
        W32(0x800947F0, (uint)FUN_800611f8(0x8008D508u));
        FUN_80060110(0x8008D55Cu, 2, 0x26);
        FUN_8001721c(0x8008D568u, 2);
        return;
    }
}
