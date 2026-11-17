// PS1 0x8002CAC4  FUN_8002cac4
// Traduzido de: referencia/GAME/8002CAC4_FUN_8002cac4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002CAC4)]
    public static void FUN_8002cac4(int param_1)
    {
        FUN_80010040();
        FUN_8001033c(((int)(S16((uint)(param_1 + 0x10)))) << 5);
        FUN_800104a0(-((int)(S16((uint)(param_1 + 0x14)))));
        FUN_800101cc((int)(S16((uint)(param_1 + 0x12))));
        FUN_80010b18((uint)S32(0x80081968), 0u, 0);
        FUN_80010040();
        FUN_800101cc(((int)(S16((uint)(param_1 + 0x12)))) << 3);
        FUN_80010b18((uint)S32(0x8008196C), 0u, 0);
        FUN_80010028();
        if (0x276 < S32(0x80093DD0))
        {
            FUN_800100c4(0, -0x1660000, 0x1000000);
            FUN_8001033c(0x4000);
            FUN_80010b18((uint)S32(0x80081970), 0u, 0);
        }
        FUN_80010028();
        return;
    }
}
