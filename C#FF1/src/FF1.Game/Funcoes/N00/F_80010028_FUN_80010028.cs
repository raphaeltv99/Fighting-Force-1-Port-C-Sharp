// PS1 0x80010028  FUN_80010028
// Traduzido de: referencia/GAME/80010028_FUN_80010028.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80010028)]
    public static void FUN_80010028()
    {
        W32(0x8008D494, U32(0x8008D494) + 0x20);   // DAT_8008d494 (undefined4) + 0x20
        return;
    }
}
