// PS1 0x8005E220  FUN_8005e220
// Traduzido de: referencia/GAME/8005E220_FUN_8005e220.c
// Carrega os pacotes PBL/MPD do estagio 14.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E220)]
    public static void FUN_8005e220()
    {
        FUN_80063900(0x80093620u, 0x8009362Cu);
        return;
    }
}
