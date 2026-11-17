// PS1 0x8002AB40  FUN_8002ab40
// Traduzido de: referencia/GAME/8002AB40_FUN_8002ab40.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002AB40)]
    public static void FUN_8002ab40(uint param_1)   // param_1: int*
    {
        ushort uVar1;

        if (S32(0x80093DD0) < 2)
        {
            uVar1 = (ushort)rand();
            W16((uint)(((int)param_1) + 0x1A), uVar1);
        }
        FUN_800100c4(0, 0, ((int)S16(0x800802D0 + (uint)(((S16((uint)(((int)param_1) + 0x1A)) + S32(0x80093DD0)) * 0x20) & 0xFE0))) << 3);
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        return;
    }
}
