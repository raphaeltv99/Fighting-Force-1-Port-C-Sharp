// PS1 0x8004799C  FUN_8004799c
// Traduzido de: referencia/GAME/8004799C_FUN_8004799c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004799C)]
    public static void FUN_8004799c(int param_1)
    {
        uint psVar1;   // short*

        if (S32(0x800941C0) <= param_1)
        {
            param_1 = S32(0x800941C0) + -1;
        }
        psVar1 = (uint)((S32(0x80094348) + 2) + (param_1 * 0xC));
        W32(0x8008D4A4, ((int)S16(psVar1)) << 0x10);
        W32(0x8008D4A8, S16(psVar1 + 1 * 2) * -0x10000);
        W32(0x8008D4AC, S16(psVar1 + 2 * 2) * -0x10000);
        W16(0x8008D490, S16(psVar1 + 3 * 2));
        W16(0x8008D492, -S16(psVar1 + 4 * 2));
        return;
    }
}
