// PS1 0x8003FDCC  FUN_8003fdcc
// Traduzido de: referencia/GAME/8003FDCC_FUN_8003fdcc.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003FDCC)]
    public static void FUN_8003fdcc(int param_1)
    {
        int iVar1;
        short sVar2;
        ushort uVar3;
        int iVar4;
        int iVar5;
        uint psVar6;   // short*
        int iVar7;
        uint uVar8;
        int iVar9;

        if ((S16((uint)(param_1 + 0x1E))) == 0)
        {
            sVar2 = (short)FUN_80056670(0x91, 0, 0x1A00);
            W16((uint)(param_1 + 0x1E), sVar2 + 1);
        }
        uVar8 = (uint)(0xF9FFFFF < (S32((uint)(param_1 + 4))) ? 1 : 0);
        iVar7 = 0x4B00;
        if (uVar8 == 0u)
        {
            iVar4 = (S32((uint)(param_1 + 0xC))) + ((S16((uint)(param_1 + 0x18))) * 0x200);
        }
        else
        {
            iVar7 = 0x4100;
            iVar4 = (S32((uint)(param_1 + 0xC))) + ((S16((uint)(param_1 + 0x18))) * -0x200);
        }
        W32((uint)(param_1 + 0xC), iVar4);
        psVar6 = 0x80093D00 + uVar8 * 2u;
        sVar2 = (short)((S16((uint)(param_1 + 0x18))) + S16(psVar6));
        W16((uint)(param_1 + 0x18), sVar2);
        if (iVar7 < sVar2)
        {
            W16((uint)(param_1 + 0x18), (short)iVar7);
        }
        if ((S16((uint)(param_1 + 0x18))) < 0)
        {
            W16((uint)(param_1 + 0x18), (ushort)0);
            W16(psVar6, (ushort)0);
            W16((uint)(param_1 + 0x1C), (ushort)2);
            FUN_80056670(0x7C, 0x7F, 0x1600);
            FUN_80056670(0x96, 0xFF, 0x1800);
            FUN_80056670(0xF1, 0xFF, 0x1800);
        }
        iVar4 = S32(0x80093D60);
        sVar2 = S16((uint)(param_1 + 0x1C));
        iVar5 = iVar7 >> 1;
        if (sVar2 == 1)
        {
            if (uVar8 == 0u)
            {
                iVar7 = 0xD800000 - (S32((uint)(param_1 + 0xC)));
            }
            else
            {
                iVar7 = (S32((uint)(param_1 + 0xC))) + -0xD800000;
            }
            if (-1 < iVar7)
            {
                iVar7 = -iVar7;
            }
            iVar7 = (((iVar7 + 0x3E800000) >> 8) / 0x3E80) * ((int)(S16((uint)(param_1 + 0x18))));
            if (iVar5 == 0)
            {
                trap(0x1C00u);
            }
            if ((iVar5 == -1) && ((uint)iVar7 == 0x80000000u))
            {
                trap(0x1800u);
            }
            iVar4 = iVar7 / iVar5;
            if (iVar4 < 0)
            {
                iVar4 = 0;
            }
            else if (0xFF < iVar4)
            {
                iVar4 = 0xFF;
            }
            FUN_80056f08((uint)((S16((uint)(param_1 + 0x1E))) + -1), iVar4);
            goto LAB_8004035c;
        }
        if (sVar2 == 0)
        {
            if (uVar8 == 0u)
            {
                iVar4 = 0xD800000 - (S32((uint)(param_1 + 0xC)));
            }
            else
            {
                iVar4 = (S32((uint)(param_1 + 0xC))) + -0xD800000;
            }
            iVar1 = iVar4;
            if (-1 < iVar4)
            {
                iVar1 = -iVar4;
            }
            iVar1 = (((iVar1 + 0x3E800000) >> 8) / 0x3E80) * ((int)(S16((uint)(param_1 + 0x18))));
            if (iVar5 == 0)
            {
                trap(0x1C00u);
            }
            if ((iVar5 == -1) && ((uint)iVar1 == 0x80000000u))
            {
                trap(0x1800u);
            }
            iVar9 = iVar1 / iVar5;
            if (iVar9 < 0)
            {
                iVar9 = 0;
            }
            else if (0xFF < iVar9)
            {
                iVar9 = 0xFF;
            }
            FUN_80056f08((uint)((S16((uint)(param_1 + 0x1E))) + -1), iVar9);
            iVar5 = (int)(((uint)(U16((uint)(param_1 + 0x18)))) << 0x10);
            if (iVar7 <= (iVar5 >> 0x10))
            {
                iVar5 = iVar5 >> 0x17;
                if (unchecked((uint)(iVar4 - 1)) < 0x1F3FFFFFu)
                {
                    iVar4 = (iVar4 >> 0x10) << 1;
                    iVar7 = (iVar5 * iVar5) * -0x80;
                    if (iVar4 == 0)
                    {
                        trap(0x1C00u);
                    }
                    if ((iVar4 == -1) && ((uint)iVar7 == 0x80000000u))
                    {
                        trap(0x1800u);
                    }
                    W16(0x80093D00 + uVar8 * 2u, (short)(iVar7 / iVar4));
                    W16((uint)(param_1 + 0x1C), (ushort)1);
                    FUN_80056670(0xF2, 0xFF, 0x1600);
                }
            }
            if (S16(0x80093D00 + uVar8 * 2u) != 0)
            {
                goto LAB_8004035c;
            }
            if (S8(0x800941A4) == 0)
            {
                W16((uint)(param_1 + 0x18), (ushort)0xFFFF);
            }
            if ((S16(0x80093D00 + uVar8 * 2u) != 0) || (S8(0x800941A4) == 0))
            {
                goto LAB_8004035c;
            }
            // C: LAB_800402d0
            W16((uint)(param_1 + 0x1C), (ushort)2);
            FUN_80056670(0x7C, 0x7F, 0x1600);
            FUN_80056670(0x96, 0xFF, 0x1800);
        }
        else
        {
            if (sVar2 == 2)
            {
                if ((uVar8 != 0u) && (S32(0x80094674) < 0x20))
                {
                    W32(0x80094674, S32(0x80094674) + 1);
                }
                if (8 < S32(0x80094674))
                {
                    if ((S8(0x800941A4) == 0) || (S32(Enderecos.g_level) != 0xD))
                    {
                        if (1 < S32(0x80093D60))
                        {
                            W8(0x80093DD9, (byte)0);
                        }
                    }
                    else
                    {
                        W16((uint)(S32(0x800941C8) + 0xC), (ushort)0);
                        W16((uint)(S32(0x800941CC) + 0xC), (ushort)0);
                    }
                }
                if (S32(0x80094674) < 0x1F)
                {
                    goto LAB_8004035c;
                }
                if (S8(0x800941A4) == 0)
                {
                    W16((uint)(param_1 + 0x1C), (ushort)3);
                    W16((uint)(param_1 + 0x16), (ushort)0x64);
                    goto LAB_8004035c;
                }
                if (0 < S32(0x80093E04))
                {
                    W16((uint)(param_1 + 0x1C), (ushort)4);
                    FUN_80056670(0x7C, 0x7F, 0x1600);
                    FUN_80056670(0x96, 0xFF, 0x1800);
                }
                iVar7 = 0x20;
            }
            else
            {
                if (sVar2 == 3)
                {
                    uVar3 = (ushort)((S16((uint)(param_1 + 0x16))) - 1);
                    W16((uint)(param_1 + 0x16), uVar3);
                    if (-1 < ((int)(((uint)uVar3) << 0x10)))
                    {
                        goto LAB_8004035c;
                    }
                    W16((uint)(param_1 + 0x1C), (ushort)4);
                    // C: goto LAB_800402d0 (os dois sons seguem e saem em LAB_8004035c)
                    FUN_80056670(0x7C, 0x7F, 0x1600);
                    FUN_80056670(0x96, 0xFF, 0x1800);
                    goto LAB_8004035c;
                }
                if (sVar2 != 4)
                {
                    goto LAB_8004035c;
                }
                if (S32(0x80094674) == 0)
                {
                    W16((uint)(param_1 + 0x1C), (ushort)0);
                    W16(psVar6, (ushort)0x32);
                    if (1 < iVar4)
                    {
                        W8(0x80093DD9, (byte)1);
                    }
                }
                if (uVar8 == 0u)
                {
                    goto LAB_8004035c;
                }
                iVar7 = S32(0x80094674) - 1;
                if (S32(0x80094674) < 1)
                {
                    goto LAB_8004035c;
                }
            }
            W32(0x80094674, iVar7);
        }
    LAB_8004035c:
        if (((uVar8 == (uint)((int)S8(0x80093DE0))) && (S32(0x80094674) == 0)) && (0 < S32(0x80093E04)))
        {
            W32(0x800B4348, U32((uint)(param_1 + 0xC)));
            W32(0x8009479C, 0u);
            W32(0x80093E04, S32(0x80093E04) + 1);
            W32(0x800B443C, U32(0x800B4348));
        }
        return;
    }
}
