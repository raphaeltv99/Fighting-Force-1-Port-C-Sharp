// PS1 0x8004348C  FUN_8004348c
// Traduzido de: referencia/GAME/8004348C_FUN_8004348c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004348C)]
    public static void FUN_8004348c(int param_1)
    {
        W32((uint)(param_1 + 4), (((short)(U16(0x800802D0 + (uint)(((U16((uint)(param_1 + 0x10))) >> 5) * 2)))) * 0x100) + (S32((uint)(param_1 + 4))));
        W32((uint)(param_1 + 0xC), (S32((uint)(param_1 + 0xC))) + (((short)(U16(0x800802D0 + (((uint)(((int)(((uint)(U16((uint)(param_1 + 0x10)))) << 0x10)) >> 0x15) + 0x200u) & 0x7FFu) * 2))) * -0x100));
        W16((uint)(param_1 + 0x10), (S16((uint)(param_1 + 0x10))) + 0x20);
        return;
    }
}
