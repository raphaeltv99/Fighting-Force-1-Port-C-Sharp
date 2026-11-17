// PS1 0x8004EDB8  FUN_8004edb8
// Traduzido de: referencia/GAME/8004EDB8_FUN_8004edb8.c
// Desliza o personagem na direcao do angulo 0x4350 (seno*0x20 no X, cosseno*-0x20 no Z),
// olhando para o alvo em 0x43C0 quando o modo 0x43BC == 1. Se nao ha acao pendente:
// 0x113 quando 0x800941A0 > 0x1BF; senao chama FUN_80056f08(DAT_800944C4, 0) e toca 0x114.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004EDB8)]
    public static void FUN_8004edb8(int param_1)
    {
        int iVar2;
        short sVar1;
        uint uVar3 = 0;
        uint uVar4 = U32(0x800B3BE8u + (uint)(S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) * 4));
        if (S32(0x800B43BCu + (uint)(param_1 * 0xF4)) == 1 &&
            (iVar2 = S32(0x800B43C0u + (uint)(param_1 * 0xF4))) != -1)
        {
            FUN_800483bc(param_1, S32(0x800B4340u + (uint)(iVar2 * 0x3D * 4)),
                         S32(0x800B4348u + (uint)(iVar2 * 0x3D * 4)));
            sVar1 = (short)U16(0x800B4350u + (uint)(param_1 * 0x7A * 2));
            W32(0x800B4340u + (uint)(param_1 * 0x3D * 4),
                S32(0x800B4340u + (uint)(param_1 * 0x3D * 4)) +
                (short)S16(0x800802D0u + (uint)(S16(0x800B4350u + (uint)(param_1 * 0x7A * 2)) * 2)) * 0x20);
            W32(0x800B4348u + (uint)(param_1 * 0x3D * 4),
                S32(0x800B4348u + (uint)(param_1 * 0x3D * 4)) +
                (short)S16(0x800806D0u + (uint)(sVar1 * 2)) * -0x20);
            if (S32(0x800B431Cu + (uint)(param_1 * 0x3D * 4)) != -1)
            {
                return;
            }
            if (0x1BF < S32(0x800941A0u))
            {
                uVar3 = 0x113;
                goto LAB_8004eef4;
            }
            FUN_80056f08(U32(0x800944C4u), 0);
        }
        else if (S32(0x800B431Cu + (uint)(param_1 * 0x3D * 4)) != -1)
        {
            return;
        }
        uVar3 = 0x114;
    LAB_8004eef4:
        FUN_8004c4d8((int)(0x800B4318u + (uint)(param_1 * 0x3D * 4)), (int)uVar4, (int)uVar3);
        return;
    }
}
