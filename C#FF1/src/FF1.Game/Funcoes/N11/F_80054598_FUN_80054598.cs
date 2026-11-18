// PS1 0x80054598  FUN_80054598
// Traduzido de: referencia/GAME/80054598_FUN_80054598.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80054598)]
    public static void FUN_80054598(int param_1)
    {
        short sVar1;
        int iVar2;
        int iVar3;
        uint uVar4;
        int iVar5;
        uint uVar6;
        uint uVar7;
        uint puVar8;   // uint*
        uint puVar9;   // byte*

        iVar2 = param_1 * 0xF4;
        puVar8 = Enderecos.g_chars + (uint)((param_1 * 0x3D) * 4);
        puVar9 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4));
        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) != 0xFFFFFFFFu)
        {
            return;
        }
        iVar5 = (int)((sbyte)(U8(0x800B4392 + (uint)iVar2)));
        if (iVar5 == -1)
        {
            goto LAB_8005478c;
        }
        else
        {
            iVar3 = iVar5 * 0xF4;
            if ((((puVar9 == 0x800849A4u) || (puVar9 == 0x80082E8Cu)) || (puVar9 == 0x80083794u)) || (puVar9 == 0x80082A08u))
            {
                W8(0x800B4392 + (uint)iVar2, (byte)0xFF);
                sVar1 = (short)(U16(0x800B434C + (uint)((iVar5 * 0x7A) * 2)));
                W8(0x800B4390 + (uint)iVar3, (byte)0xFF);
                W8(0x800B4399 + (uint)iVar3, (sbyte)param_1);
                uVar6 = U32(0x800B3BE8 + (uint)(sVar1 * 4));
                uVar7 = 0xB5u;
            }
            else
            {
                uVar4 = rand();
                uVar4 = uVar4 & 3u;
                if (uVar4 == 0u)
                {
                    FUN_8004c4d8((int)puVar8, (int)puVar9, 0xA);
                    return;
                }
                if (uVar4 == 1u)
                {
                    FUN_8004c4d8((int)puVar8, (int)puVar9, 0x28);
                    return;
                }
                if (1u < (uVar4 - 2u))
                {
                    W8(0x800B4392 + (uint)iVar2, (byte)0xFF);
                    sVar1 = (short)(U16(0x800B434C + (uint)((iVar5 * 0x7A) * 2)));
                    W8(0x800B4390 + (uint)iVar3, (byte)0xFF);
                    FUN_800237cc((int)(Enderecos.g_chars + (uint)((iVar5 * 0x3D) * 4)), U32(0x800B3BE8 + (uint)(sVar1 * 4)), 0x45);
                    goto LAB_8005478c;
                }
                W8(0x800B4392 + (uint)iVar2, (byte)0xFF);
                W8(0x800B4390 + (uint)iVar3, (byte)0xFF);
                W8(0x800B4399 + (uint)iVar3, (sbyte)param_1);
                if (puVar9 == 0x80084520u)
                {
                    uVar6 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar5 * 0x7A) * 2)))) * 4));
                    uVar7 = 0xB6u;
                }
                else
                {
                    uVar6 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar5 * 0x7A) * 2)))) * 4));
                    uVar7 = 0xB4u;
                }
            }
            FUN_800237cc((int)(Enderecos.g_chars + (uint)((iVar5 * 0x3D) * 4)), uVar6, (int)uVar7);
            FUN_8004c4d8((int)puVar8, (int)puVar9, 0xB1);
        }
        return;
    LAB_8005478c:
        FUN_800532b8(param_1);
        return;
    }
}
