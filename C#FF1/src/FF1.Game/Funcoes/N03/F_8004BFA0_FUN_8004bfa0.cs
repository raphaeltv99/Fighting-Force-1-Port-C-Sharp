// PS1 0x8004BFA0  FUN_8004bfa0
// Traduzido de: referencia/GAME/8004BFA0_FUN_8004bfa0.c
// IA de aproximacao: com alvo valido em 0x43C0, mede a distancia (16.16 -> inteiro) e
// escolhe a animacao (0x45/0x52/0x57) conforme os limiares 0x108/0xD8/0x280 e os campos
// 0x4324/0x431C. Sem alvo (0x43C0 == -1) tenta FUN_8004c4a4 e toca 0x45.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004BFA0)]
    public static void FUN_8004bfa0(int param_1)
    {
        int iVar1 = param_1 * 0xF4;
        int iVar2;
        uint uVar4 = 0;
        uint puVar5 = 0x800B4318u + (uint)(param_1 * 0x3D * 4);
        int iVar3 = S32(0x800B43C0u + (uint)iVar1);
        uint uVar6 = U32(0x800B3BE8u + (uint)(S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) * 4));
        if (iVar3 == -1)
        {
            if (FUN_8004c4a4((int)puVar5) == 0)
            {
                return;
            }
            uVar4 = 0x45;
            goto LAB_8004c10c;
        }
        iVar2 = FUN_800163f4(S32(0x800B4340u + (uint)(param_1 * 0x3D * 4)),
                             S32(0x800B4348u + (uint)(param_1 * 0x3D * 4)),
                             S32(0x800B4340u + (uint)(iVar3 * 0x3D * 4)),
                             S32(0x800B4348u + (uint)(iVar3 * 0x3D * 4)));
        iVar2 = iVar2 >> 0x10;
        FUN_800483bc(param_1, S32(0x800B4340u + (uint)(iVar3 * 0x3D * 4)),
                     S32(0x800B4348u + (uint)(iVar3 * 0x3D * 4)));
        if (S32(0x800B4324u + (uint)(param_1 * 0x3D * 4)) == 0)
        {
            if (iVar2 < 0x108)
            {
                goto LAB_8004c088;
            }
        }
        else if (iVar2 < 0xD8)
        {
            goto LAB_8004c088;
        }
        if (iVar2 < 0x280)
        {
            if (S32(0x800B431Cu + (uint)(param_1 * 0x3D * 4)) != -1 && !FUN_8004c464((int)puVar5, 0x45))
            {
                return;
            }
        }
        else
        {
            if (S32(0x800B431Cu + (uint)(param_1 * 0x3D * 4)) != -1)
            {
                return;
            }
            if (FUN_8001a068((int)uVar6, 0x57) != 0)
            {
                uVar4 = 0x57;
                goto LAB_8004c10c;
            }
        }
        uVar4 = 0x52;
        goto LAB_8004c10c;
    LAB_8004c088:
        uVar4 = 0;
        W32(0x800B43D4u + (uint)iVar1, 0);
        W32(0x800B43BCu + (uint)iVar1, 3);
    LAB_8004c10c:
        FUN_8004c4d8((int)puVar5, (int)uVar6, (int)uVar4);
        return;
    }
}
