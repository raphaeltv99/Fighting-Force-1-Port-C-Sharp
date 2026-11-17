// PS1 0x80027D68  FUN_80027d68
// Traduzido de: referencia/GAME/80027D68_FUN_80027d68.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// DAT_80094004._2_2_ = metade alta da palavra em 0x80094004 (lh 0x4006) e DAT_80094008._2_2_ = 0x8009400A.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80027D68)]
    public static void FUN_80027d68(int param_1, int param_2)
    {
        W16(0x8009419C, FUN_8001614c(param_1 >> 0x10, param_2 >> 0x10, (int)(S16(0x80094006)), (int)(S16(0x8009400A))));
        FUN_800476e8();
        FUN_800474b8();
        return;
    }
}
