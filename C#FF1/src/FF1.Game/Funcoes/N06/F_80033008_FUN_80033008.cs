// PS1 0x80033008  FUN_80033008
// Traduzido de: referencia/GAME/80033008_FUN_80033008.c
// Despacha pela flag 0x800 da word 0x800B4334 + param_1*0xF4: com o bit limpo chama FUN_8002976c,
// com o bit ligado chama FUN_80032ee0 (ambas com param_1 em a0).
// Equivalencia: (&DAT_800b4334)[param_1 * 0x3d] e' a word em 0x800B4334 + param_1*0x3D*4.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80033008)]
    public static void FUN_80033008(int param_1)
    {
        if ((S32(0x800B4334u + (uint)(param_1 * 0x3D * 4)) & 0x800) == 0)
        {
            FUN_8002976c(param_1);
        }
        else
        {
            FUN_80032ee0(param_1);
        }
    }
}
