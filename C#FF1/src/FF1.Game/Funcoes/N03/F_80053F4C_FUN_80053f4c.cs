// PS1 0x80053F4C  FUN_80053f4c
// Traduzido de: referencia/GAME/80053F4C_FUN_80053f4c.c
// Sem acao pendente (0x431C == -1): animacao 0xFD quando a animacao corrente (0x4324) e 0x9C;
// senao 0xFC.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80053F4C)]
    public static void FUN_80053f4c(int param_1)
    {
        uint uVar1;
        if (S32(0x800B431Cu + (uint)(param_1 * 0x3D * 4)) == -1)
        {
            uVar1 = 0xFC;
            if (S32(0x800B4324u + (uint)(param_1 * 0x3D * 4)) == 0x9C)
            {
                uVar1 = 0xFD;
            }
            FUN_8004c4d8((int)(0x800B4318u + (uint)(param_1 * 0x3D * 4)),
                         (int)U32(0x800B3BE8u + (uint)(S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) * 4)),
                         (int)uVar1);
        }
        return;
    }
}
