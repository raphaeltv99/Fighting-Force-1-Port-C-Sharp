// PS1 0x800553A4  FUN_800553a4
// Traduzido de: referencia/GAME/800553A4_FUN_800553a4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800553A4)]
    public static void FUN_800553a4(int param_1)
    {
        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
        {
            FUN_80053558(param_1);
        }
        return;
    }
}
