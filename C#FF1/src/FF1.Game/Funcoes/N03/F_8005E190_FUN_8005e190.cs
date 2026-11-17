// PS1 0x8005E190  FUN_8005e190
// Traduzido de: referencia/GAME/8005E190_FUN_8005e190.c
// Carrega os pacotes do estagio 12 (PDT/PPL/PBL/MPD).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E190)]
    public static void FUN_8005e190()
    {
        FUN_80067108(0x800935C0u, 0x800935CCu);
        FUN_80063900(0x800935D8u, 0x800935E4u);
        return;
    }
}
