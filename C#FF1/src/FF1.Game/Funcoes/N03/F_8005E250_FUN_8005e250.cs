// PS1 0x8005E250  FUN_8005e250
// Traduzido de: referencia/GAME/8005E250_FUN_8005e250.c
// Carrega os pacotes do estagio 14 (PDT/PPL) e do estagio 15 (PBL/MPD).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E250)]
    public static void FUN_8005e250()
    {
        FUN_80067108(0x80093638u, 0x80093644u);
        FUN_80063900(0x80093650u, 0x8009365Cu);
        return;
    }
}
