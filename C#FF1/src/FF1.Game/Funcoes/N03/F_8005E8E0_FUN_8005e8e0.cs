// PS1 0x8005E8E0  FUN_8005e8e0
// Traduzido de: referencia/GAME/8005E8E0_FUN_8005e8e0.c
// Carrega os pacotes do estagio C7 (PDT/PPL/PBL/MPD).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E8E0)]
    public static void FUN_8005e8e0()
    {
        FUN_80067108(0x800939B0u, 0x800939BCu);
        FUN_80063900(0x800939C8u, 0x800939D4u);
        return;
    }
}
