// PS1 0x8005E970  FUN_8005e970
// Traduzido de: referencia/GAME/8005E970_FUN_8005e970.c
// Carrega os pacotes PDT/PPL do estagio 11 e PBL/MPD do estagio C11.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E970)]
    public static void FUN_8005e970()
    {
        FUN_80067108(0x80093590u, 0x8009359Cu);
        FUN_80063900(0x800939F8u, 0x80093A04u);
        return;
    }
}
