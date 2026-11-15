// PS1 0x8002ED7C  FUN_8002ed7c
// Traduzido de: referencia/GAME/8002ED7C_FUN_8002ed7c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002ED7C)]
    public static void FUN_8002ed7c(uint param_1)   // param_1: uint*
    {
        ushort uVar1;

        if ((S16((uint)(((int)param_1) + 0x1A))) == 0)
        {
            uVar1 = (ushort)rand();
            W16(param_1 + 8 * 4, (uVar1 & 7) + 8);
        }
        W32(param_1 + 2 * 4, U32(param_1 + 2 * 4) + (uint)(S16(param_1 + 8 * 4) * -0x4000));
        W16(param_1 + 8 * 4, S16(param_1 + 8 * 4) + 1);
        if (((int)U32(param_1 + 2 * 4)) < (S32(0x80094338) * -0x10000))
        {
            W32(param_1, 0xFFFFFFFFu);
        }
        W16((uint)(((int)param_1) + 0x1A), (S16((uint)(((int)param_1) + 0x1A))) + 1);
        return;
    }
}
