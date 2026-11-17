// PS1 0x8005E850  FUN_8005e850
// Traduzido de: referencia/GAME/8005E850_FUN_8005e850.c
// Carrega os pacotes do estagio C5 (PDT/PPL/PBL/MPD).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E850)]
    public static void FUN_8005e850()
    {
        FUN_80067108(0x80093950u, 0x8009395Cu);
        FUN_80063900(0x80093968u, 0x80093974u);
        return;
    }
}
