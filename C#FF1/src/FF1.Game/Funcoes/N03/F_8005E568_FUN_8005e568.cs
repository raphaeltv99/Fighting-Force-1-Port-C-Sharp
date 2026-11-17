// PS1 0x8005E568  FUN_8005e568
// Traduzido de: referencia/GAME/8005E568_FUN_8005e568.c
// Carrega os pacotes do estagio 62 (PDT/PPL/PBL/MPD).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E568)]
    public static void FUN_8005e568()
    {
        FUN_80067108(0x800937E8u, 0x800937F4u);
        FUN_80063900(0x80093800u, 0x8009380Cu);
        return;
    }
}
