// PS1 0x8005E400  FUN_8005e400
// Traduzido de: referencia/GAME/8005E400_FUN_8005e400.c
// Carrega os pacotes do estagio 33 (PDT/PPL/PBL/MPD).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E400)]
    public static void FUN_8005e400()
    {
        FUN_80067108(0x80093728u, 0x80093734u);
        FUN_80063900(0x80093740u, 0x8009374Cu);
        return;
    }
}
