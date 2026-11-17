// PS1 0x8005E520  FUN_8005e520
// Traduzido de: referencia/GAME/8005E520_FUN_8005e520.c
// Carrega os pacotes do estagio 61 (PDT/PPL/PBL/MPD).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E520)]
    public static void FUN_8005e520()
    {
        FUN_80067108(0x800937B8u, 0x800937C4u);
        FUN_80063900(0x800937D0u, 0x800937DCu);
        return;
    }
}
