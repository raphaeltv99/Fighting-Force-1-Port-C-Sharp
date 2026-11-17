// PS1 0x8005C66C  FUN_8005c66c
// Traduzido de: referencia/GAME/8005C66C_FUN_8005c66c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_80081720, DAT_8008d4a4, DAT_8008d4a8, DAT_8008d4ac e DAT_800990d8
// (tabela de alturas indexada por personagem, lida como int em &DAT + id*4).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005C66C)]
    public static void FUN_8005c66c(uint param_1)   // param_1: int*
    {
        FUN_80010040();
        FUN_800100c4(S32(param_1 + 1 * 4) - S32(0x8008D4A4), (S32(param_1 + 2 * 4) + (S32(0x800990D8 + (uint)(S32(param_1) * 4)))) - S32(0x8008D4A8), S32(param_1 + 3 * 4) - S32(0x8008D4AC));
        FUN_800101cc(0x8000);
        FUN_8001033c((int)((short)S32(param_1 + 4 * 4)));
        FUN_800101cc((int)(S16((uint)(((int)param_1) + 0x12))));
        FUN_800104a0((int)((short)S32(param_1 + 5 * 4)));
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        FUN_80010028();
        return;
    }
}
