// PS1 0x8004E7E8  FUN_8004e7e8
// Traduzido de: referencia/GAME/8004E7E8_FUN_8004e7e8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004E7E8)]
    public static void FUN_8004e7e8(int param_1)
    {
        using var quadro = new Quadro(96);
        short sVar1;
        int iVar2;
        uint uVar3;
        int iVar4;
        uint uVar5;

        iVar2 = param_1 * 0xF4;
        uVar5 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4));
        if (((U32(0x800B4334 + (uint)((param_1 * 0x3D) * 4))) & 0x2000u) != 0u)
        {
            if (((U32(0x800B4400 + (uint)((param_1 * 0x3D) * 4))) & 2u) == 0u)
            {
                W32(quadro.Endereco, S32(0x800923B4));
                W32(quadro.Endereco + 0x4, S32(0x800923B8));
                W32(quadro.Endereco + 0x8, S32(0x800923BC));
                W32(quadro.Endereco + 0xC, S32(0x800923C0));
                W32(quadro.Endereco + 0x10, S32(0x800923C4));
                W32(quadro.Endereco + 0x14, S32(0x800923C8));
                W32(quadro.Endereco + 0x18, S32(0x800923CC));
                W32(quadro.Endereco + 0x1C, S32(0x800923D0));
                iVar4 = (param_1 * 0x1F8) + -0x7FF45DAC;
                FUN_800234e8((uint)param_1, (uint)iVar4, quadro.Endereco);
                FUN_800234e8((uint)param_1, (uint)iVar4, quadro.Endereco + 0x10);
                FUN_8004150c((ushort)0x6C, S32(quadro.Endereco + 0x10), S32(quadro.Endereco + 0x14), S32(quadro.Endereco + 0x18), S32(quadro.Endereco), S32(quadro.Endereco + 0x4), S32(quadro.Endereco + 0x8), 0x1000080u, 0xC0C0C0u);
            }
            FUN_80056670(0x18, 0x80, 0x1800);
            iVar4 = FUN_8004e6ac(param_1) ? 1 : 0;
            W32(0x800B43C4 + (uint)iVar2, (S32(0x800B43C4 + (uint)iVar2)) + iVar4);
        }
        if (((U32(0x800B4334 + (uint)((param_1 * 0x3D) * 4))) & 0x4000u) != 0u)
        {
            if (((U32(0x800B4400 + (uint)((param_1 * 0x3D) * 4))) & 2u) == 0u)
            {
                W32(quadro.Endereco + 0x20, S32(0x800923D4));
                W32(quadro.Endereco + 0x24, S32(0x800923D8));
                W32(quadro.Endereco + 0x28, S32(0x800923DC));
                W32(quadro.Endereco + 0x2C, S32(0x800923E0));
                W32(quadro.Endereco + 0x30, S32(0x800923E4));
                W32(quadro.Endereco + 0x34, S32(0x800923E8));
                W32(quadro.Endereco + 0x38, S32(0x800923EC));
                W32(quadro.Endereco + 0x3C, S32(0x800923F0));
                iVar4 = (param_1 * 0x1F8) + -0x7FF45DAC;
                FUN_800234e8((uint)param_1, (uint)iVar4, quadro.Endereco + 0x20);
                FUN_800234e8((uint)param_1, (uint)iVar4, quadro.Endereco + 0x30);
                FUN_8004150c((ushort)0x6A, S32(quadro.Endereco + 0x30), S32(quadro.Endereco + 0x34), S32(quadro.Endereco + 0x38), S32(quadro.Endereco + 0x20), S32(quadro.Endereco + 0x24), S32(quadro.Endereco + 0x28), 0x1000080u, 0xC0C0C0u);
            }
            FUN_80056670(0x18, 0x80, 0x1800);
            iVar4 = FUN_8004e6ac(param_1) ? 1 : 0;
            W32(0x800B43C4 + (uint)iVar2, (S32(0x800B43C4 + (uint)iVar2)) + iVar4);
        }
        if (((U32(0x800B4334 + (uint)((param_1 * 0x3D) * 4))) & 0x8000u) != 0u)
        {
            if (((U32(0x800B4400 + (uint)((param_1 * 0x3D) * 4))) & 2u) == 0u)
            {
                W32(quadro.Endereco + 0x40, S32(0x800923F4));
                W32(quadro.Endereco + 0x44, S32(0x800923F8));
                W32(quadro.Endereco + 0x48, S32(0x800923FC));
                W32(quadro.Endereco + 0x4C, S32(0x80092400));
                W32(quadro.Endereco + 0x50, S32(0x80092404));
                W32(quadro.Endereco + 0x54, S32(0x80092408));
                W32(quadro.Endereco + 0x58, S32(0x8009240C));
                W32(quadro.Endereco + 0x5C, S32(0x80092410));
                iVar4 = (param_1 * 0x1F8) + -0x7FF45DAC;
                FUN_800234e8((uint)param_1, (uint)iVar4, quadro.Endereco + 0x40);
                FUN_800234e8((uint)param_1, (uint)iVar4, quadro.Endereco + 0x50);
                FUN_8004150c((ushort)0x6B, S32(quadro.Endereco + 0x50), S32(quadro.Endereco + 0x54), S32(quadro.Endereco + 0x58), S32(quadro.Endereco + 0x40), S32(quadro.Endereco + 0x44), S32(quadro.Endereco + 0x48), 0x1000080u, 0xC0C0C0u);
            }
            FUN_80056670(0x18, 0x80, 0x1800);
            iVar4 = FUN_8004e6ac(param_1) ? 1 : 0;
            W32(0x800B43C4 + (uint)iVar2, (S32(0x800B43C4 + (uint)iVar2)) + iVar4);
        }
        if ((S32(0x800B43C4 + (uint)iVar2)) < 6)
        {
            if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) != 0xFFFFFFFFu)
            {
                return;
            }
            rand();
            if (S32(0x800B43BC + (uint)iVar2) == 1)
            {
                iVar2 = S32(0x800B43C0 + (uint)iVar2);
                if (iVar2 != -1)
                {
                    sVar1 = (short)FUN_800483bc(param_1, (int)U32(0x800B4340 + (uint)(iVar2 * 0x3D * 4)), (int)U32(0x800B4348 + (uint)(iVar2 * 0x3D * 4)));
                    if ((ushort)(sVar1 + 0x7FFu) < 0xFFF)
                    {
                        uVar3 = 0x10Fu;
                        goto LAB_8004ec20;
                    }
                }
            }
        }
        else
        {
            W32(0x800B43C4 + (uint)iVar2, 0u);
        }
        uVar3 = 0x110u;
    LAB_8004ec20:
        FUN_8004c4d8((int)(Enderecos.g_chars + (uint)(param_1 * 0x3D * 4)), (int)uVar5, (int)uVar3);
        return;
    }
}
