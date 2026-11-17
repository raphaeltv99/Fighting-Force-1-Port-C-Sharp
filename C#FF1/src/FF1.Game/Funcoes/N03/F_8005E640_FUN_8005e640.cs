// PS1 0x8005E640  FUN_8005e640
// Traduzido de: referencia/GAME/8005E640_FUN_8005e640.c
// Carrega os pacotes PDT/PPL do estagio 62 e PBL/MPD do estagio 65.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E640)]
    public static void FUN_8005e640()
    {
        FUN_80067108(0x800937E8u, 0x800937F4u);
        FUN_80063900(0x80093860u, 0x8009386C);
        return;
    }
}
