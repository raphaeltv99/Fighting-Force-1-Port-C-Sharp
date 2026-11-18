// PS1 0x8002BA68  FUN_8002ba68
// Traduzido de: referencia/GAME/8002BA68_FUN_8002ba68.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002BA68)]
    public static void FUN_8002ba68(uint param_1)
    {
        // O a1=0 do chamador é sobrescrito por lh a1,0x18(s1) em 0x8002B318.
        FUN_8002b2e4(param_1);
        return;
    }
}
