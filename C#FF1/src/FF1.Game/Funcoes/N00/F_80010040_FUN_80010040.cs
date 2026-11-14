// PS1 0x80010040  FUN_80010040
// Traduzido de: referencia/GAME/80010040_FUN_80010040.c
// DAT_8008d494 aqui é usado como ponteiro uint* (elementos de 4 bytes): [n] = +n*4 bytes.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80010040)]
    public static void FUN_80010040()
    {
        W32(U32(0x8008D494) - 8 * 4, U32(U32(0x8008D494)));          // DAT_8008d494[-8] = *DAT_8008d494
        W32(U32(0x8008D494) - 7 * 4, U32(U32(0x8008D494) + 1 * 4));
        W32(U32(0x8008D494) - 6 * 4, U32(U32(0x8008D494) + 2 * 4));
        W32(U32(0x8008D494) - 5 * 4, U32(U32(0x8008D494) + 3 * 4));
        W32(U32(0x8008D494) - 4 * 4, U32(U32(0x8008D494) + 4 * 4));
        W32(U32(0x8008D494) - 3 * 4, U32(U32(0x8008D494) + 5 * 4));
        W32(U32(0x8008D494) - 2 * 4, U32(U32(0x8008D494) + 6 * 4));
        W32(U32(0x8008D494) - 1 * 4, U32(U32(0x8008D494) + 7 * 4));
        setCopControlWord(2, 0, U32(U32(0x8008D494)));
        setCopControlWord(2, 0x800, U32(U32(0x8008D494) + 1 * 4));
        setCopControlWord(2, 0x1000, U32(U32(0x8008D494) + 2 * 4));
        setCopControlWord(2, 0x1800, U32(U32(0x8008D494) + 3 * 4));
        setCopControlWord(2, 0x2000, U32(U32(0x8008D494) + 4 * 4));
        setCopControlWord(2, 0x2800, S32(U32(0x8008D494) + 5 * 4) >> 0x10);   // (int)DAT_8008d494[5] >> 0x10
        setCopControlWord(2, 0x3000, S32(U32(0x8008D494) + 6 * 4) >> 0x10);
        setCopControlWord(2, 0x3800, S32(U32(0x8008D494) + 7 * 4) >> 0x10);
        W32(0x8008D494, U32(0x8008D494) - 8 * 4);   // DAT_8008d494 + -8 (elementos de 4 bytes)
        return;
    }
}
