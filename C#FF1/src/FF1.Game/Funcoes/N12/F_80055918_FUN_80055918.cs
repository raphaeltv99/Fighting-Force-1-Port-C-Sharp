// PS1 0x80055918  FUN_80055918
// Traduzido de: referencia/GAME/80055918_FUN_80055918.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80055918)]
    public static void FUN_80055918(int param_1)
    {
        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
        {
            FUN_80053558(param_1);
        }
        return;
    }
}
