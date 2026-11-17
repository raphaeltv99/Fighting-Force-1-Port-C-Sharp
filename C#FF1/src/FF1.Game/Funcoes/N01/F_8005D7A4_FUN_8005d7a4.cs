// PS1 0x8005D7A4  FUN_8005d7a4
// Traduzido de: referencia/GAME/8005D7A4_FUN_8005d7a4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_80081720 e DAT_80081724.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005D7A4)]
    public static void FUN_8005d7a4(uint param_1)   // param_1: int*
    {
        int iVar1;

        iVar1 = FUN_80012190();
        if (((uint)iVar1 - 0x101u) < 0xEFFu)
        {
            FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
            FUN_80010b18(U32(0x80081724 + (uint)(S32(param_1) * 4)), 0u, 0);
        }
        return;
    }
}
