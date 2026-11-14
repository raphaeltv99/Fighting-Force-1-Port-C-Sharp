// PS1 0x80012190  FUN_80012190
// Traduzido de: referencia/GAME/80012190_FUN_80012190.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80012190)]
    public static int FUN_80012190()
    {
        return (int)S16(U32(0x8008D494) + 0x1E);   // lh 0x1e(DAT_8008d494): soma em bytes (conferido no assembly)
    }
}
