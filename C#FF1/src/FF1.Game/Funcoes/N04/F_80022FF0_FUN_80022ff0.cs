// PS1 0x80022FF0  FUN_80022ff0
// Traduzido de: referencia/GAME/80022FF0_FUN_80022ff0.c
// Angulo FUN_8001627c entre param_2 e o dono param_4 (+0x100, mascara 0x7FF) escolhe a animacao:
// +0x18 = 0x60 e +0x16/+0x1A nos tres setores (0x3FF/0x7FF, 1/0). Se param_2+0x1E tem indice
// valido (nao -1), escreve os campos de 0x800B8A00 (+0x12*2 e +0x24) e volta o indice a -1.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80022FF0)]
    public static uint FUN_80022ff0(uint param_1, uint param_2, uint param_3, uint param_4)
    {
        if (param_4 == 0)
        {
            return 0;
        }
        FUN_8001697c(0x361, S32(param_3), S32(param_3 + 4), S32(param_3 + 2 * 4));
        FUN_80056670(0x85, 0x506, 0x1900);
        uint uVar3 = 0x17;
        uint uVar4;
        if (U32(param_3 + 3 * 4) == 0)
        {
            uVar3 = 0x21;
            uVar4 = 0xFF;
        }
        else
        {
            uVar4 = 0xC0;
        }
        FUN_80056670((int)uVar3, (int)uVar4, 0x1800);
        short sVar1 = unchecked((short)FUN_8001627c(S16(param_2 + 6), S16(param_2 + 0xE),
                                                   S16(param_4 + 0x2A), S16(param_4 + 0x32)));
        ushort uVar5 = unchecked((ushort)((sVar1 + 0x100) & 0x7FF));
        W16(param_2 + 0x18, 0x60);
        if (uVar5 < 0x200)
        {
            W16(param_2 + 0x1A, 1);
            W16(param_2 + 0x16, 0x3FF);
        }
        else
        {
            ushort uVar2 = 0x3FF;
            bool escreveSetor = true;
            if (0x3FF < uVar5)
            {
                if (uVar5 < 0x600)
                {
                    W16(param_2 + 0x1A, 1);
                    W16(param_2 + 0x16, 0x7FF);
                    escreveSetor = false;
                }
                else
                {
                    uVar2 = 0x7FF;
                }
            }
            if (escreveSetor)
            {
                W16(param_2 + 0x16, uVar2);
                W16(param_2 + 0x1A, 0);
            }
            // LAB_800230EC: fim dos tres setores de angulo
        }
        W16(param_2 + 0x1C, 0x2000);
        if (S16(param_2 + 0x1E) != -1)
        {
            int idx = S16(param_2 + 0x1E);
            int iOff = unchecked((int)(param_4 - Enderecos.g_chars));
            W16(0x800B8A0Au + (uint)idx * 0x12 * 2, 1);
            W16(0x800B8A08u + (uint)idx * 0x24, 0xC);
            W16(0x800B8A10u + (uint)idx * 0x24, 0xFFF8);
            W16(0x800B8A00u + (uint)idx * 0x12 * 2, unchecked((ushort)((uVar5 - 0x500) * 0x20)));
            W16(0x800B8A0Cu + (uint)idx * 0x24,
                unchecked((ushort)(short)(unchecked(iOff * unchecked((int)0xC10C9715u)) >> 2)));
            W16(0x800B8A0Eu + (uint)idx * 0x24, 0);
            W16(0x800B8A12u + (uint)idx * 0x24, 1);
            W16(param_2 + 0x1E, 0xFFFF);
        }
        return 0;
    }
}
