// PS1 0x800142C4  FUN_800142c4
// Traduzido de: referencia/GAME/800142C4_FUN_800142c4.c
// "AIRBIKER.ACH" (0x8008D798) na area 0x2F com 0x3F.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800142C4)]
    public static void FUN_800142c4()
    {
        FUN_80060110(0x8008D798u, 0x2F, 0x3F);
        return;
    }
}
