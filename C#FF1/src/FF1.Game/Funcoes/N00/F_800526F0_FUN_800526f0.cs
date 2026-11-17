// PS1 0x800526F0  FUN_800526f0
// Traduzido de: referencia/GAME/800526F0_FUN_800526f0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800526F0)]
    public static void FUN_800526f0()
    {
        memset(0x80094640u, 0, 0x20);
        memset(0x80094374u, 0, 2);
        return;
    }
}
