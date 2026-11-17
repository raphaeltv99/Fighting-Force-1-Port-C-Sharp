// PS1 0x8005C2A0  FUN_8005c2a0
// Traduzido de: referencia/GAME/8005C2A0_FUN_8005c2a0.c
// Frame de jogo: FUN_8005c17c, FUN_8001ee44, FUN_800593fc quando g_level < 0x1b e FUN_8001ef68.
// Globais: DAT_80093d58 = g_level (fase atual).
// Constantes: 0x1b.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005C2A0)]
    public static void FUN_8005c2a0()
    {
        FUN_8005c17c();
        FUN_8001ee44();
        if (S32(Enderecos.g_level) < 0x1B)
        {
            FUN_800593fc();
        }
        FUN_8001ef68();
    }
}
