// PS1 0x80053558  FUN_80053558
// Traduzido de: referencia/GAME/80053558_FUN_80053558.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80053558)]
    public static void FUN_80053558(int param_1)
    {
        short sVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        uint puVar6;   // uint*
        uint uVar7;

        iVar2 = param_1 * 0xF4;
        puVar6 = Enderecos.g_chars + (uint)(param_1 * 0x3D * 4);
        uVar7 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4));
        iVar3 = FUN_8004c9b0((int)puVar6);
        FUN_800531c4(param_1);
        iVar4 = S32(0x800B43C0 + (uint)iVar2);
        if (iVar4 == -1)
        {
            iVar2 = S32(0x800B43E0 + (uint)iVar2);
            if (iVar3 != iVar2)
            {
                goto LAB_80053900;
            }
            iVar3 = (int)(U32(0x800B431C + (uint)((param_1 * 0x3D) * 4)));
        }
        else
        {
            iVar5 = S32(0x800B43BC + (uint)iVar2);
            if (iVar5 == 2)
            {
                iVar4 = (int)(FUN_80047ce4(param_1, (int)(U32(0x800B4340 + (uint)((iVar4 * 0x3D) * 4))), (int)(U32(0x800B4348 + (uint)((iVar4 * 0x3D) * 4))), 6u));
                if (iVar4 != 0)
                {
                    return;
                }
            }
            else
            {
                if (iVar5 == 1)
                {
                    iVar3 = (int)(S8((uint)(((unchecked((int)0x800B4394u)) + iVar2) + 2)));
                    if (iVar3 == -1)
                    {
                        iVar3 = -1;
                    }
                    else
                    {
                        iVar3 = (int)(U32(Enderecos.g_weapons + (uint)((iVar3 * 9) * 4)));
                    }
                    if ((iVar3 == -1) && ((iVar4 = S8(0x800B4394 + (uint)iVar2 + 1)) != -1))
                    {
                        iVar3 = (int)(U32(Enderecos.g_weapons + (uint)((iVar4 * 9) * 4)));
                    }
                    if (((((((uint)iVar3 - 0x1F3u) < 5u) || (iVar3 == 0x203)) || (iVar3 == 0x1FA)) || ((iVar3 == 0x1FD) || (((uint)iVar3 - 0x1FBu) < 2u))) || (0x29u < ((uint)iVar3 - 0x209u)))
                    {
                        iVar2 = (int)(FUN_80047ce4(param_1, (int)(U32(0x800B4340 + (uint)(((S32(0x800B43C0 + (uint)iVar2)) * 0x3D) * 4))), (int)(U32(0x800B4348 + (uint)(((S32(0x800B43C0 + (uint)iVar2)) * 0x3D) * 4))), 5u));
                    }
                    else
                    {
                        iVar3 = (int)(FUN_80047ce4(param_1, (int)(U32(0x800B4340 + (uint)(((S32(0x800B43C0 + (uint)iVar2)) * 0x3D) * 4))), (int)(U32(0x800B4348 + (uint)(((S32(0x800B43C0 + (uint)iVar2)) * 0x3D) * 4))), 6u));
                        if (iVar3 != 0)
                        {
                            return;
                        }
                        sVar1 = (short)(FUN_800483bc(param_1, (int)(U32(0x800B4340 + (uint)(((S32(0x800B43C0 + (uint)iVar2)) * 0x3D) * 4))), (int)(U32(0x800B4348 + (uint)(((S32(0x800B43C0 + (uint)iVar2)) * 0x3D) * 4)))));
                        if (((ushort)((uint)sVar1 + 0x7FFu)) < 0xFFF)
                        {
                            FUN_8004c4d8((int)puVar6, (int)uVar7, 0x9F);
                        }
                        iVar2 = -1;
                    }
                    if (iVar2 != 0)
                    {
                        return;
                    }
                    FUN_800532b8(param_1);
                    return;
                }
                if (iVar5 == 4)
                {
                    iVar3 = (int)(FUN_80047ce4(param_1, (int)(U32(0x8009A3CC + (uint)((iVar4 * 9) * 4))), (int)(U32(0x8009A3D4 + (uint)((iVar4 * 9) * 4))), 0u));
                    if (iVar3 != 0)
                    {
                        return;
                    }
                    iVar2 = (int)(U32(Enderecos.g_weapons + (uint)(((S32(0x800B43C0 + (uint)iVar2)) * 9) * 4)));
                    if (iVar2 < 0x20A)
                    {
                        if (((iVar2 == 0x1FD) || (((uint)iVar2 - 0x1FBu) < 2u)) || (iVar2 == 0x1FA))
                        {
                            iVar2 = 0x7B;
                        }
                        else if ((iVar2 == 0x203) || (iVar2 == 0x1F8))
                        {
                            iVar2 = 0x7E;
                        }
                        else
                        {
                            iVar2 = 0x76;
                        }
                    }
                    else
                    {
                        iVar2 = 0x79;
                    }
                    goto LAB_80053900;
                }
            }
            iVar2 = S32(0x800B43E0 + (uint)iVar2);
            if (iVar3 != iVar2)
            {
                goto LAB_80053900;
            }
            iVar3 = (int)(U32(0x800B431C + (uint)((param_1 * 0x3D) * 4)));
        }
        if (iVar3 != -1)
        {
            return;
        }
    LAB_80053900:
        FUN_8004c4d8((int)puVar6, (int)uVar7, iVar2);
        return;
    }
}
