// PS1 0x8005E448  FUN_8005e448
// Traduzido de: referencia/GAME/8005E448_FUN_8005e448.c
// Carrega os pacotes do estagio 33A (PDT/PPL/PBL/MPD).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E448)]
    public static void FUN_8005e448()
    {
        FUN_80067108(0x80093758u, 0x80093764u);
        FUN_80063900(0x80093770u, 0x8009377Cu);
        return;
    }
}
