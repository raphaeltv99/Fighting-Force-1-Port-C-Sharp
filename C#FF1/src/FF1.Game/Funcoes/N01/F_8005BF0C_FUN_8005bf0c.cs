// PS1 0x8005BF0C  FUN_8005bf0c
// Traduzido de: referencia/GAME/8005BF0C_FUN_8005bf0c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_80081720 e DAT_8008d4bc.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005BF0C)]
    public static void FUN_8005bf0c(uint param_1)   // param_1: int*
    {
        FUN_80010040();
        FUN_8001033c((int)((short)S32(param_1 + 4 * 4)));
        W32(0x8008D4BC, 0x2C404040u);
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        FUN_80010028();
        return;
    }
}
