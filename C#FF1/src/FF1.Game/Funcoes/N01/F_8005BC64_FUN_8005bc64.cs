// PS1 0x8005BC64  FUN_8005bc64
// Traduzido de: referencia/GAME/8005BC64_FUN_8005bc64.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_80081720, DAT_8008d4a4, DAT_8008d4a8 e DAT_8008d4ac.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005BC64)]
    public static void FUN_8005bc64(uint param_1)   // param_1: int*
    {
        FUN_80010040();
        FUN_800100c4(S32(param_1 + 1 * 4) - S32(0x8008D4A4), S32(param_1 + 2 * 4) - S32(0x8008D4A8), S32(param_1 + 3 * 4) - S32(0x8008D4AC));
        FUN_8001033c((((short)S32(param_1 + 4 * 4)) * -0x20) + 0x4000);
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        FUN_80010028();
        return;
    }
}
