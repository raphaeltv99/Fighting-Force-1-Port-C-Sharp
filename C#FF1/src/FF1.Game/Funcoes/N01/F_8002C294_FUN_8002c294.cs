// PS1 0x8002C294  FUN_8002c294
// Traduzido de: referencia/GAME/8002C294_FUN_8002c294.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002C294)]
    public static void FUN_8002c294(uint param_1)   // param_1: int*
    {
        int iVar1;

        iVar1 = S32(param_1) << 2;
        if (S32(0x80093D60) == 2)
        {
            iVar1 = (S32(param_1) + 1) * 4;
        }
        FUN_80010b18(U32(0x80081720 + (uint)iVar1), 0u, 0);
        return;
    }
}
