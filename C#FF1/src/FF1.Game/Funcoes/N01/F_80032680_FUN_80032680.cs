// PS1 0x80032680  FUN_80032680
// Traduzido de: referencia/GAME/80032680_FUN_80032680.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80032680)]
    public static void FUN_80032680(uint param_1)   // param_1: int*
    {
        if (0x8000 < ((ushort)((uint)U16(0x8008D490) + 0x4000u)))
        {
            FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        }
        return;
    }
}
