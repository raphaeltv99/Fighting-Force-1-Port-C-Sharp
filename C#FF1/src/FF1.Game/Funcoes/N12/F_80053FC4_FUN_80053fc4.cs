// PS1 0x80053FC4  FUN_80053fc4
// Traduzido de: referencia/GAME/80053FC4_FUN_80053fc4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80053FC4)]
    public static void FUN_80053fc4(int param_1)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        ushort uVar5;
        int iVar6;
        uint uVar7;
        uint puVar8;   // byte*

        iVar2 = param_1 * 0xF4;
        puVar8 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4));
        W32(0x80093D24, S32(0x80093D24) + 1);
        W32(0x800B43C0 + (uint)iVar2, 0xFFFFFFFFu);
        iVar3 = FUN_8004c9b0((int)(Enderecos.g_chars + (uint)((param_1 * 0x3D) * 4)));
        if (((sbyte)(U8(0x800B4392 + (uint)iVar2))) != -1)
        {
            W8(0x800B4390 + (uint)(((sbyte)(U8(0x800B4392 + (uint)iVar2))) * 0xF4), (byte)0xFF);
            W8(0x800B4392 + (uint)iVar2, (byte)0xFF);
        }
        if (((U32(0x800B4394 + (uint)((param_1 * 0x3D) * 4))) & 0xFFFF00u) != 0xFFFF00u)
        {
            FUN_80017e30(param_1);
        }
        iVar1 = S32(0x80093DD0);
        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) != 0xFFFFFFFFu)
        {
            return;
        }
        if (((short)(U16(0x800B435A + (uint)((param_1 * 0x7A) * 2)))) < 1)
        {
            return;
        }
        if (((int)(U32(0x800B43C8 + (uint)((param_1 * 0x3D) * 4)))) < S32(0x80093DD0))
        {
            iVar6 = (int)(U32(0x800B43D0 + (uint)((param_1 * 0x3D) * 4)));
            iVar3 = (int)(U32(0x800B43CC + (uint)((param_1 * 0x3D) * 4)));
            W32(0x800B43C0 + (uint)iVar2, 0xFFFFFFFFu);
            iVar4 = (int)((short)(U16(0x800B4360 + (uint)((param_1 * 0x7A) * 2))));
            iVar2 = (int)(((uint)(U8((uint)(((iVar6 * 8) + iVar3) + 2)))) * (uint)(iVar4 - ((short)(U16(0x800B435A + (uint)((param_1 * 0x7A) * 2))))));
            if (iVar4 == 0)
            {
                trap(0x1C00u);
            }
            if ((iVar4 == -1) && ((uint)iVar2 == 0x80000000u))
            {
                trap(0x1800u);
            }
            W32(0x800B43C8 + (uint)((param_1 * 0x3D) * 4), (iVar1 + (iVar2 / iVar4)) + 1);
            return;
        }
        if (iVar3 == 0xB5)
        {
            uVar7 = 0xFCu;
            W16(0x800B4350 + (uint)((param_1 * 0x7A) * 2), (U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2))) ^ 0x400);
        }
        else if (iVar3 == 0xB7)
        {
            if ((((puVar8 == 0x80082A08u) || (puVar8 == 0x80082E8Cu)) || (puVar8 == 0x80083794u)) || (puVar8 == 0x800849A4u))
            {
                FUN_80053558(param_1);
                return;
            }
            uVar7 = 0xFDu;
        }
        else
        {
            if (iVar3 == 0x8E)
            {
                if ((puVar8 != 0x80082A08u) && (puVar8 != 0x80082E8Cu))
                {
                    uVar7 = 0xFCu;
                    if (puVar8 == 0x80083794u)
                    {
                        goto LAB_8005436c;
                    }
                    uVar7 = 0xFDu;
                    if (puVar8 != 0x800849A4u)
                    {
                        goto LAB_8005436c;
                    }
                }
            }
            else if (iVar3 == 0x8C)
            {
                if ((puVar8 != 0x80082A08u) && (puVar8 != 0x80082E8Cu))
                {
                    uVar7 = 0xFCu;
                    if (puVar8 == 0x80083794u)
                    {
                        goto LAB_8005436c;
                    }
                    uVar7 = 0xFDu;
                    if (puVar8 != 0x800849A4u)
                    {
                        W16(0x800B4350 + (uint)((param_1 * 0x7A) * 2), (U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2))) ^ 0x400);
                        goto LAB_8005436c;
                    }
                }
            }
            else
            {
                if ((((iVar3 == 0x9A) || (((uint)iVar3 - 0xB6u) < 2u)) || (iVar3 == 0x8E)) || (iVar3 == 0xF1))
                {
                    if (iVar3 == 0x8C)
                    {
                        W16(0x800B4350 + (uint)((param_1 * 0x7A) * 2), (U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2))) ^ 0x400);
                    }
                    uVar7 = 0xFDu;
                    goto LAB_8005436c;
                }
                if ((iVar3 == 0xB8) || (iVar3 == 0x8D))
                {
                    uVar5 = (ushort)(((U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2))) - 0x200) & 0x7FF);
                    W16(0x800B4350 + (uint)((param_1 * 0x7A) * 2), uVar5);
                    if (iVar3 == 0x8D)
                    {
                        W16(0x800B4350 + (uint)((param_1 * 0x7A) * 2), uVar5 ^ 0x400);
                    }
                }
                else
                {
                    if ((iVar3 == 0xBC) || (iVar3 == 0x94))
                    {
                        uVar7 = 0xFDu;
                        W16(0x800B4350 + (uint)((param_1 * 0x7A) * 2), ((U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2))) + 0x200) & 0x7FF);
                        goto LAB_8005436c;
                    }
                    if (iVar3 == 0xBD)
                    {
                        uVar7 = 0xFCu;
                        W16(0x800B4350 + (uint)((param_1 * 0x7A) * 2), ((U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2))) - 0x200) & 0x7FF);
                        goto LAB_8005436c;
                    }
                    if (iVar3 == 0x119)
                    {
                        W32(0x800B4344 + (uint)((param_1 * 0x3D) * 4), 0u);
                    }
                }
            }
            uVar7 = 0xFCu;
        }
    LAB_8005436c:
        FUN_8004c4d8((int)(Enderecos.g_chars + (uint)((param_1 * 0x3D) * 4)), (int)puVar8, (int)uVar7);
        return;
    }
}
