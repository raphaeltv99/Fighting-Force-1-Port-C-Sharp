// PS1 0x8002ABE0  FUN_8002abe0
// Traduzido de: referencia/GAME/8002ABE0_FUN_8002abe0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002ABE0)]
    public static void FUN_8002abe0(uint param_1)   // param_1: int*
    {
        FUN_80010040();
        FUN_800100c4(S32(param_1 + 1 * 4) - S32(0x8008D4A4), S32(param_1 + 2 * 4) - S32(0x8008D4A8), S32(param_1 + 3 * 4) - S32(0x8008D4AC));
        FUN_800104a0((int)((short)S32(param_1 + 5 * 4)));
        FUN_8001033c((int)(S16((uint)(((int)param_1) + 0x12))));
        FUN_800101cc((int)((short)S32(param_1 + 4 * 4)));
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        FUN_80010028();
        return;
    }
}
