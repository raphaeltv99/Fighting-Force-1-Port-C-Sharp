// PS1 0x8005BFF4  FUN_8005bff4
// Traduzido de: referencia/GAME/8005BFF4_FUN_8005bff4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_80081720, DAT_80081ff0, DAT_80082428 e DAT_80093dd0.
// DAT_80093dd0 é lido como meia-palavra (lhu em 8005C070) conforme (ushort) do C.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005BFF4)]
    public static void FUN_8005bff4(uint param_1)   // param_1: int*
    {
        FUN_80010040();
        FUN_8001033c((int)((short)S32(param_1 + 4 * 4)));
        FUN_800101cc((int)(S16((uint)(((int)param_1) + 0x12))));
        FUN_800104a0(-((int)((short)S32(param_1 + 5 * 4))));
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, -0x100);
        FUN_800100c4(-0x300000, 0x280000, 0);
        FUN_8001033c((int)(U16(0x80093DD0) << 0xC));
        FUN_80010b18((uint)S32(0x80081FF0), 0u, -0x100);
        FUN_80010028();
        FUN_80010040();
        FUN_800100c4(0, S32(param_1 + 2 * 4), 0);
        FUN_8001033c((int)((short)S32(param_1 + 4 * 4)));
        FUN_80010b18((uint)S32(0x80082428), 0u, -0x800);
        FUN_80010028();
        return;
    }
}
