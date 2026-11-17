// PS1 0x80033068  FUN_80033068
// Traduzido de: referencia/GAME/80033068_FUN_80033068.c
// Como 0x80033008: com a flag 0x800 (word 0x800B4334 + param_1*0xF4) limpa toca o som 0xBB
// (volume 0xFF, tom 0x1800) por FUN_80056670; com a flag ligada chama FUN_80032ee0(param_1)
// (o MIPS passa a0 = param_1 no jal 0x80032EE0, embora o C omita o argumento).
// Equivalencia: (&DAT_800b4334)[param_1 * 0x3d] e' a word em 0x800B4334 + param_1*0x3D*4.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80033068)]
    public static void FUN_80033068(int param_1)
    {
        if ((S32(0x800B4334u + (uint)(param_1 * 0x3D * 4)) & 0x800) == 0)
        {
            FUN_80056670(0xBB, 0xFF, 0x1800);
        }
        else
        {
            FUN_80032ee0(param_1);
        }
    }
}
