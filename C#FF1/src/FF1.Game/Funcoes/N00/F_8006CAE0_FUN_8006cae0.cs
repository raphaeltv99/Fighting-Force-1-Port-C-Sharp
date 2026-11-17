// PS1 0x8006CAE0  FUN_8006cae0
// Traduzido de: referencia/GAME/8006CAE0_FUN_8006cae0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006CAE0)]
    public static void FUN_8006cae0()
    {
        ResetRCnt(0xF2000001u);
        StartRCnt(0xF2000001u);
        return;
    }
}
