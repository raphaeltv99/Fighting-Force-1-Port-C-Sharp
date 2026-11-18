// PS1 0x8004F084  FUN_8004f084
// Traduzido de: referencia/GAME/8004F084_FUN_8004f084.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004F084)]
    public static void FUN_8004f084(int param_1)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        uint puVar5;   // uint*
        uint uVar6;

        iVar1 = param_1 * 0xF4;
        puVar5 = Enderecos.g_chars + (uint)(param_1 * 0x3D * 4);
        uVar6 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4));
        if (((U32(0x800B4334 + (uint)((param_1 * 0x3D) * 4))) & 0x4000u) != 0u)
        {
            FUN_80056670(0x11, 0xF0, 0x1800);
        }
        iVar2 = FUN_8004c9b0((int)puVar5);
        FUN_800531c4(param_1);
        iVar3 = S32(0x800B43C0 + (uint)iVar1);
        if (iVar3 == -1)
        {
            iVar1 = S32(0x800B43E0 + (uint)iVar1);
            if (iVar2 != iVar1)
            {
                goto LAB_8004f43c;
            }
            iVar2 = (int)(U32(0x800B431C + (uint)((param_1 * 0x3D) * 4)));
        }
        else
        {
            iVar4 = S32(0x800B43BC + (uint)iVar1);
            if (iVar4 == 2)
            {
                iVar3 = (int)(FUN_80047ce4(param_1, (int)(U32(0x800B4340 + (uint)((iVar3 * 0x3D) * 4))), (int)(U32(0x800B4348 + (uint)((iVar3 * 0x3D) * 4))), 0x106u));
                if (iVar3 != 0)
                {
                    return;
                }
            }
            else
            {
                if (iVar4 == 1)
                {
                    iVar2 = (int)(S8((uint)(((unchecked((int)0x800B4394u)) + iVar1) + 2)));
                    if (iVar2 == -1)
                    {
                        iVar2 = -1;
                    }
                    else
                    {
                        iVar2 = (int)(U32(Enderecos.g_weapons + (uint)((iVar2 * 9) * 4)));
                    }
                    if (iVar2 == -1)
                    {
                        iVar3 = (int)(S8((uint)(((unchecked((int)0x800B4394u)) + iVar1) + 1)));
                        iVar2 = -1;
                        if (iVar3 != -1)
                        {
                            iVar2 = (int)(U32(Enderecos.g_weapons + (uint)((iVar3 * 9) * 4)));
                        }
                        if (iVar2 == -1)
                        {
                            iVar2 = (int)(FUN_80047ce4(param_1, (int)(U32(0x800B4340 + (uint)(((S32(0x800B43C0 + (uint)iVar1)) * 0x3D) * 4))), (int)(U32(0x800B4348 + (uint)(((S32(0x800B43C0 + (uint)iVar1)) * 0x3D) * 4))), 0x101u));
                            iVar1 = FUN_800163f4((int)(S16((uint)(((unchecked((int)0x800B4340u)) + iVar1) + 2))), (int)(S16((uint)(((unchecked((int)0x800B4348u)) + iVar1) + 2))), (int)(S16((uint)(((unchecked((int)0x800B4340u)) + ((S32(0x800B43C0 + (uint)iVar1)) * 0xF4)) + 2))), (int)(S16((uint)(((unchecked((int)0x800B4348u)) + ((S32(0x800B43C0 + (uint)iVar1)) * 0xF4)) + 2))));
                            if (iVar1 < 0x501)
                            {
                                if (0x280 < iVar1)
                                {
                                    FUN_8004c4d8((int)puVar5, (int)uVar6, 0x10E);
                                    FUN_80056670(0xB3, 0xC0, 0x1800);
                                    iVar2 = 4;
                                }
                            }
                            else
                            {
                                FUN_8004c4d8((int)puVar5, (int)uVar6, 0x111);
                                iVar2 = 4;
                            }
                            goto LAB_8004f2fc;
                        }
                    }
                    iVar2 = (int)(FUN_80047ce4(param_1, (int)(U32(0x800B4340 + (uint)(((S32(0x800B43C0 + (uint)iVar1)) * 0x3D) * 4))), (int)(U32(0x800B4348 + (uint)(((S32(0x800B43C0 + (uint)iVar1)) * 0x3D) * 4))), 0x105u));
                LAB_8004f2fc:
                    if (iVar2 != 0)
                    {
                        return;
                    }
                    FUN_800532b8(param_1);
                    return;
                }
                if (iVar4 == 4)
                {
                    iVar2 = (int)(FUN_80047ce4(param_1, (int)(U32(0x8009A3CC + (uint)((iVar3 * 9) * 4))), (int)(U32(0x8009A3D4 + (uint)((iVar3 * 9) * 4))), 0x100u));
                    if (iVar2 != 0)
                    {
                        return;
                    }
                    iVar1 = (int)(U32(Enderecos.g_weapons + (uint)(((S32(0x800B43C0 + (uint)iVar1)) * 9) * 4)));
                    if (iVar1 < 0x20A)
                    {
                        if (((iVar1 == 0x1FD) || (((uint)iVar1 - 0x1FBu) < 2u)) || (iVar1 == 0x1FA))
                        {
                            iVar1 = 0x7B;
                        }
                        else if ((iVar1 == 0x203) || (iVar1 == 0x1F8))
                        {
                            iVar1 = 0x7E;
                        }
                        else
                        {
                            iVar1 = 0x76;
                        }
                    }
                    else
                    {
                        iVar1 = 0x79;
                    }
                    goto LAB_8004f43c;
                }
            }
            iVar1 = S32(0x800B43E0 + (uint)iVar1);
            if (iVar2 != iVar1)
            {
                goto LAB_8004f43c;
            }
            iVar2 = (int)(U32(0x800B431C + (uint)((param_1 * 0x3D) * 4)));
        }
        if (iVar2 != -1)
        {
            return;
        }
    LAB_8004f43c:
        FUN_8004c4d8((int)puVar5, (int)uVar6, iVar1);
        return;
    }
}
