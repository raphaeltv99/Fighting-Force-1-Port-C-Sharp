// PS1 0x80014584  FUN_80014584
// Traduzido de: referencia/GAME/80014584_FUN_80014584.c
// Escolhe a musica de fundo pelo g_level (0x80093D58): cada ramo toca/guarda vozes em
// 0x800944B8/0x800944BC com FUN_80056670. As comparacoes de faixa sao sem sinal no C
// (g_level - 8U etc.); o LAB_800147e0 virou o sinal `lab` (o C nao deixa saltar para dentro
// de um bloco em C#).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80014584)]
    public static void FUN_80014584()
    {
        uint uVar1;
        uint uVar2;
        uint uVar3 = 0;
        uint g = U32(0x80093D58u);

        if (g - 8u < 2u)
        {
            uVar1 = 0x8D;
            uVar2 = 0x40;
        }
        else if (g == 0 || g == 5 || g - 10u < 2u || g == 0xF)
        {
            uVar1 = 0x8D;
            uVar2 = 0xAA;
        }
        else if (g == 6)
        {
            FUN_80056670(0x9A, 0x80, 0x1800);
            FUN_80056670(0x9C, 0xFF, 0x1800);
            FUN_80056670(0x9B, 0xFF, 0x1800);
            FUN_80056670(0x9E, 0x50, 0x1800);
            uVar1 = 0x8D;
            uVar2 = 0x60;
        }
        else if (g == 0x13)
        {
            FUN_80056670(0x76, 0xFF, 0x1800);
            uVar1 = 0xEB;
            uVar2 = 0x50;
        }
        else
        {
            // MIPS 0x8001466C: sltiu (g - 12), 2; desvia para 0x8001468C (0x76/0xFF) quando (g-12) < 2.
            if (g != 1 && g != 3 && g != 7 && (1u < g - 0xCu) && g != 0x13 && g != 0x18)
            {
                bool lab = false;
                if (g == 2)
                {
                    uVar1 = 0x7E;
                    uVar2 = 0x60;
                    uVar3 = 0x1400;
                }
                else if (g == 0xE)
                {
                    W32(0x800944B8u, FUN_80056670(0xD7, 0x50, 0x1800));
                    uVar1 = 0xB8;
                    uVar2 = 0;
                    lab = true;
                }
                else if (g == 0x10 || g == 0x15)
                {
                    uVar1 = 0xEB;
                    uVar2 = 0x80;
                    uVar3 = 0x1800;
                }
                else if (g == 0x11)
                {
                    uVar1 = 0xD6;
                    uVar2 = 0xFF;
                    uVar3 = 0x1800;
                }
                else if (g == 0x12)
                {
                    W32(0x800944B8u, FUN_80056670(0xEB, 0x80, 0x1800));
                    uVar1 = 0xEC;
                    uVar2 = 0x40;
                    lab = true;
                }
                else if (g == 0x14)
                {
                    FUN_80056670(0x8D, 0xAA, 0x1800);
                    W32(0x800944B8u, FUN_80056670(0xBC, 0, 0x1400));
                    W32(0x800944BCu, 0);
                    return;
                }
                else if (g == 0x16)
                {
                    FUN_80056670(0xEF, 0x5A, 0x1400);
                    FUN_80056670(0xF0, 0x5A, 0xF00);
                    return;
                }
                else if (g != 0x17)
                {
                    return;
                }
                else
                {
                    W32(0x800944B8u, FUN_80056670(0x7E, 0x60, 0x1400));
                    uVar1 = 0xEB;
                    uVar2 = 0x40;
                    lab = true;
                }
                if (lab)
                {
                    W32(0x800944BCu, FUN_80056670((int)uVar1, (int)uVar2, 0x1800));
                    return;
                }
                W32(0x800944B8u, FUN_80056670((int)uVar1, (int)uVar2, (int)uVar3));
                return;
            }
            uVar1 = 0x76;
            uVar2 = 0xFF;
        }
        FUN_80056670((int)uVar1, (int)uVar2, 0x1800);
        return;
    }
}
