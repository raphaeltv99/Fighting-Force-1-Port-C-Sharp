// PS1 0x80032C4C  FUN_80032c4c
// Traduzido de: referencia/GAME/80032C4C_FUN_80032c4c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80032C4C)]
    public static void FUN_80032c4c(uint param_1)   // param_1: int*
    {
        FUN_80010040();
        if (0x13000000 < S32(param_1 + 1 * 4))
        {
            FUN_8001033c(0x8000);
        }
        FUN_80011594(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        FUN_800100c4(0, 0, -0xE600000);
        FUN_80011594((uint)S32(0x80081BDC), 0u, 0);
        FUN_800100c4(0, 0, 0x7300000);
        FUN_80011594((uint)S32(0x80081BE0), 0u, 0);
        FUN_800100c4(0, 0, 0xE600000);
        FUN_80011594((uint)S32(0x80081BDC), 0u, 0);
        FUN_800100c4(0, 0, 0x7300000);
        FUN_80011594((uint)S32(0x80081BE0), 0u, 0);
        FUN_80010028();
        return;
    }
}
