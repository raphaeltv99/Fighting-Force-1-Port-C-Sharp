// PS1 0x8005E328  FUN_8005e328
// Traduzido de: referencia/GAME/8005E328_FUN_8005e328.c
// Carrega os pacotes do estagio 31 (PDT/PPL/PBL/MPD).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E328)]
    public static void FUN_8005e328()
    {
        FUN_80067108(0x800936B0u, 0x800936BCu);
        FUN_80063900(0x800936C8u, 0x800936D4u);
        return;
    }
}
