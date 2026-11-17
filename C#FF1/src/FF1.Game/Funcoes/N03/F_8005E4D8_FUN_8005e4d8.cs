// PS1 0x8005E4D8  FUN_8005e4d8
// Traduzido de: referencia/GAME/8005E4D8_FUN_8005e4d8.c
// Carrega os pacotes PDT/PPL do estagio 11 e PBL/MPD do estagio 51.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E4D8)]
    public static void FUN_8005e4d8()
    {
        FUN_80067108(0x80093590u, 0x8009359Cu);
        FUN_80063900(0x800937A0u, 0x800937ACu);
        return;
    }
}
