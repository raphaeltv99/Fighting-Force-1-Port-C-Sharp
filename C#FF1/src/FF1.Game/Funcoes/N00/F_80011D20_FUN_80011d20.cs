// PS1 0x80011D20  FUN_80011d20
// Traduzido de: referencia/GAME/80011D20_FUN_80011d20.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80011D20)]
    public static void FUN_80011d20()
    {
        uint puVar1;   // undefined4*

        puVar1 = U32(0x8008D494);
        W32(U32(0x8008D494), 0x1000);   // *DAT_8008d494
        W32(puVar1 + 1 * 4, 0);
        W32(puVar1 + 2 * 4, 0x1000);
        W32(puVar1 + 3 * 4, 0);
        W32(puVar1 + 4 * 4, 0x1000);
        W32(puVar1 + 5 * 4, 0);
        W32(puVar1 + 6 * 4, 0);
        W32(puVar1 + 7 * 4, 0);
        return;
    }
}
