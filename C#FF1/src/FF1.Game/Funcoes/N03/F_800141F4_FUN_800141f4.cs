// PS1 0x800141F4  FUN_800141f4
// Traduzido de: referencia/GAME/800141F4_FUN_800141f4.c
// "EXO1.ACH".."EXO4.ACH" (0x8008D72C, 0x8008D738, 0x8008D744, 0x8008D750) nas areas 0x28..0x2B, todas com 0x3D.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800141F4)]
    public static void FUN_800141f4()
    {
        FUN_80060110(0x8008D72Cu, 0x28, 0x3D);
        FUN_80060110(0x8008D738u, 0x29, 0x3D);
        FUN_80060110(0x8008D744u, 0x2A, 0x3D);
        FUN_80060110(0x8008D750u, 0x2B, 0x3D);
        return;
    }
}
