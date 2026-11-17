// PS1 0x80032B20  FUN_80032b20
// Traduzido de: referencia/GAME/80032B20_FUN_80032b20.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80032B20)]
    public static void FUN_80032b20(uint param_1)   // param_1: int*
    {
        int iVar1;

        iVar1 = S32(0x80094674) * 8;
        if (S32(param_1) == 0x1D6)
        {
            iVar1 = S32(0x80094674) * -8;
        }
        FUN_800100c4(0, 0, iVar1 << 0x10);
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0x100);
        return;
    }
}
