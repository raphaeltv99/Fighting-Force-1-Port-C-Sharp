// PS1 0x800473B0  FUN_800473b0
// Traduzido de: referencia/GAME/800473B0_FUN_800473b0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800473B0)]
    public static bool FUN_800473b0(int param_1)
    {
        bool bVar1;

        if (S32(0x800940B0) == 1)
        {
            bVar1 = param_1 < S32(0x800B4348);
        }
        else
        {
            bVar1 = (S16(0x800B435A) < 1) || (param_1 <= S32(0x800B4348));
            if ((0 < S16(0x800B444E)) && (S32(0x800B443C) < param_1))
            {
                bVar1 = false;
            }
        }
        return bVar1;
    }
}
