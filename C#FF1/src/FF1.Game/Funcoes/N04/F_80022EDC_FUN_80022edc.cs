// PS1 0x80022EDC  FUN_80022edc
// Traduzido de: referencia/GAME/80022EDC_FUN_80022edc.c
// Ajusta o projetil/proprio objeto param_2 a partir do dono param_4: som 0xE8, campo +0x18 = 0x28,
// +0x1C recebe o produto de 32 bits ((param_4 - g_chars) * 0xC10C9715) >> 2 (mult/mflo/sra),
// +0x20 guarda o angulo FUN_8001627c e +0x16 a diferenca de altura * 4, limitada a 0x200/-0x200.
// O subu com 0x800B4318 e o mult de 32 bits vem do assembly (0x80022F54-0x80022F7C).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80022EDC)]
    public static uint FUN_80022edc(uint param_1, uint param_2, uint param_3, uint param_4)
    {
        if (param_4 != 0)
        {
            FUN_8001697c(0x361, S32(param_3), S32(param_3 + 4), S32(param_3 + 2 * 4));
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
            FUN_80056670(0xE8, 0xFF, 0x1800);
            W16(param_2 + 0x18, 0x28);
            int iOff = unchecked((int)(param_4 - Enderecos.g_chars));
            W16(param_2 + 0x1C, unchecked((ushort)(short)(unchecked(iOff * unchecked((int)0xC10C9715u)) >> 2)));
            int iVar2 = (int)FUN_8001627c(S16(param_4 + 0x2A), S16(param_4 + 0x32),
                                          S16(param_2 + 6), S16(param_2 + 0xE));
            W16(param_2 + 0x20, unchecked((ushort)(short)iVar2));
            iVar2 = unchecked(iVar2 - (int)U16(param_4 + 0x38));
            W16(param_2 + 0x16, unchecked((ushort)(short)unchecked(iVar2 * 4)));
            iVar2 = unchecked(iVar2 * 0x40000) >> 0x10;
            if (iVar2 < 0x201)
            {
                ushort uVar1 = 0xFE00;
                if (-0x201 < iVar2)
                {
                    return 0;
                }
                W16(param_2 + 0x16, uVar1);
                return 0;
            }
            W16(param_2 + 0x16, 0x200);
        }
        return 0;
    }
}
