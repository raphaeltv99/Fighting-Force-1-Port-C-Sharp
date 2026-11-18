// PS1 0x8004D914  FUN_8004d914
// Traduzido de: referencia/GAME/8004D914_FUN_8004d914.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004D914)]
    public static void FUN_8004d914(int param_1)
    {
        using var quadro = new Quadro(64);
        int iVar1;
        uint uVar2;
        uint uVar3;

        iVar1 = param_1 * 0xF4;
        uVar3 = U32(0x800B4334 + (uint)((param_1 * 0x3D) * 4));
        if ((uVar3 & 0x1000u) != 0u)
        {
            if ((uVar3 & 0x800u) == 0u)
            {
                FUN_80056670(0xBB, 0xFF, 0x1800);
            }
            else
            {
                FUN_80032ee0(param_1);
            }
        }
        if ((uVar3 & 0xE000u) == 0u)
        {
            W32(0x800B43FC + (uint)iVar1, 0x590000u);
        }
        else
        {
            uVar2 = U32(0x800B4400 + (uint)((param_1 * 0x3D) * 4));
            W32(0x800B43FC + (uint)iVar1, 0xC90000u);
            if ((uVar2 & 2u) == 0u)
            {
                FUN_8004d64c(param_1, 0x28000, (int)quadro.Endereco);
                if ((uVar3 & 0x2000u) != 0u)
                {
                    FUN_8004141c(0x36C, S32(quadro.Endereco), S32(quadro.Endereco + 4), S32(quadro.Endereco + 8), U32(quadro.Endereco + 0x10), U32(quadro.Endereco + 0x14), U32(quadro.Endereco + 0x18));
                    FUN_8004141c(0x36C, S32(quadro.Endereco), S32(quadro.Endereco + 4), S32(quadro.Endereco + 8), U32(quadro.Endereco + 0x10) << 1, U32(quadro.Endereco + 0x14), U32(quadro.Endereco + 0x18) << 1);
                }
                if ((uVar3 & 0x4000u) != 0u)
                {
                    FUN_8004141c(0x36C, S32(quadro.Endereco + 0x20), S32(quadro.Endereco + 0x24), S32(quadro.Endereco + 0x28), U32(quadro.Endereco + 0x30), U32(quadro.Endereco + 0x34), U32(quadro.Endereco + 0x38));
                    FUN_8004141c(0x36C, S32(quadro.Endereco + 0x20), S32(quadro.Endereco + 0x24), S32(quadro.Endereco + 0x28), U32(quadro.Endereco + 0x30) << 1, U32(quadro.Endereco + 0x34), U32(quadro.Endereco + 0x38) << 1);
                }
                if ((uVar3 & 0x8000u) != 0u)
                {
                    FUN_8004d64c(param_1, 0x18000, (int)quadro.Endereco);
                    FUN_8004141c(0x36D, S32(quadro.Endereco), S32(quadro.Endereco + 4), S32(quadro.Endereco + 8), U32(quadro.Endereco + 0x10), U32(quadro.Endereco + 0x14), U32(quadro.Endereco + 0x18));
                    FUN_8004141c(0x36D, S32(quadro.Endereco + 0x20), S32(quadro.Endereco + 0x24), S32(quadro.Endereco + 0x28), U32(quadro.Endereco + 0x30), U32(quadro.Endereco + 0x34), U32(quadro.Endereco + 0x38));
                }
            }
        }
        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
        {
            W32(0x800B43FC + (uint)iVar1, 0x90000u);
            FUN_80053558(param_1);
        }
        return;
    }
}
