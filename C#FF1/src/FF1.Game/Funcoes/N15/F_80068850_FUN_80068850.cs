// PS1 0x80068850  FUN_80068850
// Traduzido de: referencia/GAME/80068850_FUN_80068850.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Aviso do Ghidra: Globals starting with '_' overlap smaller symbols at the same address
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80068850)]
    public static uint FUN_80068850()
    {
        using var quadro = new Quadro(320);   // moldura MIPS; auStack_128 = sp+0x18
        int iVar1;
        int iVar2;
        int iVar3;
        uint uVar4;
        uint uVar5;
        int iVar6;
        uint puVar7;   // byte*
        int iVar8;
        int iVar9;
        int iVar10;

        iVar1 = (int)FUN_80068180();
        if (iVar1 == 0)
        {
            iVar1 = FUN_8006bffc(0u, 0x116000u, 0x126000u);
            iVar2 = FUN_8006b1c8((byte)0, 0x80093C04u) ? 1 : 0;
            if (iVar2 != 0)
            {
                W32(0x80093CA0, S32(0x80093CA0) + 1);
            }
            if (S32(0x80093CA0) != 0)
            {
                iVar1 = (int)FUN_80068180();
                if (iVar1 != 0)
                {
                    return 2u;
                }
                iVar1 = FUN_8006b1c8((byte)0, 0x80093C04u) ? 1 : 0;
                if (iVar1 != 0)
                {
                    iVar1 = FUN_80068520((uint)S32(0x80092490), 1, 1);
                    if (iVar1 != 0)
                    {
                        return 2u;
                    }
                    iVar1 = (int)FUN_80068180();
                    if (iVar1 != 0)
                    {
                        return 2u;
                    }
                }
                if (S32(0x80093D3C) == 1)
                {
                    FUN_80067c84();
                }
                else
                {
                    FUN_80067c84();
                    W8(0x000E2F40, U8(Enderecos.g_level));
                    W8(0x000E2F41, U8(0x800940B0));
                    W8(0x000E2F42, U8(0x800B434C));
                    W8(0x000E2F43, U8(0x800B4440));
                    W16(0x000E2F44, U16(0x800B435A));
                    W16(0x000E2F46, U16(0x800B444E));
                    W32(0x000E2F48, S32(0x80094030));
                    W32(0x000E2F4C, S32(0x80094034));
                    W32(0x000E2F50, S32(0x800941B0));
                    W32(0x000E2F54, S32(0x800941B4));
                    W32(0x000E2F58, S32(0x80093D50));
                    W8(0x000E2F5C, U8(0x80093DE0));
                }
                uVar4 = FUN_8006b22c((byte)0, 0x80093C04u, 0x80093C1Cu, 0xE2D40u);
                if (uVar4 != 1u)
                {
                    return uVar4;
                }
                memset(0xE0D40u, 0xFF, 0x2000);
                uVar4 = FUN_8006b77c((byte)0, 0x80093C04u, 0xE0D40u);
                if (uVar4 != 1u)
                {
                    return uVar4;
                }
                iVar1 = memcmp(0xE2F40u, 0xE0F40u, 0xA4);
                return (uint)(iVar1 == 0 ? 1 : 0);
            }
            iVar2 = FUN_80068520((uint)S32(0x80092488), 1, 1);
            if (iVar2 != 0)
            {
                return 2u;
            }
            iVar2 = (int)FUN_80068180();
            iVar10 = 0;
            if (iVar2 == 0)
            {
                iVar2 = 0;
                W32(Enderecos.front_guidance_idx, 0xEu);
                do
                {
                    test_cards();
                    iVar3 = FUN_8006bd9c(0x80093C00u) ? 1 : 0;
                    if (iVar3 == 0)
                    {
                    LAB_80068d08:
                        FUN_800680cc();
                        return 2u;
                    }
                    uVar4 = FUN_80068114(0);
                    if (U32(0x800940B0) == 2u)
                    {
                        uVar5 = FUN_80068114(1);
                        uVar4 = uVar4 | uVar5;
                    }
                    FUN_80067e20();
                    FUN_80061800((uint)S32(0x8009248C), quadro.Endereco + 0x18);
                    FUN_800619e8(0x46);
                    iVar9 = (S32(0x80094330) * 0xC) + 0x50;
                    iVar8 = (iVar2 * 0x40) + 0x116000;
                    iVar3 = 0;
                    do
                    {
                        if (iVar1 <= (iVar3 + iVar2))
                        {
                            break;
                        }
                        puVar7 = 0x80093BF0u;
                        if (iVar10 == iVar3)
                        {
                            puVar7 = 0x80093BE4u;
                        }
                        W8((uint)(iVar8 + 0x17), (byte)0);
                        sprintf(quadro.Endereco + 0x18, 0x80093C18u, (uint)((iVar3 + iVar2) + 1));
                        iVar6 = FUN_8005efb8(quadro.Endereco + 0x18);
                        FUN_80062c0c(quadro.Endereco + 0x18, 0x32 - iVar6, (uint)iVar9, puVar7);
                        FUN_80062c0c((uint)iVar8, 0x28, (uint)iVar9, puVar7);
                        iVar8 = iVar8 + 0x40;
                        iVar3 = iVar3 + 1;
                        iVar9 = iVar9 + 0xA;
                    } while (iVar3 < 0xA);
                    FUN_80067358();
                    if ((uVar4 & 0x40u) != 0u)
                    {
                        if ((iVar10 < 9) && ((iVar2 + iVar10) < (iVar1 + -1)))
                        {
                            iVar10 = iVar10 + 1;
                            FUN_8004f468();
                        }
                        else if ((iVar10 == 9) && ((iVar2 + 9) < (iVar1 + -1)))
                        {
                            iVar2 = iVar2 + 1;
                            FUN_8004f468();
                        }
                    }
                    if ((uVar4 & 0x10u) != 0u)
                    {
                        if (iVar10 < 1)
                        {
                            if ((iVar10 == 0) && (0 < iVar2))
                            {
                                iVar2 = iVar2 + -1;
                                FUN_8004f468();
                            }
                        }
                        else
                        {
                            iVar10 = iVar10 + -1;
                            FUN_8004f468();
                        }
                    }
                    if ((uVar4 & 0x1000u) != 0u)
                    {
                        FUN_8004f490();
                        FUN_800680cc();
                        return 2u;
                    }
                } while ((uVar4 & 0x4000u) == 0u);
                FUN_8004f490();
                iVar1 = FUN_80068520((uint)S32(0x80092460), 1, 1);
                if (iVar1 != 0)
                {
                    return 2u;
                }
                FUN_800680cc();
                iVar1 = (int)FUN_80068180();
                if (iVar1 == 0)
                {
                    FUN_8006b710((byte)0, (uint)(((iVar2 + iVar10) * 0x28) + 0x126000));
                }
            }
        }
        return 2u;
    }
}
