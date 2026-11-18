// PS1 0x80068D68  FUN_80068d68
// Traduzido de: referencia/GAME/80068D68_FUN_80068d68.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Aviso do Ghidra: Globals starting with '_' overlap smaller symbols at the same address
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80068D68)]
    public static void FUN_80068d68()
    {
        // conferir-ignora: DAT_000e2f40 LAB_80068f8c — 0x000E2F40 é o buffer do memset; o rótulo foi expandido porque o goto C cruza o escopo do while em C#.
        using var quadro = new Quadro(552);   // moldura MIPS; auStack_218 = sp+0x10, auStack_118 = sp+0x110
        uint uVar1;
        uint uVar2;
        int iVar3;
        int iVar4;

        iVar3 = S32(0x80093D3C);
        if (S32(0x80093D3C) == 1)
        {
            strcpy(0x80094628u, (uint)S32(0x800924CC));
            W32(0x80093BA4, iVar3);
        }
        else
        {
            strcpy(0x80094628u, (uint)S32(0x80092458));
            W32(0x80093BA4, 0u);
            DrawSync(0);
            W32(0x80094844, U32(0x80093CFC));
            FUN_80056ccc(0xC5u);
            FUN_80061448(3, 0x116000u);
            FUN_80060394(0);
            FUN_800645e8();
            FUN_80011ccc(-0x100, -0x100, -0x100);
            iVar3 = FUN_80068520((uint)S32(0x80092494), 1, 0);
            if (iVar3 != 0)
            {
                return;
            }
        }
        W8(0x80093CF0, (byte)0xFF);
        if (S32(0x80093D3C) == 1)
        {
            memset(0xE2F40u, 0, 0xA4);
            W8(0x000E2F41, (byte)1);
            W16(0x000E2F44, 0x17C);
        }
        W32(Enderecos.front_guidance_idx, 0xFFFFFFFFu);
        do
        {
            while (true)
            {
                uVar1 = FUN_80068114(0);
                if (S32(0x800940B0) == 2)
                {
                    uVar2 = FUN_80068114(1);
                    uVar1 = uVar1 | uVar2;
                }
                test_cards();
                iVar3 = FUN_8006bd9c(0x80093C00u) ? 1 : 0;
                FUN_80067e20();
                if (iVar3 != 0)
                {
                    break;
                }
                FUN_80061800((uint)S32(0x80092498), quadro.Endereco + 0x10);
                FUN_800619e8(-1);
                W32(Enderecos.front_guidance_idx, 3u);
                FUN_80067358();
                if ((uVar1 & 0x1000u) != 0u)
                {
                    FUN_8004f490();
                    if (S32(0x80093D3C) == 1)
                    {
                        return;
                    }
                    iVar3 = FUN_80068520((uint)S32(0x80092494), 1, 0);
                    if (iVar3 != 0)
                    {
                        return;
                    }
                }
            }
            if (S32(0x80093C00) != 2)
            {
                W32(Enderecos.front_guidance_idx, 6u);
                FUN_8006ba58(quadro.Endereco + 0x110);
                FUN_80061800(quadro.Endereco + 0x110, quadro.Endereco + 0x10);
                FUN_800619e8(-1);
                if ((uVar1 & 0x4000u) != 0u)
                {
                    goto LAB_80068f50;
                }
                FUN_80067358();
                if ((uVar1 & 0x1000u) != 0u)
                {
                    FUN_8004f490();
                    if (S32(0x80093D3C) == 1)
                    {
                        return;
                    }
                    iVar3 = FUN_80068520((uint)S32(0x80092494), 1, 0);
                    if (iVar3 != 0)
                    {
                        return;
                    }
                }
                continue;
            }
            FUN_80061800((uint)S32(0x8009249C), quadro.Endereco + 0x10);
            FUN_800619e8(-1);
            W32(Enderecos.front_guidance_idx, 5u);
            if ((uVar1 & 0x4000u) == 0u)
            {
                FUN_80067358();
                if ((uVar1 & 0x1000u) != 0u)
                {
                    FUN_8004f490();
                    if (S32(0x80093D3C) == 1)
                    {
                        return;
                    }
                    iVar3 = FUN_80068520((uint)S32(0x80092494), 1, 0);
                    if (iVar3 != 0)
                    {
                        return;
                    }
                }
                continue;
            }
        LAB_80068f50:
            FUN_8004f490();
            FUN_8004f490();
            FUN_800680cc();
            if ((S32(0x80093C00) & 3) == 1)
            {
                do
                {
                    iVar3 = (int)FUN_80068850();
                    if (0 < iVar3)
                    {
                        break;
                    }
                    iVar4 = FUN_80068520((uint)S32(0x800924A0), 0, 1);
                    iVar3 = 2;
                } while (iVar4 == 0);
                if (iVar3 == 1)
                {
                    W32(Enderecos.front_guidance_idx, 1u);
                    do
                    {
                        FUN_80067e20();
                        FUN_80061adc((uint)S32(0x800924A4), 0x78u);
                        FUN_80067358();
                        uVar1 = FUN_80068114(0);
                        if (S32(0x800940B0) == 2)
                        {
                            uVar2 = FUN_80068114(1);
                            uVar1 = uVar1 | uVar2;
                        }
                    } while ((uVar1 & 0xF000u) == 0u);
                    FUN_8004f490();
                    FUN_800680cc();
                    return;
                }
            }
            else
            {
                FUN_80068258();
            }
        } while (true);
    }
}
