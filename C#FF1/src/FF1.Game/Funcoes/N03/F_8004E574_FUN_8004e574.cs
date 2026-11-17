// PS1 0x8004E574  FUN_8004e574
// Traduzido de: referencia/GAME/8004E574_FUN_8004e574.c
// Escolhe entre as animacoes 0x10F (alvo proximo e angulo dentro de 0x7FF+-0xFFF) e 0x110:
// a condicao falha se 0x80093DD0 >= 0x43C8, se 0x43BC != 1, se nao ha alvo (0x43C0 == -1),
// se (short)FUN_800483bc + 0x7FF (16 bits) > 0xFFE ou se 0x500 < 0x800941A0. Nao toca nada
// se 0x431C != -1 (acao pendente).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004E574)]
    public static void FUN_8004e574(int param_1)
    {
        int iVar2 = 0;
        uint uVar3;
        uint uVar4 = U32(0x800B3BE8u + (uint)(S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) * 4));
        bool cod = S32(0x80093DD0u) < S32(0x800B43C8u + (uint)(param_1 * 0x3D * 4)) ||
                   S32(0x800B43BCu + (uint)(param_1 * 0xF4)) != 1;
        if (!cod)
        {
            iVar2 = S32(0x800B43C0u + (uint)(param_1 * 0xF4));
            cod = iVar2 == -1;
        }
        if (!cod)
        {
            short sVar1 = (short)FUN_800483bc(param_1, S32(0x800B4340u + (uint)(iVar2 * 0x3D * 4)),
                                              S32(0x800B4348u + (uint)(iVar2 * 0x3D * 4)));
            cod = 0xFFE < (ushort)(sVar1 + 0x7FF) || 0x500 < S32(0x800941A0u);
        }
        if (cod)
        {
            if (S32(0x800B431Cu + (uint)(param_1 * 0x3D * 4)) != -1)
            {
                return;
            }
            uVar3 = 0x110;
        }
        else
        {
            if (S32(0x800B431Cu + (uint)(param_1 * 0x3D * 4)) != -1)
            {
                return;
            }
            uVar3 = 0x10F;
        }
        FUN_8004c4d8((int)(0x800B4318u + (uint)(param_1 * 0x3D * 4)), (int)uVar4, (int)uVar3);
        return;
    }
}
