// PS1 0x80053CEC  FUN_80053cec
// Traduzido de: referencia/GAME/80053CEC_FUN_80053cec.c
// Como FUN_800539c0, mas tambem promove a arma do alvo (g_weapons, 9 words por item):
// 0x20A -> 0x20B e 0x20C -> 0x20D, antes de marcar a palavra iVar3*9 de 0x8009A3D0.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80053CEC)]
    public static void FUN_80053cec(int param_1)
    {
        int iVar1 = param_1 * 0xF4;
        int iVar3;
        uint uVar2 = U32(0x800B3BE8u + (uint)(S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) * 4));
        if (S32(0x800B431Cu + (uint)(param_1 * 0x3D * 4)) == -1)
        {
            if (S32(0x800B43BCu + (uint)iVar1) == 4 &&
                (iVar3 = S32(0x800B43C0u + (uint)iVar1)) != -1)
            {
                uint piVar4 = Enderecos.g_weapons + (uint)(iVar3 * 9 * 4);
                if (S32(0x8009A3D0u + (uint)(iVar3 * 9 * 4)) == 0)
                {
                    W8(0x800B4394u + (uint)iVar1 + 2, (byte)iVar3);
                    iVar1 = S32(piVar4);
                    if (iVar1 == 0x20A)
                    {
                        W32(piVar4, 0x20Bu);
                        iVar1 = S32(piVar4);
                    }
                    if (iVar1 == 0x20C)
                    {
                        W32(piVar4, 0x20Du);
                    }
                    W32(0x8009A3D0u + (uint)(iVar3 * 9 * 4), 1);
                }
            }
            FUN_8004c4d8((int)(0x800B4318u + (uint)(param_1 * 0x3D * 4)), (int)uVar2, 0x7A);
        }
        return;
    }
}
