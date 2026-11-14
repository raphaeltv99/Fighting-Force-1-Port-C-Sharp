// PS1 0x80056ECC  FUN_80056ecc
// Traduzido de: referencia/GAME/80056ECC_FUN_80056ecc.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80056ECC)]
    public static void FUN_80056ecc()
    {
        SpuSetKey(0, 0xFFFFFF);
        memset(0x80094708, 0, 0x18);              // &DAT_80094708 (undefined1)
        return;
    }
}
