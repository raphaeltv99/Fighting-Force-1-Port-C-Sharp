// PS1 0x8002A7DC  FUN_8002a7dc
// Traduzido de: referencia/GAME/8002A7DC_FUN_8002a7dc.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002A7DC)]
    public static void FUN_8002a7dc(int param_1)
    {
        FUN_8001033c((int)(S16((uint)(param_1 + 0x10))));
        FUN_80010b18((uint)S32(0x80082340), 0u, 0);
        FUN_800100c4(0, 0x16A0000, -0xA00000);
        FUN_8001033c((int)(S16((uint)(param_1 + 0x1A))));
        FUN_80010b18((uint)S32(0x80082344), 0u, 0);
        return;
    }
}
