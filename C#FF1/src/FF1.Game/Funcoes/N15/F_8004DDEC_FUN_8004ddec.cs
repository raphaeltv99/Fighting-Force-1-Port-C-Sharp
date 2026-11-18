// PS1 0x8004DDEC  FUN_8004ddec
// Traduzido de: referencia/GAME/8004DDEC_FUN_8004ddec.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004DDEC)]
    public static void FUN_8004ddec(int param_1)
    {
        using var quadro = new Quadro(40);   // moldura MIPS; local_18 = sp+0x10, local_14 = sp+0x14
        int iVar1;
        int iVar2;

        iVar1 = (int)(U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4)));
        iVar2 = 0x10;
        if (((1u < ((uint)iVar1 - 0x101u)) && (1u < ((uint)iVar1 - 0xFEu))) &&
            (1u < ((uint)iVar1 - 0x10Au)) && (iVar1 != 0x1F))
        {
            iVar2 = -0x10;
            if (iVar1 == 3)
            {
                iVar2 = 0x10;
            }
        }
        iVar2 = iVar2 + S32(0x800944BC);
        iVar1 = iVar2;
        if (iVar2 < 0x40)
        {
            iVar1 = 0x40;
        }
        if (0xC0 < iVar2)
        {
            iVar1 = 0xC0;
        }
        W32(0x800944BC, iVar1);
        FUN_80046884((int)(0x800B4340 + (uint)(param_1 * 0xF4)), quadro.Endereco + 0x10, quadro.Endereco + 0x14);
        W32(quadro.Endereco + 0x10, S32(quadro.Endereco + 0x10) * S32(0x800944BC));
        FUN_800568c8((uint)S32(0x800944B8), S32(quadro.Endereco + 0x10) >> 8, (int)U32(quadro.Endereco + 0x14));
        FUN_80056840((uint)S32(0x800944B8), (iVar1 * 8) + 0x1400);
        FUN_80052944(param_1);
        return;
    }
}
