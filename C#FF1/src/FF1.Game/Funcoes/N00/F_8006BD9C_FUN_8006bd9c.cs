// PS1 0x8006BD9C  FUN_8006bd9c
// Traduzido de: referencia/GAME/8006BD9C_FUN_8006bd9c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006BD9C)]
    public static bool FUN_8006bd9c(uint param_1)   // param_1: int*
    {
        bool bVar1;

        // DAT_80093cec lido e copiado com lw (word).
        bVar1 = U32(0x80093CEC) != 0u;
        if (bVar1)
        {
            W32(param_1, U32(0x80093CEC));
        }
        return bVar1;
    }
}
