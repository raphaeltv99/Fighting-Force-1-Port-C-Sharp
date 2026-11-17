// PS1 0x80013A98  FUN_80013a98
// Traduzido de: referencia/GAME/80013A98_FUN_80013a98.c
// Carrega os dados da fase HAWK: libera/redimensiona a area de 0x800947F0 com FUN_80061448(0x4C, ...),
// guarda a nova area de "DUMMY.DAT" (0x8008D508), carrega "HAWK.ACH" (0x8008D514) na area 0x24 e
// "HAWK.ADT" (0x8008D520) no destino 0.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80013A98)]
    public static void FUN_80013a98()
    {
        FUN_80061448(0x4C, U32(0x800947F0));
        W32(0x800947F0, (uint)FUN_800611f8(0x8008D508u));
        FUN_80060110(0x8008D514u, 0, 0x24);
        FUN_8001721c(0x8008D520u, 0);
        return;
    }
}
