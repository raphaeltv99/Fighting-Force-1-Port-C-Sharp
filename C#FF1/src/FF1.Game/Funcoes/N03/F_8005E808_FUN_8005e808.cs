// PS1 0x8005E808  FUN_8005e808
// Traduzido de: referencia/GAME/8005E808_FUN_8005e808.c
// Carrega os pacotes PDT/PPL do estagio 21 e PBL/MPD do estagio C3.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E808)]
    public static void FUN_8005e808()
    {
        FUN_80067108(0x80093668u, 0x80093674u);
        FUN_80063900(0x80093938u, 0x80093944u);
        return;
    }
}
