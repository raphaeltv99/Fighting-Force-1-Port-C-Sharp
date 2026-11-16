// PS1 0x8004732C  FUN_8004732c
// Traduzido de: referencia/GAME/8004732C_FUN_8004732c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004732C)]
    public static bool FUN_8004732c(int param_1)
    {
        bool bVar1;

        if (S32(0x800940B0) == 1)
        {
            bVar1 = S32(0x800B4340) < param_1;
        }
        else
        {
            bVar1 = (S16(0x800B435A) < 1) || (S32(0x800B4340) <= param_1);
            if ((0 < S16(0x800B444E)) && (param_1 < S32(0x800B4434)))
            {
                bVar1 = false;
            }
        }
        return bVar1;
    }
}
