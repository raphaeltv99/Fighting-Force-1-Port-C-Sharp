// PS1 0x8005E370  FUN_8005e370
// Traduzido de: referencia/GAME/8005E370_FUN_8005e370.c
// Carrega os pacotes PDT/PPL do estagio 32 e PBL/MPD do estagio 32A.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E370)]
    public static void FUN_8005e370()
    {
        FUN_80067108(0x800936E0u, 0x800936ECu);
        FUN_80063900(0x800936F8u, 0x80093704u);
        return;
    }
}
