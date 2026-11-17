// PS1 0x8005E898  FUN_8005e898
// Traduzido de: referencia/GAME/8005E898_FUN_8005e898.c
// Carrega os pacotes do estagio C6 (PDT/PPL/PBL/MPD).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E898)]
    public static void FUN_8005e898()
    {
        FUN_80067108(0x80093980u, 0x8009398Cu);
        FUN_80063900(0x80093998u, 0x800939A4u);
        return;
    }
}
