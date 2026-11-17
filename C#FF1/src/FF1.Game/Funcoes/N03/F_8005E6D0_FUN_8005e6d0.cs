// PS1 0x8005E6D0  FUN_8005e6d0
// Traduzido de: referencia/GAME/8005E6D0_FUN_8005e6d0.c
// Carrega os pacotes PDT/PPL do estagio 62 e PBL/MPD do estagio 67.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E6D0)]
    public static void FUN_8005e6d0()
    {
        FUN_80067108(0x800937E8u, 0x800937F4u);
        FUN_80063900(0x80093890u, 0x8009389Cu);
        return;
    }
}
