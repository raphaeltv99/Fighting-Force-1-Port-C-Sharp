// PS1 0x8005E688  FUN_8005e688
// Traduzido de: referencia/GAME/8005E688_FUN_8005e688.c
// Carrega os pacotes PDT/PPL do estagio 61 e PBL/MPD do estagio 66.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E688)]
    public static void FUN_8005e688()
    {
        FUN_80067108(0x800937B8u, 0x800937C4u);
        FUN_80063900(0x80093878u, 0x80093884u);
        return;
    }
}
