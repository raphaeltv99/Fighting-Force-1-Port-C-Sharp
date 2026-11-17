// PS1 0x8004C464  FUN_8004c464
// Traduzido de: referencia/GAME/8004C464_FUN_8004c464.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004C464)]
    public static bool FUN_8004c464(int param_1, int param_2)
    {
        return (S32((uint)((S32((uint)(param_1 + 0xC))) * 4) + (U32(0x800B3BE8 + (uint)((S16((uint)(param_1 + 0x34))) * 4))))) == (S32((uint)(param_2 * 4) + (U32(0x800B3BE8 + (uint)((S16((uint)(param_1 + 0x34))) * 4)))));
    }
}
