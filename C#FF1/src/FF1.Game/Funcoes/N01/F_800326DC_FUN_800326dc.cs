// PS1 0x800326DC  FUN_800326dc
// Traduzido de: referencia/GAME/800326DC_FUN_800326dc.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800326DC)]
    public static void FUN_800326dc(uint param_1)   // param_1: int*
    {
        uint uVar1;

        uVar1 = 0x200u;
        if (((uint)S32(param_1) - 0x85u) < 2u)
        {
            uVar1 = 0x400u;
        }
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, (int)uVar1);
        return;
    }
}
