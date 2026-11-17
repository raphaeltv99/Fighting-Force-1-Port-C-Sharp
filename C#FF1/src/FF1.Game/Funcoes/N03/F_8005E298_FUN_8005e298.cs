// PS1 0x8005E298  FUN_8005e298
// Traduzido de: referencia/GAME/8005E298_FUN_8005e298.c
// Carrega os pacotes do estagio 21 (PDT/PPL/PBL/MPD).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E298)]
    public static void FUN_8005e298()
    {
        FUN_80067108(0x80093668u, 0x80093674u);
        FUN_80063900(0x80093680u, 0x8009368Cu);
        return;
    }
}
