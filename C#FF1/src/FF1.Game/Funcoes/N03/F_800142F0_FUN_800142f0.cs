// PS1 0x800142F0  FUN_800142f0
// Traduzido de: referencia/GAME/800142F0_FUN_800142f0.c
// "GENFMALE.ADT" (0x8008D7A8) e "JET.ADT" (0x8008D7B8) no destino 0x30; "JET.ACH" (0x8008D7C0) na area 0x30 com 0x40.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800142F0)]
    public static void FUN_800142f0()
    {
        FUN_8001721c(0x8008D7A8u, 0x30);
        FUN_8001721c(0x8008D7B8u, 0x30);
        FUN_80060110(0x8008D7C0u, 0x30, 0x40);
        return;
    }
}
