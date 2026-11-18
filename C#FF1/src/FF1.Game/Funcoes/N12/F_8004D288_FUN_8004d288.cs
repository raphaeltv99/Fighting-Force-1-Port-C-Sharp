// PS1 0x8004D288  FUN_8004d288
// Traduzido de: referencia/GAME/8004D288_FUN_8004d288.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004D288)]
    public static void FUN_8004d288(int param_1)
    {
        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
        {
            FUN_80053558(param_1);
        }
        return;
    }
}
