// PS1 0x8005D820  FUN_8005d820
// Traduzido de: referencia/GAME/8005D820_FUN_8005d820.c
// 0x80094550/0x80094554 guardam indices em g_weapons (0x8009A3C8, 0x24 bytes cada: sll 3 + addu +
// sll 2 em 0x8005D948-0x8005D950) comparados com param_1; -1 desativa.
// 0x80093DD8 e lida como byte (lb) e 0x8008D4D4 tem os 5 bits baixos testados (andi 0x1f).
// A tabela 0x800821D4 e indexada pelo quarto do word param_1+0x1C (lh/sll 2 em 0x8005DA48).
// O goto LAB_8005da68 (salta a chamada comum a FUN_80010b18) virou o bool `chamar` (CS0159).
// conferir-ignora: escala (g_weapons vem de Enderecos.cs, 0x24 bytes por item; o passo *9 words
// foi conferido no assembly: sll 3 + addu + sll 2 em 0x8005D948-0x8005D950).
// Globais: 0x80081720, 0x800821D4, 0x8008D4BC, 0x8008D4D4, 0x80093DD8, 0x80094550 e 0x80094554.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005D820)]
    public static void FUN_8005d820(uint param_1)   // param_1: int*
    {
        int iVar2;
        uint uVar1 = 0;
        bool chamar = true;

        iVar2 = S32(param_1);
        FUN_80010040();
        FUN_8005c740(param_1);
        if (-1 < (int)S16(param_1 + 0x16) || (U16(param_1 + 0x16) & 2) == 0)
        {
            if ((uint)(iVar2 - 0x1F0) < 2u && 0 < S16(param_1 + 0x16))
            {
                FUN_8002bdd0((int)param_1);
            }
            // conferir-ignora: 6 7 (param_1[6]/[7] em int* = +0x18/+0x1C)
            if (S32(param_1 + 8) == 0 && S16(param_1 + 0x18) == 0)
            {
                if (iVar2 == 0x1DD)
                {
                    FUN_800100c4(0, 0, unchecked((int)0xFFC80000));
                }
                if (iVar2 == 0x1EA)
                {
                    FUN_800100c4(0, 0, unchecked((int)0xFFD80000));
                }
                if (iVar2 == 0x2AB)
                {
                    FUN_800100c4(0, 0, unchecked((int)0xFFD80000));
                }
                if (iVar2 == 0x1FC)
                {
                    FUN_800100c4(0, 0x280000, 0);
                }
                if (iVar2 == 0x203)
                {
                    FUN_800100c4(0, 0x280000, unchecked((int)0xFFE00000));
                }
                if (((S32(0x80094550) != -1) &&
                     (Enderecos.g_weapons + (uint)(S32(0x80094550) * 9) * 4 == param_1)) ||
                    ((S32(0x80094554) != -1) &&
                     (Enderecos.g_weapons + (uint)(S32(0x80094554) * 9) * 4 == param_1)))
                {
                    if (S8(0x80093DD8) == 0 && (U32(0x8008D4D4) & 0x1F) == 0)
                    {
                        W32(0x8008D4BC, 0x2CFFFFFF);
                    }
                }
                uVar1 = U32(0x80081720 + (uint)(iVar2 * 4));
            }
            else
            {
                FUN_80010b18(U32(0x80081720 + (uint)(iVar2 * 4)), 0u, 0);
                if (iVar2 != 0x2AB || S16(param_1 + 0x1C) < 1)
                {
                    chamar = false;
                }
                else
                {
                    W16(param_1 + 0x1C, S16(param_1 + 0x1C) - 1);
                    FUN_800104a0(0x2000);
                    FUN_800100c4(0, 0, 0x900000);
                    uVar1 = U32(0x800821D4 + (uint)(S16(param_1 + 0x1C) * 4));
                }
            }
            if (chamar)
            {
                FUN_80010b18(uVar1, 0u, 0);
            }
        }
        FUN_80010028();
        return;
    }
}
