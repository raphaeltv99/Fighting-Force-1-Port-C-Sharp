// PS1 0x8005E7C0  FUN_8005e7c0
// Traduzido de: referencia/GAME/8005E7C0_FUN_8005e7c0.c
// Carrega os pacotes STGFE (PDT/PPL/PBL/MPD).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E7C0)]
    public static void FUN_8005e7c0()
    {
        FUN_80067108(0x80093908u, 0x80093914u);
        FUN_80063900(0x80093920u, 0x8009392Cu);
        return;
    }
}
