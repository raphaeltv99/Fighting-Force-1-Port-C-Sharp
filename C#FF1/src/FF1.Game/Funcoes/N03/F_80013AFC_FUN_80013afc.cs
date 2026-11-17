// PS1 0x80013AFC  FUN_80013afc
// Traduzido de: referencia/GAME/80013AFC_FUN_80013afc.c
// Igual a FUN_80013a98 para o segundo conjunto da fase HAWK: FUN_80061448(0x50, ...), nova area de
// "DUMMY.DAT" (0x8008D508), "HAWK2.ACH" (0x8008D52C) na area 4 com 0x28 e "HAWK2.ADT" (0x8008D538)
// no destino 4.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80013AFC)]
    public static void FUN_80013afc()
    {
        FUN_80061448(0x50, U32(0x800947F0));
        W32(0x800947F0, (uint)FUN_800611f8(0x8008D508u));
        FUN_80060110(0x8008D52Cu, 4, 0x28);
        FUN_8001721c(0x8008D538u, 4);
        return;
    }
}
