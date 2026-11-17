// PS1 0x8005E748  FUN_8005e748
// Traduzido de: referencia/GAME/8005E748_FUN_8005e748.c
// Carrega os pacotes do estagio 72 (PDT/PPL/PBL/MPD).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E748)]
    public static void FUN_8005e748()
    {
        FUN_80067108(0x800938C0u, 0x800938CCu);
        FUN_80063900(0x800938D8u, 0x800938E4u);
        return;
    }
}
