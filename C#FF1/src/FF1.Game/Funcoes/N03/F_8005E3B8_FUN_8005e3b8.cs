// PS1 0x8005E3B8  FUN_8005e3b8
// Traduzido de: referencia/GAME/8005E3B8_FUN_8005e3b8.c
// Carrega os pacotes PDT/PPL do estagio 32 e PBL/MPD do estagio 32B.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E3B8)]
    public static void FUN_8005e3b8()
    {
        FUN_80067108(0x800936E0u, 0x800936ECu);
        FUN_80063900(0x80093710u, 0x8009371Cu);
        return;
    }
}
