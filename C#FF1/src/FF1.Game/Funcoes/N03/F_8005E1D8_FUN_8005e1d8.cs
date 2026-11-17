// PS1 0x8005E1D8  FUN_8005e1d8
// Traduzido de: referencia/GAME/8005E1D8_FUN_8005e1d8.c
// Carrega os pacotes do estagio 13 (BACK13 PDT/PPL, STG13 PBL/MPD).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E1D8)]
    public static void FUN_8005e1d8()
    {
        FUN_80067108(0x800935F0u, 0x800935FCu);
        FUN_80063900(0x80093608u, 0x80093614u);
        return;
    }
}
