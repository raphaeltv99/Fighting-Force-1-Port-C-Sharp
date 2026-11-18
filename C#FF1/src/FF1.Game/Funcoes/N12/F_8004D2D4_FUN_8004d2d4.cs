// PS1 0x8004D2D4  FUN_8004d2d4
// Traduzido de: referencia/GAME/8004D2D4_FUN_8004d2d4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004D2D4)]
    public static void FUN_8004d2d4(int param_1)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        uint uVar4;
        uint puVar5;   // uint*
        uint uVar6;

        iVar1 = param_1 * 0xF4;
        puVar5 = Enderecos.g_chars + (uint)(param_1 * 0x3D * 4);
        uVar6 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4));
        iVar2 = FUN_8004cfe4(param_1);
        if (iVar2 < 0)
        {
            FUN_80053558(param_1);
            return;
        }
        if ((S32(0x800B43F4 + (uint)iVar1)) < 0x101)
        {
            if (-0x141 < (S32(0x800B43F4 + (uint)iVar1)))
            {
                iVar2 = (int)(U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4)));
                W32(0x800B43FC + (uint)iVar1, 0x90000u);
                if (iVar2 == 0xFF)
                {
                    if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) != 0xFFFFFFFFu)
                    {
                        return;
                    }
                    uVar4 = 0x100u;
                }
                else if (iVar2 == 0xFE)
                {
                    if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) != 0xFFFFFFFFu)
                    {
                        return;
                    }
                    uVar4 = 0x100u;
                }
                else
                {
                    if (iVar2 != 0x100)
                    {
                        if (iVar2 == 0x102)
                        {
                            if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) != 0xFFFFFFFFu)
                            {
                                return;
                            }
                            uVar4 = 0x103u;
                            goto LAB_8004d628;
                        }
                        if (iVar2 == 0x101)
                        {
                            if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) != 0xFFFFFFFFu)
                            {
                                return;
                            }
                            uVar4 = 0x103u;
                            goto LAB_8004d628;
                        }
                        if (iVar2 != 0x103)
                        {
                            if (iVar2 != 0x10A)
                            {
                                return;
                            }
                            if ((S32(0x800B43F8 + (uint)iVar1)) <= S32(0x80093DD0))
                            {
                                uVar4 = 0x10Cu;
                                goto LAB_8004d628;
                            }
                        }
                    }
                    if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) != 0xFFFFFFFFu)
                    {
                        return;
                    }
                    uVar4 = 0x10Au;
                }
            LAB_8004d628:
                FUN_8004c4d8((int)puVar5, (int)uVar6, (int)uVar4);
                return;
            }
            iVar2 = (int)(U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4)));
            W32(0x800B43FC + (uint)iVar1, 0x290000u);
            if (iVar2 == 0xFF)
            {
                if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) != 0xFFFFFFFFu)
                {
                    goto LAB_8004d518;
                }
                uVar4 = 0x100u;
            }
            else if (iVar2 == 0xFE)
            {
                if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) != 0xFFFFFFFFu)
                {
                    goto LAB_8004d518;
                }
                uVar4 = 0x100u;
            }
            else if (iVar2 == 0x100)
            {
                iVar2 = (int)(U32(0x800B431C + (uint)((param_1 * 0x3D) * 4)));
                iVar3 = -1;
                goto LAB_8004d500;
            }
            else if (iVar2 == 0x102)
            {
                if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) != 0xFFFFFFFFu)
                {
                    goto LAB_8004d518;
                }
                uVar4 = 0x101u;
            }
            else
            {
                if (iVar2 != 0x101)
                {
                    iVar3 = 0x10A;
                    if (iVar2 == 0x103)
                    {
                        iVar2 = (int)(U32(0x800B431C + (uint)((param_1 * 0x3D) * 4)));
                        iVar3 = -1;
                    }
                    goto LAB_8004d500;
                }
                if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) != 0xFFFFFFFFu)
                {
                    goto LAB_8004d518;
                }
                uVar4 = 0x101u;
            }
        }
        else
        {
            iVar2 = (int)(U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4)));
            W32(0x800B43FC + (uint)iVar1, 0x590000u);
            if ((iVar2 == 0xFF) && ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu))
            {
                FUN_8004c4d8((int)puVar5, (int)uVar6, 0xFE);
            }
            iVar2 = (int)(U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4)));
            if (iVar2 == 0xFE)
            {
                if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) != 0xFFFFFFFFu)
                {
                    goto LAB_8004d518;
                }
                uVar4 = 0xFEu;
            }
            else if (iVar2 == 0x100)
            {
                iVar2 = (int)(U32(0x800B431C + (uint)((param_1 * 0x3D) * 4)));
                iVar3 = -1;
                goto LAB_8004d424;
            }
            else if (iVar2 == 0x102)
            {
                if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) != 0xFFFFFFFFu)
                {
                    goto LAB_8004d518;
                }
                uVar4 = 0x103u;
            }
            else
            {
                if (iVar2 != 0x101)
                {
                    iVar3 = 0x10A;
                    if (iVar2 == 0x103)
                    {
                        iVar2 = (int)(U32(0x800B431C + (uint)((param_1 * 0x3D) * 4)));
                        iVar3 = -1;
                    }
                    goto LAB_8004d424;
                }
                if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) != 0xFFFFFFFFu)
                {
                    goto LAB_8004d518;
                }
                uVar4 = 0x103u;
            }
        }
    LAB_8004d510:
        FUN_8004c4d8((int)puVar5, (int)uVar6, (int)uVar4);
    LAB_8004d518:
        W32(0x800B43F8 + (uint)iVar1, S32(0x80093DD0) + 0x14);
        return;
    LAB_8004d500:
        if (iVar2 != iVar3)
        {
            goto LAB_8004d518;
        }
        uVar4 = 0x102u;
        goto LAB_8004d510;
    LAB_8004d424:
        if (iVar2 != iVar3)
        {
            goto LAB_8004d518;
        }
        uVar4 = 0xFFu;
        goto LAB_8004d510;
    }
}
