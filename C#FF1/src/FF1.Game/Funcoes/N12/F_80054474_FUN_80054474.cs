// PS1 0x80054474  FUN_80054474
// Traduzido de: referencia/GAME/80054474_FUN_80054474.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80054474)]
    public static void FUN_80054474(int param_1)
    {
        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
        {
            if ((U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) == 0x96u)
            {
                W16(0x800B4350 + (uint)((param_1 * 0x7A) * 2), (U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2))) ^ 0x400);
            }
            FUN_80053558(param_1);
        }
        return;
    }
}
