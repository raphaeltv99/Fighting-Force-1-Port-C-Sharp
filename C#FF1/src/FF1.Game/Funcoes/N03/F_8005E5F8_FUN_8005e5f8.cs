// PS1 0x8005E5F8  FUN_8005e5f8
// Traduzido de: referencia/GAME/8005E5F8_FUN_8005e5f8.c
// Carrega os pacotes PDT/PPL do estagio 63 e PBL/MPD do estagio 64.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E5F8)]
    public static void FUN_8005e5f8()
    {
        FUN_80067108(0x80093818u, 0x80093824u);
        FUN_80063900(0x80093848u, 0x80093854u);
        return;
    }
}
