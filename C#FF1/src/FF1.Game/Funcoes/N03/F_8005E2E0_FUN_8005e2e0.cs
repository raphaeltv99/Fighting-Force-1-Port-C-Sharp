// PS1 0x8005E2E0  FUN_8005e2e0
// Traduzido de: referencia/GAME/8005E2E0_FUN_8005e2e0.c
// Carrega os pacotes PDT/PPL do estagio 21 e PBL/MPD do estagio 22.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E2E0)]
    public static void FUN_8005e2e0()
    {
        FUN_80067108(0x80093668u, 0x80093674u);
        FUN_80063900(0x80093698u, 0x800936A4u);
        return;
    }
}
