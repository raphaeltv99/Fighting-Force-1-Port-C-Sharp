// PS1 0x8005E490  FUN_8005e490
// Traduzido de: referencia/GAME/8005E490_FUN_8005e490.c
// Carrega os pacotes PDT/PPL do estagio 33A e PBL/MPD do estagio 41.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E490)]
    public static void FUN_8005e490()
    {
        FUN_80067108(0x80093758u, 0x80093764u);
        FUN_80063900(0x80093788u, 0x80093794u);
        return;
    }
}
