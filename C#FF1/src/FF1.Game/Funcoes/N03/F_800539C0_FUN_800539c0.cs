// PS1 0x800539C0  FUN_800539c0
// Traduzido de: referencia/GAME/800539C0_FUN_800539c0.c
// Sem acao pendente (0x431C == -1): se o modo 0x43BC == 4 e o alvo 0x43C0 != -1 ainda nao
// foi marcado (palavra iVar3*9 de 0x8009A3D0 == 0), grava o indice do alvo no byte 0x4396 e
// marca; depois toca a animacao 0x77.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800539C0)]
    public static void FUN_800539c0(int param_1)
    {
        int iVar1 = param_1 * 0xF4;
        int iVar3;
        uint uVar2 = U32(0x800B3BE8u + (uint)(S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) * 4));
        if (S32(0x800B431Cu + (uint)(param_1 * 0x3D * 4)) == -1)
        {
            if (S32(0x800B43BCu + (uint)iVar1) == 4 &&
                (iVar3 = S32(0x800B43C0u + (uint)iVar1)) != -1 &&
                S32(0x8009A3D0u + (uint)(iVar3 * 9 * 4)) == 0)
            {
                W8(0x800B4394u + (uint)iVar1 + 2, (byte)iVar3);
                W32(0x8009A3D0u + (uint)(iVar3 * 9 * 4), 1);
            }
            FUN_8004c4d8((int)(0x800B4318u + (uint)(param_1 * 0x3D * 4)), (int)uVar2, 0x77);
        }
        return;
    }
}
