// PS1 0x8005E148  FUN_8005e148
// Traduzido de: referencia/GAME/8005E148_FUN_8005e148.c
// Carrega os pacotes do estagio 11 (PDT/PPL/PBL/MPD).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E148)]
    public static void FUN_8005e148()
    {
        FUN_80067108(0x80093590u, 0x8009359Cu);
        FUN_80063900(0x800935A8u, 0x800935B4u);
        return;
    }
}
