// PS1 0x8005E5B0  FUN_8005e5b0
// Traduzido de: referencia/GAME/8005E5B0_FUN_8005e5b0.c
// Carrega os pacotes do estagio 63 (PDT/PPL/PBL/MPD).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E5B0)]
    public static void FUN_8005e5b0()
    {
        FUN_80067108(0x80093818u, 0x80093824u);
        FUN_80063900(0x80093830u, 0x8009383Cu);
        return;
    }
}
