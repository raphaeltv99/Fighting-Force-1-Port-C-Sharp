// PS1 0x80028704  FUN_80028704
// Traduzido de: referencia/GAME/80028704_FUN_80028704.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80028704)]
    public static void FUN_80028704()
    {
        using var quadro = new Quadro(24);   // moldura original (addiu sp,sp,-24)
        int iVar1;

        iVar1 = FUN_800473b0(0x12000000) ? 1 : 0;   // o C guarda o bool do callee em int
        if (iVar1 != 0)
        {
            iVar1 = FUN_8004732c(-0x6000000) ? 1 : 0;
            if (iVar1 != 0)
            {
                W16(0x8009419C, 0x4000 - ((short)((S32(0x80094008) + -0x16800000) >> 0xD)));
                goto LAB_800287a4;
            }
            iVar1 = FUN_800472a8(0) ? 1 : 0;
            if (iVar1 != 0)
            {
                W16(0x8009419C, ((short)((S32(0x80094008) + -0x16800000) >> 0xD)) + 0xC000);
                goto LAB_800287a4;
            }
        }
        W16(0x8009419C, (ushort)((-0x3000000 - S32(0x80094004)) >> 0xD));
    LAB_800287a4:
        FUN_800476e8();
        if (0x3000000 < S32(0x80094660))
        {
            W32(0x80094668, S32(0x80094668) - (((int)((short)(U16(0x800802D0 + (((uint)(((int)(((uint)U16(0x8009419C)) << 0x10)) >> 0x15) + 0x200u) & 0x7FFu) * 2)))) * ((S32(0x80094660) + -0x3000000) >> 0xF)));
            W32(0x80094660, 0x3000000u);
        }
        // O asm soma 0x0C7FFFFF (lui 0xc7f; ori 0xffff) e faz sltu 0x0AEFFFFE < soma (80028838):
        // 0x200 quando soma <= 0x0AEFFFFE, o mesmo que soma < 0x0AEFFFFF (como no .c).
        if ((U32(0x80094668) + 0x0C7FFFFFu) < 0x0AEFFFFFu)
        {
            W32(0x80094198, 0x200u);
        }
        else
        {
            W32(0x80094198, 0u);
        }
        FUN_800474b8();
        return;
    }
}
