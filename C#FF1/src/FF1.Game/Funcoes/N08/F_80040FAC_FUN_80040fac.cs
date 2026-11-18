// PS1 0x80040FAC  FUN_80040fac
// Traduzido de: referencia/GAME/80040FAC_FUN_80040fac.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80040FAC)]
    public static void FUN_80040fac(int param_1)
    {
        using var quadro = new Quadro(64); // FUN_800234e8 transforma x/y/z dos quatro vetores contíguos.
        int iVar1;

        if (((U32(0x800B4334 + (uint)((param_1 * 0x3D) * 4))) & 0x800u) != 0u)
        {
            iVar1 = (int)(FUN_80031c50(0x25Cu, U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)), 0u, U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4))));
            W16((uint)(iVar1 + 0x1C), (short)param_1);
            FUN_80056670(0x13, 0x80, 0x1800);
            W32(0x800941A8, 0x10u);
            damage_enemies((int)(U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4))), (int)(U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4))), (uint)iVar1);
        }
        if (((U32(0x800B4334 + (uint)((param_1 * 0x3D) * 4))) & 0x2000u) != 0u)
        {
            W32(0x800B4400 + (uint)((param_1 * 0x3D) * 4), (U32(0x800B4400 + (uint)((param_1 * 0x3D) * 4))) | 1u);
        }
        if (((U32(0x800B4334 + (uint)((param_1 * 0x3D) * 4))) & 0x4000u) != 0u)
        {
            W32(quadro.Endereco, S32(0x80091BAC));
            W32(quadro.Endereco + 0x4, S32(0x80091BB0));
            W32(quadro.Endereco + 0x8, S32(0x80091BB4));
            W32(quadro.Endereco + 0xC, S32(0x80091BB8));
            W32(quadro.Endereco + 0x1C, S32(0x80091BC8));
            W32(quadro.Endereco + 0x20, S32(0x80091BCC));
            W32(quadro.Endereco + 0x24, S32(0x80091BD0));
            W32(quadro.Endereco + 0x28, S32(0x80091BD4));
            W32(quadro.Endereco + 0x2C, S32(0x80091BD8));
            W32(quadro.Endereco + 0x3C, S32(0x80091BE8));
            if (((U32(0x800B4400 + (uint)((param_1 * 0x3D) * 4))) & 2u) == 0u)
            {
                W32(quadro.Endereco + 0x10, S32(0x80091BBC) + S32(0x80091BAC));
                W32(quadro.Endereco + 0x14, S32(0x80091BC0) + S32(0x80091BB0));
                W32(quadro.Endereco + 0x18, S32(0x80091BC4) + S32(0x80091BB4));
                W32(quadro.Endereco + 0x30, S32(0x80091BDC) + S32(0x80091BCC));
                W32(quadro.Endereco + 0x34, S32(0x80091BE0) + S32(0x80091BD0));
                W32(quadro.Endereco + 0x38, S32(0x80091BE4) + S32(0x80091BD4));
                iVar1 = (param_1 * 0x1F8) + -0x7FF45D8C;
                FUN_800234e8((uint)param_1, (uint)iVar1, quadro.Endereco);
                FUN_800234e8((uint)param_1, (uint)iVar1, quadro.Endereco + 0x10);
                FUN_800234e8((uint)param_1, (uint)iVar1, quadro.Endereco + 0x20);
                FUN_800234e8((uint)param_1, (uint)iVar1, quadro.Endereco + 0x30);
                FUN_8004141c(0x36D, S32(quadro.Endereco), S32(quadro.Endereco + 0x4), S32(quadro.Endereco + 0x8), (uint)(S32(quadro.Endereco + 0x10) - S32(quadro.Endereco)), (uint)(S32(quadro.Endereco + 0x14) - S32(quadro.Endereco + 0x4)), (uint)(S32(quadro.Endereco + 0x18) - S32(quadro.Endereco + 0x8)));
                FUN_8004141c(0x36D, S32(quadro.Endereco + 0x20), S32(quadro.Endereco + 0x24), S32(quadro.Endereco + 0x28), (uint)(S32(quadro.Endereco + 0x30) - S32(quadro.Endereco + 0x20)), (uint)(S32(quadro.Endereco + 0x34) - S32(quadro.Endereco + 0x24)), (uint)(S32(quadro.Endereco + 0x38) - S32(quadro.Endereco + 0x28)));
            }
        }
        return;
    }
}
