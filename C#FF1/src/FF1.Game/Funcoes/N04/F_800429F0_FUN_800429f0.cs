// PS1 0x800429F0  FUN_800429f0
// Traduzido de: referencia/GAME/800429F0_FUN_800429f0.c
// Rascunho revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800429F0)]
    public static void FUN_800429f0(int param_1)   // param_1: undefined4*
    {
        short sVar1;
        ushort uVar2;
        int iVar3;

        if ((S8(0x80093DD9) == 0) && (S32(0x80093D60) == 0))
        {
            return;
        }
        if ((S32(0x80093D60) == 0) && !FUN_800473b0(unchecked((int)0xF7650000u)))
        {
            return;
        }
        if (S16((uint)(param_1 + 0x1A)) == 0)
        {
            W16((uint)(S32(0x800941CC) + 0xC), (ushort)3);
            W32(0x80093D60, 1u);
            W16((uint)(param_1 + 0x1A), (ushort)1);
            FUN_80056670(0xF4, 0xFF, 0x1800);
            FUN_80056670(0xF5, 0xFF, 0x1800);
            W8(0x80093DD9, (byte)0);
            return;
        }
        if (S16((uint)(param_1 + 0x1A)) == 1)
        {
            // C: *(short *)(param_1 + 6) e param_1[6] = indice 6 de undefined4*, offset 0x18
            sVar1 = S16((uint)(param_1 + 0x18));
            W16((uint)(param_1 + 0x18), sVar1 + 8);
            if ((short)(sVar1 + 8) < 0x141)
            {
                goto LAB_80042b30;
            }
            W16((uint)(S32(0x800941D0) + 0xC), (ushort)0);
            uVar2 = 2;
        }
        else
        {
            if (S16((uint)(param_1 + 0x1A)) != 2)
            {
                if (S16((uint)(param_1 + 0x1A)) != 3)
                {
                    return;
                }
                if (!FUN_800473b0(unchecked((int)0xFA300000u)))
                {
                    return;
                }
                W16((uint)(S32(0x800941D0) + 0xC), (ushort)3);
                W32(0x80093D60, 2u);
                W32((uint)param_1, 0x37u);
                return;
            }
            sVar1 = S16((uint)(param_1 + 0x18));
            W16((uint)(param_1 + 0x18), sVar1 + 8);
            if ((short)(sVar1 + 8) < 0x301)
            {
                goto LAB_80042b30;
            }
            W16((uint)(param_1 + 0x18), (ushort)0x300);
            uVar2 = 3;
        }
        W16((uint)(param_1 + 0x1A), uVar2);
    LAB_80042b30:
        W32((uint)(param_1 + 8), (uint)(S16((uint)(param_1 + 0x18)) * -0x10000));
        return;
    }
}
