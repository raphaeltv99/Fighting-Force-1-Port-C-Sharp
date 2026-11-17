// PS1 0x8003AED8  FUN_8003aed8
// Traduzido de: referencia/GAME/8003AED8_FUN_8003aed8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003AED8)]
    public static void FUN_8003aed8(int param_1)
    {
        int iVar1;
        uint uVar2;
        int iVar3;

        W32(0x8009403C, 6u);
        if (S32(0x80093DD0) < 0x1F4)
        {
            W32(0x800B89F0, 0x1BCu);
        }
        else
        {
            W32(0x800B89F0, 0x1BEu);
        }
        // MIPS 0x8003AF48: sltiu v0,v0,129 (DAT-0x1F5 sem sinal)
        if ((U32(0x80093DD0) - 0x1F5u) < 0x81u)
        {
            W32(0x800B8A1C, ((S32(0x80093DD0) - 0x1F4) * 0x2000) + S32(0x800B8A1C));
            if (0x2F00000 < S32(0x800B8A1C))
            {
                W32(0x800B8A1C, 0x2F00000u);
            }
            W16(0x800B8A28, U16(0x800B8A28) + ((short)((S32(0x80093DD0) - 0x1F4) >> 1)));
        }
        iVar1 = S32(0x800B8A1C);
        if ((S32(0x80093DD0) & 1) == 0)
        {
            FUN_80016654(0x23F, -0x500000, -0xC00000, -0x5800000);
            FUN_80016654(0x23F, 0xB80000, -0xC00000, -0x4A80000);
            FUN_80016654(0x23F, -0x500000, -0xC00000, -0x3900000);
            FUN_80016654(0x23F, 0x380000, -0xC00000, -0x2600000);
        }
        if ((S32(0x80093DD0) & 0x1F) == 0)
        {
            FUN_80016654(0x240, -0x500000, -0xC00000, -0x5800000);
            FUN_80016654(0x240, 0xB80000, -0xC00000, -0x4A80000);
            FUN_80016654(0x240, -0x500000, -0xC00000, -0x3900000);
            FUN_80016654(0x240, 0x380000, -0xC00000, -0x2600000);
        }
        // MIPS 0x8003B080: sltiu v0,v0,294 (DAT-0xC9 sem sinal)
        if ((U32(0x80093DD0) - 0xC9u) < 0x126u)
        {
            uVar2 = rand();
            FUN_80016654(0x23F, (((short)(U16(0x800802D0 + (uVar2 & 0x7FFu) * 2))) * 0x200) + S32(0x800B8A18), iVar1 + -0x5800000, S32(0x800B8A20) + (((short)(U16(0x800806D0 + (uVar2 & 0x7FFu) * 2))) * -0x200));
        }
        // MIPS 0x8003B0F4: sltiu v0,v0,134 (DAT-0x1F0 sem sinal)
        if ((U32(0x80093DD0) - 0x1F0u) < 0x86u)
        {
            iVar3 = 0;
            do
            {
                iVar3 = iVar3 + 1;
                uVar2 = rand();
                FUN_80016654(0x23F, (((short)(U16(0x800802D0 + (uVar2 & 0x7FFu) * 2))) * 0x200) + S32(0x800B8A18), iVar1 + -0x5800000, S32(0x800B8A20) + (((short)(U16(0x800806D0 + (uVar2 & 0x7FFu) * 2))) * -0x200));
            } while (iVar3 < 2);
            iVar3 = 0;
            do
            {
                iVar3 = iVar3 + 1;
                uVar2 = rand();
                FUN_80016654(0x240, (((short)(U16(0x800802D0 + (uVar2 & 0x7FFu) * 2))) * 0x200) + S32(0x800B8A18), iVar1 + -0x5800000, S32(0x800B8A20) + (((short)(U16(0x800806D0 + (uVar2 & 0x7FFu) * 2))) * -0x200));
            } while (iVar3 < 1);
        }
        W32(0x800B8A14, 0x1BFu);
        if (0x277 < S32(0x80093DD0))
        {
            W32(0x800B8A14, 0x37u);
        }
        if (S32(0x80093DD0) == 0x1D6)
        {
            FUN_80056670(0x13, 0xC0, 0x1800);
            FUN_80031c50(0x37Du, 0x600000u, 0xFD200000u, 0x2B00000u);
        }
        if (S32(0x80093DD0) == 0x1DB)
        {
            FUN_80056670(0x13, 0xC0, 0x1800);
            FUN_80031c50(0x37Du, 0x600000u, 0xFCC00000u, 0x2B00000u);
        }
        if (S32(0x80093DD0) == 0x1E0)
        {
            FUN_80056670(0x13, 0xC0, 0x1800);
            FUN_80031c50(0x37Du, 0x600000u, 0xFC800000u, 0x2B00000u);
        }
        if (S32(0x80093DD0) == 0x1E5)
        {
            FUN_80056670(0x13, 0xC0, 0x1800);
            FUN_80031c50(0x37Du, 0x600000u, 0xFC400000u, 0x2B00000u);
        }
        if (S32(0x80093DD0) == 0x1EA)
        {
            FUN_80056670(0x13, 0xC0, 0x1800);
            FUN_80031c50(0x37Du, 0x600000u, 0xFC000000u, 0x2B00000u);
        }
        if (S32(0x80093DD0) == 0x1F4)
        {
            FUN_80056670(0x13, 0xFF, 0x1800);
            FUN_80031c50(0x37Du, 0x600000u, 0xFC800000u, 0x2B00000u);
            FUN_80031c50(0x25Bu, 0x600000u, 0xFC800000u, 0x2B00000u);
            W32(0x800941A8, 0x10u);
            W32(0x80094190, 0x10u);
            FUN_800168bc(0x1C0, 0x880000, -0x3C00000, 0x2880000, (ushort)0x2000);
            FUN_800168bc(0x1C0, 0x380000, -0x3C00000, 0x2D80000, (ushort)0xA000);
            FUN_800168bc(0x1C0, 0x900000, -0x3C00000, 0x2E00000, (ushort)0x6000);
            FUN_800168bc(0x1C0, 0x380000, -0x3C00000, 0x2800000, (ushort)0xE000);
            FUN_800168bc(0x1C0, 0x880000, -0x2E00000, 0x2880000, (ushort)0x2000);
            FUN_800168bc(0x1C0, 0x380000, -0x2E00000, 0x2D80000, (ushort)0xA000);
            FUN_800168bc(0x1C0, 0x900000, -0x2E00000, 0x2E00000, (ushort)0x6000);
            FUN_800168bc(0x1C0, 0x380000, -0x2E00000, 0x2800000, (ushort)0xE000);
        }
        if ((S32(0x80093DD0) == 0x258) || (S32(0x80093DD0) == 0x26C))
        {
            FUN_80056670(0x13, 0xC0, 0x1800);
            FUN_80031c50(0x37Cu, 0x2000000u, (uint)(iVar1 + -0x5000000), (uint)S32(0x800B8A20));
            FUN_80031c50(0x25Bu, 0x2000000u, (uint)(iVar1 + -0x5000000), (uint)S32(0x800B8A20));
            W32(0x800941A8, 8u);
            W32(0x80094190, 8u);
        }
        if (S32(0x80093DD0) == 0x276)
        {
            FUN_80056670(0x13, 0xFF, 0x1800);
            FUN_80031c50(0x37Bu, 0x2800000u, (uint)(iVar1 + -0x5000000), (uint)S32(0x800B8A20));
            FUN_80031c50(0x25Au, 0x2800000u, (uint)(iVar1 + -0x5000000), (uint)S32(0x800B8A20));
            param_1 = 0;
            do
            {
                param_1 = param_1 + 1;
                uVar2 = rand();
                FUN_80031cd8((uVar2 & 3u) + 0x382u, 0x2800000u, (uint)(iVar1 + -0x5000000), (uint)S32(0x800B8A20));
            } while (param_1 < 0x40);
            W32(0x800941A8, 0x10u);
            W32(0x80094190, 0x10u);
        }
        if (S32(0x80093DD0) < S32(0x800941C0))
        {
            W32(0x800B8A38, 0x356u);
            FUN_80047a40(param_1, -0x7FF475C8, 2);
            W32(0x800B8A5C, 0x35Au);
            FUN_80047a40(param_1, -0x7FF475A4, 3);
            W32(0x800B8A80, 0x35Au);
            FUN_80047a40(param_1, -0x7FF47580, 4);
            W32(0x800B8AA4, 0x357u);
            FUN_80047a40(param_1, -0x7FF4755C, 5);
        }
        return;
    }
}
