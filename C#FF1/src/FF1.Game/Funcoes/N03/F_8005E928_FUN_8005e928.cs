// PS1 0x8005E928  FUN_8005e928
// Traduzido de: referencia/GAME/8005E928_FUN_8005e928.c
// Carrega os pacotes PDT/PPL do estagio C7 e PBL/MPD do estagio C9.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E928)]
    public static void FUN_8005e928()
    {
        FUN_80067108(0x800939B0u, 0x800939BCu);
        FUN_80063900(0x800939E0u, 0x800939ECu);
        return;
    }
}
