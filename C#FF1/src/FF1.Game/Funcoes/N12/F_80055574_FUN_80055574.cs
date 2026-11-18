// PS1 0x80055574  FUN_80055574
// Traduzido de: referencia/GAME/80055574_FUN_80055574.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80055574)]
    public static void FUN_80055574(int param_1)
    {
        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
        {
            W32(0x800B43C8 + (uint)((param_1 * 0x3D) * 4), S32(0x80093DD0) + (((int)(((uint)(U16(0x800B4362 + (uint)((param_1 * 0x7A) * 2)))) << 0x10)) >> 0x12));
            FUN_80053558(param_1);
        }
        return;
    }
}
