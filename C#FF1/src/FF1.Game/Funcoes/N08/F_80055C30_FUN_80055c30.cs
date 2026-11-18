// PS1 0x80055C30  FUN_80055c30
// Traduzido de: referencia/GAME/80055C30_FUN_80055c30.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80055C30)]
    public static void FUN_80055c30(int param_1)
    {
        using var quadro = new Quadro(16);   // FUN_8001b9f4 e FUN_800234e8 escrevem os três componentes do vetor.
        short sVar1;
        ushort uVar2;
        int iVar3;
        uint uVar4;
        uint uVar5;
        int iVar6;
        uint puVar7;   // uint*
        short sVar8;
        int iVar9;
        int iVar10;
        uint uVar11;

        iVar3 = param_1 * 0xF4;
        puVar7 = Enderecos.g_chars + (uint)((param_1 * 0x3D) * 4);
        sVar8 = (short)(U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2)));
        uVar11 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4));
        W32(0x800B4340 + (uint)((param_1 * 0x3D) * 4), (U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4))) + (uint)(((int)((short)(U16(0x800802D0 + (uint)(((short)(U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2)))) * 2))))) * (S32(0x800B43F0 + (uint)iVar3))));
        iVar10 = (S32(0x800B43F0 + (uint)iVar3)) * 4;
        W32(0x800B4348 + (uint)((param_1 * 0x3D) * 4), (U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4))) - (uint)(((int)((short)(U16(0x800806D0 + (uint)(sVar8 * 2))))) * (S32(0x800B43F0 + (uint)iVar3))));
        uVar4 = rand();
        iVar9 = iVar10 + 0x1800;
        if ((uVar4 & 0xFu) == 0u)
        {
            iVar6 = S32(0x800B43F4 + (uint)iVar3);
            iVar9 = iVar10 + 0x1000;
        }
        else
        {
            iVar6 = S32(0x800B43F4 + (uint)iVar3);
        }
        FUN_80056840((uint)(iVar6 + -1), iVar9);
        FUN_80056840((uint)((S32(0x800B43F8 + (uint)iVar3)) + -1), iVar10 + 0x1400);
        FUN_80046884((int)(0x800B4340 + (uint)((param_1 * 0x3D) * 4)), quadro.Endereco, quadro.Endereco + 0x4);
        uVar5 = (uint)(FUN_80042820((S32(quadro.Endereco) * (0x60 - ((S32(0x800B43F0 + (uint)iVar3)) >> 1))) / 0xB0, 0x3C));
        FUN_800568c8((uint)((S32(0x800B43F4 + (uint)iVar3)) + -1), (int)uVar5, S32(quadro.Endereco + 0x4));
        uVar5 = (uint)(FUN_80042820((S32(quadro.Endereco) * ((S32(0x800B43F0 + (uint)iVar3)) + -0x40)) / 0x30, 0));
        FUN_800568c8((uint)((S32(0x800B43F8 + (uint)iVar3)) + -1), (int)uVar5, S32(quadro.Endereco + 0x4));
        if (S16(0x800B4370 + (uint)((param_1 * 0x7A) * 2)) == -1)
        {
            FUN_800567f8((uint)((S32(0x800B43F4 + (uint)iVar3)) + -1));
            FUN_800567f8((uint)((S32(0x800B43F8 + (uint)iVar3)) + -1));
            if ((S32(0x800B43FC + (uint)iVar3)) != 0)
            {
                FUN_800567f8((uint)((S32(0x800B43FC + (uint)iVar3)) + -1));
            }
            FUN_80056670(0x13, 0xFF, 0x1800);
            uVar2 = U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2));
            FUN_80031c50(0x37Du, U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)), U32(0x800B4344 + (uint)((param_1 * 0x3D) * 4)), U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4)));
            iVar3 = (int)rand();
            iVar10 = (int)(U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)));
            iVar9 = (int)rand();
            FUN_80031c50(0x37Du, (uint)((iVar10 + (iVar3 * 0x100)) + -0x40000), U32(0x800B4344 + (uint)((param_1 * 0x3D) * 4)), ((U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4))) + (uint)(iVar9 * 0x100)) + 0xFFFC0000u);
            iVar3 = (int)rand();
            iVar10 = (int)(U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)));
            iVar9 = (int)rand();
            FUN_80031c50(0x37Du, (uint)((iVar10 + (iVar3 * 0x100)) + -0x40000), U32(0x800B4344 + (uint)((param_1 * 0x3D) * 4)), ((U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4))) + (uint)(iVar9 * 0x100)) + 0xFFFC0000u);
            iVar9 = ((int)(((uint)uVar2) << 0x15)) >> 0x10;
            FUN_800168bc(0x244, (int)(U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4))), 0, (int)(U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4))), (ushort)iVar9);
            FUN_800167c4(0x214, (int)(U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4))), -0x500000, (int)(U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4))), (ushort)(iVar9 + 0x4000));
            FUN_80016748(0x208, (int)(U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4))), -0x500000, (int)(U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4))), (ushort)(iVar9 + 0x8000));
            FUN_80016748(0x213, (int)(U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4))), -0x500000, (int)(U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4))), (ushort)iVar9);
            iVar3 = 0;
            FUN_80016748(0x213, (int)(U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4))), -0x500000, (int)(U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4))), (ushort)(iVar9 + 0x8000));
            do
            {
                iVar3 = iVar3 + 1;
                uVar4 = rand();
                FUN_80031cd8((uVar4 & 3u) + 0x386u, U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)), U32(0x800B4344 + (uint)((param_1 * 0x3D) * 4)), U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4)));
            } while (iVar3 < 0x10);
            W32(0x800941A8, 0x10u);
            W32(0x80094190, 4u);
            W32(puVar7, 0u);
            W16(0x800B434C + (uint)((param_1 * 0x7A) * 2), (ushort)0xFFFF);
            return;
        }
        FUN_80049b78(param_1);
        sVar8 = S16((uint)(((unchecked((int)0x800B4340u)) + iVar3) + 2));
        sVar1 = S16((uint)(((unchecked((int)0x800B4348u)) + iVar3) + 2));
        iVar9 = S32(0x800942E0) * 0xF4;
        W32(0x800B43C0 + (uint)iVar3, S32(0x800942E0));
        iVar9 = FUN_8001614c((int)sVar8, (int)sVar1, (int)(S16((uint)(((unchecked((int)0x800B4340u)) + iVar9) + 2))), (int)(S16((uint)(((unchecked((int)0x800B4348u)) + iVar9) + 2))));
        iVar9 = (int)((uint)iVar9 + (((uint)(U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2)))) * 0xFFFFFFE0u));
        sVar8 = (short)iVar9;
        if ((U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) == 0x116u)
        {
            if (0 < (S32(0x800B43F0 + (uint)iVar3)))
            {
                W32(0x800B43F0 + (uint)iVar3, (S32(0x800B43F0 + (uint)iVar3)) + -4);
            }
            if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) != 0xFFFFFFFFu)
            {
                goto LAB_80056048;
            }
            uVar2 = U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2));
            W32(0x800B43F0 + (uint)iVar3, -(S32(0x800B43F0 + (uint)iVar3)));
            W16(0x800B4350 + (uint)((param_1 * 0x7A) * 2), uVar2 ^ 0x400);
            FUN_80019f00(puVar7, (int)uVar11, 0x115);
            FUN_800567f8((uint)((S32(0x800B43FC + (uint)iVar3)) + -1));
            W32(0x800B43FC + (uint)iVar3, 0u);
            FUN_80056670(0x8E, 0x9F, 0x1700);
            uVar11 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((((short)(U16(0x800B4370 + (uint)((param_1 * 0x7A) * 2)))) * 0x7A) * 2)))) * 4));
            uVar5 = 0x117u;
            puVar7 = Enderecos.g_chars + (uint)((((short)(U16(0x800B4370 + (uint)((param_1 * 0x7A) * 2)))) * 0x3D) * 4);
        }
        else
        {
            if ((U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) != 0x115u)
            {
                goto LAB_80056048;
            }
            iVar10 = S32(0x800B43F0 + (uint)iVar3);
            if (iVar10 < 0)
            {
                iVar6 = iVar10 + 4;
                goto LAB_80055f30;
            }
            else
            {
                iVar6 = iVar10 + 1;
                if (iVar10 < 0x60)
                {
                    goto LAB_80055f30;
                }
            }
            goto LAB_80055f34;
        LAB_80055f30:
            W32(0x800B43F0 + (uint)iVar3, iVar6);
        LAB_80055f34:
            if ((((uint)iVar9 + 0x4000u) & 0xFFFFu) < 0x8001u)
            {
                iVar3 = (iVar9 * 0x10000) >> 0x10;
                if (iVar3 < -0x100)
                {
                    sVar8 = (short)-0x100;
                }
                else if (0x100 < iVar3)
                {
                    sVar8 = (short)0x100;
                }
                W16(0x800B4350 + (uint)((param_1 * 0x7A) * 2), ((U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2))) + (sVar8 >> 5)) & 0x7FF);
            }
            else
            {
                FUN_80019f00(puVar7, (int)uVar11, 0x116);
                uVar4 = rand();
                FUN_80056670(0xE6, 0x5F, (int)((uVar4 & 0xFFu) + 0x1580u));
                uVar4 = rand();
                FUN_80056670(0xE6, 0x7F, (int)((uVar4 & 0xFFu) | 0x1700u));
                FUN_80019f00(Enderecos.g_chars + (uint)((((short)(U16(0x800B4370 + (uint)((param_1 * 0x7A) * 2)))) * 0x3D) * 4), (int)(U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((((short)(U16(0x800B4370 + (uint)((param_1 * 0x7A) * 2)))) * 0x7A) * 2)))) * 4))), 0x118);
            }
            if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) != 0xFFFFFFFFu)
            {
                goto LAB_80056048;
            }
            uVar5 = 0x115u;
        }
        FUN_80019f00(puVar7, (int)uVar11, (int)uVar5);
    LAB_80056048:
        FUN_8001b9f4(param_1, 1, quadro.Endereco);
        W32(quadro.Endereco + 0x4, S32(quadro.Endereco + 0x8));
        W32(quadro.Endereco + 0xC, S32(quadro.Endereco + 0x8));
        W32(quadro.Endereco + 0x8, S32(quadro.Endereco));
        FUN_8001a4d0((int)(Enderecos.g_chars + (uint)((((short)(U16(0x800B4370 + (uint)((param_1 * 0x7A) * 2)))) * 0x3D) * 4)), quadro.Endereco, quadro.Endereco + 0x4);
        if ((S32(quadro.Endereco) == S32(quadro.Endereco + 0x8)) && (S32(quadro.Endereco + 0x4) == S32(quadro.Endereco + 0xC)))
        {
            W32(0x800B4340 + (uint)((((short)(U16(0x800B4370 + (uint)((param_1 * 0x7A) * 2)))) * 0x3D) * 4), S32(quadro.Endereco));
            W32(0x800B4344 + (uint)((((short)(U16(0x800B4370 + (uint)((param_1 * 0x7A) * 2)))) * 0x3D) * 4), 0x680000u);
            W32(0x800B4348 + (uint)((((short)(U16(0x800B4370 + (uint)((param_1 * 0x7A) * 2)))) * 0x3D) * 4), S32(quadro.Endereco + 0x4));
        }
        else
        {
            FUN_80019f00(Enderecos.g_chars + (uint)((((short)(U16(0x800B4370 + (uint)((param_1 * 0x7A) * 2)))) * 0x3D) * 4), (int)(U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((((short)(U16(0x800B4370 + (uint)((param_1 * 0x7A) * 2)))) * 0x7A) * 2)))) * 4))), 0x119);
            W16(0x800B4370 + (uint)((((short)(U16(0x800B4370 + (uint)((param_1 * 0x7A) * 2)))) * 0x7A) * 2), (ushort)0xFFFF);
            W16(0x800B4370 + (uint)((param_1 * 0x7A) * 2), (ushort)0xFFFF);
        }
        if ((U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) == 0x116u)
        {
            W16(0x800B4350 + (uint)((((short)(U16(0x800B4370 + (uint)((param_1 * 0x7A) * 2)))) * 0x7A) * 2), (U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2))) ^ 0x400);
            W32(quadro.Endereco + 0x4, 0x400000u);
            W32(quadro.Endereco, 0u);
            W32(quadro.Endereco + 0x8, -0x880000);
            FUN_800234e8(0u, 0x800BA214 + (uint)(param_1 * 0x1F8), quadro.Endereco);
            FUN_80031b20(0x367, S32(quadro.Endereco), S32(quadro.Endereco + 0x4), S32(quadro.Endereco + 0x8), (short)0, (ushort)0, (ushort)0);
        }
        else if ((U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) == 0x115u)
        {
            W16(0x800B4350 + (uint)((((short)(U16(0x800B4370 + (uint)((param_1 * 0x7A) * 2)))) * 0x7A) * 2), U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2)));
            W32(quadro.Endereco + 0x4, 0x100000u);
            W32(quadro.Endereco, 0u);
            W32(quadro.Endereco + 0x8, 0x1000000);
            FUN_800234e8(0u, 0x800BA214 + (uint)(param_1 * 0x1F8), quadro.Endereco);
            FUN_80055964(param_1, S32(quadro.Endereco), S32(quadro.Endereco + 0x8));
            iVar3 = FUN_80055b68(S32(quadro.Endereco), S32(quadro.Endereco + 0x8));
            if (iVar3 != -1)
            {
                FUN_80019f00(Enderecos.g_chars + (uint)((((short)(U16(0x800B4370 + (uint)((param_1 * 0x7A) * 2)))) * 0x3D) * 4), (int)(U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((((short)(U16(0x800B4370 + (uint)((param_1 * 0x7A) * 2)))) * 0x7A) * 2)))) * 4))), 0x119);
                W16(0x800B4370 + (uint)((((short)(U16(0x800B4370 + (uint)((param_1 * 0x7A) * 2)))) * 0x7A) * 2), (ushort)0xFFFF);
                W16(0x800B4370 + (uint)((param_1 * 0x7A) * 2), (ushort)0xFFFF);
            }
        }
        return;
    }
}
