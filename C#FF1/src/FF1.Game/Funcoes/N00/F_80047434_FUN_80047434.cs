// PS1 0x80047434  FUN_80047434
// Traduzido de: referencia/GAME/80047434_FUN_80047434.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80047434)]
    public static bool FUN_80047434(int param_1)
    {
        bool bVar1;

        if (S32(0x800940B0) == 1)
        {
            bVar1 = S32(0x800B4348) < param_1;
        }
        else
        {
            bVar1 = (S16(0x800B435A) < 1) || (S32(0x800B4348) <= param_1);
            if ((0 < S16(0x800B444E)) && (param_1 < S32(0x800B443C)))
            {
                bVar1 = false;
            }
        }
        return bVar1;
    }
}
