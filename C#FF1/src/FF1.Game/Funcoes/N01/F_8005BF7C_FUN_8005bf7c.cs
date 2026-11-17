// PS1 0x8005BF7C  FUN_8005bf7c
// Traduzido de: referencia/GAME/8005BF7C_FUN_8005bf7c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_80081720.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005BF7C)]
    public static void FUN_8005bf7c(uint param_1)   // param_1: int*
    {
        FUN_80010040();
        FUN_8001033c((int)((short)S32(param_1 + 4 * 4)));
        FUN_800101cc((int)(S16((uint)(((int)param_1) + 0x12))));
        FUN_800104a0(-((int)((short)S32(param_1 + 5 * 4))));
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        FUN_80010028();
        return;
    }
}
