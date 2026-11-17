// PS1 0x80032F38  FUN_80032f38
// Traduzido de: referencia/GAME/80032F38_FUN_80032f38.c
// Som por tipo de personagem (0x800B434C): 0/2 -> 0x30/0x50, 1/3/0x31 -> 0x46/0xA9 com
// volume 0xA0. Se o bit 0x8000 de 0x800B4334 esta ligado, so age nos personagens 0/1:
// arma o par 0x800B437A=1/0x800B437C=2 e toca o som param_1+0x363 por FUN_80057ca4.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80032F38)]
    public static void FUN_80032f38(int param_1)
    {
        short sVar1 = S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2));
        if ((S32(0x800B4334u + (uint)(param_1 * 0x3D * 4)) & 0x8000) != 0)
        {
            if (1 < param_1)
            {
                return;
            }
            W16(0x800B437Au + (uint)(param_1 * 0x7A * 2), 1);
            W16(0x800B437Cu + (uint)(param_1 * 0x7A * 2), 2);
            FUN_80057ca4(param_1 + 0x363);
            return;
        }
        uint uVar2;
        uint uVar3;
        // LAB_80032ff0 do C: emissão do som com uVar2/uVar3
        if (sVar1 == 0)
        {
            uVar2 = 0x30;
            uVar3 = 0x50;
        }
        else
        {
            if (sVar1 == 1)
            {
                uVar2 = 0x46;
            }
            else
            {
                if (sVar1 == 2)
                {
                    uVar2 = 0x30;
                    uVar3 = 0x50;
                    FUN_80056670((int)uVar2, (int)uVar3, 0x1800);
                    return;
                }
                if (sVar1 == 3)
                {
                    uVar2 = 0x46;
                }
                else
                {
                    uVar2 = 0xA9;
                    if (sVar1 != 0x31)
                    {
                        return;
                    }
                }
            }
            uVar3 = 0xA0;
        }
        FUN_80056670((int)uVar2, (int)uVar3, 0x1800);
        return;
    }
}
