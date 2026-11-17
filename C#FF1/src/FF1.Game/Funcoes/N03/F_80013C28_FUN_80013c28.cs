// PS1 0x80013C28  FUN_80013c28
// Traduzido de: referencia/GAME/80013C28_FUN_80013c28.c
// Conjunto da fase ALANA: FUN_80061448(0x4F, ...), nova area de "DUMMY.DAT" (0x8008D508),
// "ALANA.ACH" (0x8008D574) na area 3 com 0x27 e "ALANA.ADT" (0x8008D580) no destino 3.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80013C28)]
    public static void FUN_80013c28()
    {
        FUN_80061448(0x4F, U32(0x800947F0));
        W32(0x800947F0, (uint)FUN_800611f8(0x8008D508u));
        FUN_80060110(0x8008D574u, 3, 0x27);
        FUN_8001721c(0x8008D580u, 3);
        return;
    }
}
