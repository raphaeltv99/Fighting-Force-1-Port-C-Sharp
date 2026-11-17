// PS1 0x80032B98  FUN_80032b98
// Traduzido de: referencia/GAME/80032B98_FUN_80032b98.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80032B98)]
    public static void FUN_80032b98(uint param_1)   // param_1: int*
    {
        int iVar1;

        iVar1 = S32(0x80094794);
        FUN_80010040();
        FUN_800100c4(0, 0, iVar1 << 0x13);
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0x100);
        FUN_80010028();
        FUN_8001033c(0x8000);
        FUN_800100c4(0, 0, iVar1 << 0x13);
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0x100);
        return;
    }
}
