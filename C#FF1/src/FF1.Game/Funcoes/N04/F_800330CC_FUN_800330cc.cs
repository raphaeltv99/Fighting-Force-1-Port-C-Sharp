// PS1 0x800330CC  FUN_800330cc
// Traduzido de: referencia/GAME/800330CC_FUN_800330cc.c
// Sem o bit 0x8000 de 0x800B4334, toca o som 0x16 (volume 0xFF); senao, para os personagens
// 0/1 arma o par 0x800B437A=1/0x800B437C=2 e toca o som param_1+0x363 por FUN_80057ca4.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800330CC)]
    public static void FUN_800330cc(int param_1)
    {
        if ((S32(0x800B4334u + (uint)(param_1 * 0x3D * 4)) & 0x8000) == 0)
        {
            FUN_80056670(0x16, 0xFF, 0x1800);
        }
        else if (param_1 < 2)
        {
            W16(0x800B437Au + (uint)(param_1 * 0x7A * 2), 1);
            W16(0x800B437Cu + (uint)(param_1 * 0x7A * 2), 2);
            FUN_80057ca4(param_1 + 0x363);
        }
        return;
    }
}
