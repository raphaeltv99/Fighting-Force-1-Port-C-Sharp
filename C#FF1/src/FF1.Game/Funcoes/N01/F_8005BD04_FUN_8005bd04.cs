// PS1 0x8005BD04  FUN_8005bd04
// Traduzido de: referencia/GAME/8005BD04_FUN_8005bd04.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_80081720.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005BD04)]
    public static void FUN_8005bd04(int param_1, int param_2)
    {
        if (((uint)param_2 + 0x17FFu) < 0x1FFFu)
        {
            FUN_80010040();
            FUN_800100c4(0, param_2 << 0x10, 0);
            FUN_80010b18(U32(0x80081720 + (uint)(param_1 * 4)), 0u, 0x800);
            FUN_80010028();
        }
        return;
    }
}
