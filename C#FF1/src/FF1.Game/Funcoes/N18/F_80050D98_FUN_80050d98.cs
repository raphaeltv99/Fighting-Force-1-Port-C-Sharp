// PS1 0x80050D98  FUN_80050d98
// Traduzido de: referencia/GAME/80050D98_FUN_80050d98.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// conferir-ignora: LAB_80051354 LAB_80051360 — seleção de texto reestruturada com medirTexto.
// conferir-ignora: LAB_80051988 — bloco comum expandido nos cinco caminhos para evitar goto entrando em escopo.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80050D98)]
    public static void FUN_80050d98()
    {
        using var quadro = new Quadro(384);   // moldura original; acStack_170 começa em sp+0x10
        uint pcVar1;   // char*
        sbyte cVar2;
        sbyte cVar3;
        sbyte cVar4;
        uint uVar5;
        uint uVar6;
        uint puVar7;   // uint*
        uint pcVar8;   // char*
        uint pcVar9;   // char*
        int iVar10;
        uint puVar11;   // uint*
        uint puVar12;   // uint*
        int iVar13;
        int iVar14;
        int iVar15;

        // --- trecho 1/8: inicialização das opções e cores locais ---
        W32(quadro.Endereco + 0x120, U32(0x80092898));
        W32(quadro.Endereco + 0x124, U32(0x8009289C));
        W32(quadro.Endereco + 0x128, U32(0x800928A0));
        if ((S32(0x80093D68) & 2) == 0)
        {
            W32(0x80092854, 0x3E7u);
            W32(0x80092858, 0x3E7u);
            W32(0x80092860, 1u);
            W32(0x80092864, 2u);
            W32(0x80092868, 3u);
            W32(0x8009286C, 4u);
            W32(0x80092870, 5u);
            W32(0x80092874, 6u);
            W32(0x80092878, 7u);
            W32(0x8009287C, 8u);
            W32(0x80092880, 9u);
            W32(0x80092884, 0xAu);
            W32(0x80092888, 0xBu);
            W32(0x8009285C, 0u);
        }
        else
        {
            W32(0x80092858, 1u);
            W32(0x8009285C, 2u);
            W32(0x80092860, 3u);
            W32(0x80092864, 4u);
            W32(0x80092868, 5u);
            W32(0x8009286C, 6u);
            W32(0x80092870, 7u);
            W32(0x80092874, 8u);
            W32(0x80092878, 9u);
            W32(0x8009287C, 0xAu);
            W32(0x80092880, 0xBu);
            W32(0x80092884, 0xCu);
            W32(0x80092854, 0u);
            W32(0x80092888, 0xDu);
        }
        cVar2 = (sbyte)(((short)(U16(0x800802D0 + (uint)(S32(0x8009284C) * 2)))) >> 0xB);
        cVar3 = (sbyte)(((short)(U16(0x800802D0 + (uint)(((S32(0x8009284C) + 0x200) & 0x7FF) * 2)))) >> 0xB);
        W32(quadro.Endereco + 0x110, CONCAT13((uint)cVar3, CONCAT21(CONCAT11((uint)cVar2, (uint)cVar2), (uint)cVar2)));
        cVar2 = (sbyte)(((short)(U16(0x800802D0 + (uint)(((S32(0x8009284C) + 0x400) & 0x7FF) * 2)))) >> 0xB);
        uVar5 = (uint)(S32(0x8009284C) + 0x600);
        W32(0x8009284C, (S32(0x8009284C) + 0x20) & 0x7FF);
        cVar4 = (sbyte)(((short)(U16(0x800802D0 + (uVar5 & 0x7FFu) * 2))) >> 0xB);
        // O Ghidra junta local_68+uStack_67 e local_6c+cStack_6a+cStack_69 em words.
        W32(quadro.Endereco + 0x118, CONCAT31(CONCAT21(CONCAT11((uint)cVar2, (uint)cVar2), (uint)cVar2), (uint)cVar4));
        W32(quadro.Endereco + 0x114, CONCAT13((uint)cVar4, CONCAT12((uint)cVar4, CONCAT11((uint)cVar3, (uint)cVar3))));
        // --- trecho 2/8: controles e fundo do menu ---
        find_player_pads();
        W32(0x800940B0, S32(Enderecos.njpad));
        if (S32(Enderecos.njpad) == 0)
        {
            FUN_8004f4f8(0x62u);
        }
        else
        {
            FUN_80061adc((uint)S32(0x800924F8), 0x14u);
            uVar6 = (uint)S32(0x800946A4); // atribuição da vírgula no último termo do ||
            if (((((S32(0x80092850) == S32(0x80092870)) || (S32(0x80092850) == S32(0x80092874))) || (S32(0x80092850) == S32(0x80092878))) || ((S32(0x80092850) == S32(0x8009286C)) || (S32(0x80092850) == S32(0x8009287C)))) || ((S32(0x80092850) == S32(0x80092880)) || (S32(0x80092850) == S32(0x80092884))))
            {
                uVar6 = (uint)S32(0x800946A0);
            }
            FUN_80061adc(uVar6, 0xD6u);
            iVar14 = (S32(0x80092888) * -6) + 0x80;
            iVar10 = 0;
            if (S32(0x80093D70) == 2)
            {
                iVar14 = (S32(0x80092888) * -6) + 0x7A;
            }
            // --- trecho 3/8: desenho das entradas do menu ---
            iVar13 = 0;
            if (0 < S32(0x80092888))
            {
                do
                {
                    pcVar1 = (uint)S32(0x8009251C);
                    pcVar9 = (uint)S32(0x80092518);
                    pcVar8 = 0u;
                    bool medirTexto = true;
                    if (iVar13 == S32(0x80092854))
                        pcVar9 = U32(0x8007F79C + (uint)(S32(0x800927B4) * 4));
                    else if (iVar13 == S32(0x80092858))
                        pcVar9 = (S32(0x80093D68) & 1) != 0 ? 0x800928A4u : 0x800928B8u;
                    else if (iVar13 == S32(0x8009285C))
                    {
                        sprintf(quadro.Endereco + 0x10, 0x800928CCu, (uint)S32(0x800924FC), U32(0x800947E0 + (uint)(S8(Enderecos.g_difficulty) * 4)));
                        pcVar9 = quadro.Endereco + 0x10;
                    }
                    else if (iVar13 == S32(0x80092864))
                    {
                        iVar15 = FUN_8005efb8((uint)S32(0x8009251C));
                        iVar10 = iVar15 + 0x40;
                        pcVar8 = pcVar1;
                        if (S32(0x80093D70) == 2)
                        {
                            FUN_80062ab4((short)0xF0, (short)(iVar14 + 0xC), U8(0x80093D6E));
                            iVar10 = iVar15;
                        }
                        else
                            FUN_80062ab4((short)((iVar10 >> 1) + 0x60), (short)(iVar14 + 1), U8(0x80093D6E));
                        medirTexto = false;
                    }
                    else if (iVar13 == S32(0x80092860))
                    {
                        iVar10 = FUN_8005efb8((uint)S32(0x80092518)) + 0x40;
                        FUN_80062ab4((short)((iVar10 >> 1) + 0x60), (short)(iVar14 + 2), U8(0x80093D6F));
                        pcVar8 = pcVar9;
                        medirTexto = false;
                    }
                    else if (iVar13 == S32(0x80092868))
                        pcVar9 = (S32(0x80093D6C) & 1) != 0 ? 0x80092540u : 0x80092548u;
                    else if (iVar13 == S32(0x8009286C)) pcVar9 = (uint)S32(0x80092500);
                    else if (iVar13 == S32(0x80092870)) pcVar9 = (uint)S32(0x80092520);
                    else if (iVar13 == S32(0x80092874)) pcVar9 = (uint)S32(0x800924C8);
                    else if (iVar13 == S32(0x80092878)) pcVar9 = (uint)S32(0x800924CC);
                    else if (iVar13 == S32(0x8009287C)) pcVar9 = (uint)S32(0x8009250C);
                    else if (iVar13 == S32(0x80092880)) pcVar9 = (uint)S32(0x80092528);
                    else if (iVar13 == S32(0x80092884)) pcVar9 = (uint)S32(0x80092524);
                    else medirTexto = false;

                    if (medirTexto)
                    {
                        iVar10 = FUN_8005efb8(pcVar9);
                        pcVar8 = pcVar9;
                    }
                    if (S32(0x80092850) == iVar13)
                    {
                        puVar7 = quadro.Endereco + 0x110;
                    }
                    else
                    {
                        puVar7 = quadro.Endereco + 0x120;
                    }
                    iVar15 = iVar14 + 0xC;
                    FUN_80062c0c(pcVar8, 0xA0 - (iVar10 >> 1), (uint)iVar14, puVar7);
                    if ((iVar13 == S32(0x80092864)) && (S32(0x80093D70) == 2))
                    {
                        iVar15 = iVar14 + 0x12;
                    }
                    iVar13 = iVar13 + 1;
                    iVar14 = iVar15;
                } while (iVar13 < S32(0x80092888));
            }
            // --- trecho 4/8: leitura dos controles dos jogadores ---
            iVar10 = 0;
            if (0 < S32(0x800940B0))
            {
                puVar11 = 0x80092798u;
                iVar14 = 0;
                puVar12 = 0x80092790u;
                do
                {
                    W32(0x800927A0, FUN_8005f5ac((int)U32(Enderecos.pad_ids + (uint)iVar14)));
                    W32(puVar11, (U32(0x800927A0) ^ U32(puVar12)) & U32(0x800927A0));
                    W32(puVar12, U32(0x800927A0));
                    if ((U32(puVar11) & 0x1000u) != 0u)
                    {
                        W32(0x800927EC, 0x80050270u);
                        FUN_8004f980(0x80092720u, (short)0, (short)-0x2F00);
                        FUN_8004f490();
                        return;
                    }
                    if ((U32(puVar11) & 0x10u) != 0u)
                    {
                        FUN_8004f468();
                        W32(0x80092850, S32(0x80092850) + -1);
                        if (S32(0x80092850) < 0)
                        {
                            W32(0x80092850, S32(0x80092888) + -1);
                        }
                    }
                    if ((U32(puVar11) & 0x40u) != 0u)
                    {
                        FUN_8004f468();
                        W32(0x80092850, S32(0x80092850) + 1);
                        if ((S32(0x80092888) + -1) < S32(0x80092850))
                        {
                            W32(0x80092850, 0u);
                        }
                    }
                    // --- trecho 5/8: navegação e seleção de fase ---
                    if (S32(0x80092850) == S32(0x80092854))
                    {
                        if (((U32(puVar11) & 0x80u) != 0u) && (0 < S32(0x800927B4)))
                        {
                            W32(0x800927B4, S32(0x800927B4) + -1);
                        }
                        if ((U32(puVar11) & 0x20u) != 0u)
                        {
                            iVar13 = S32(0x800927B4) + 1;
                            if (S32(0x800927B4) < 0x19) goto LAB_80051994;
                        }
                        iVar13 = S32(0x800927B4);
                    }
                    else
                    {
                        if (S32(0x80092850) == S32(0x80092858))
                        {
                            if ((U32(puVar11) & 0x80u) != 0u)
                            {
                                W32(0x80093D68, (uint)S32(0x80093D68) & 0xFFFFFFFEu);
                                FUN_8004f490();
                            }
                            if ((U32(puVar11) & 0x20u) != 0u)
                            {
                                W32(0x80093D68, S32(0x80093D68) | 1);
                                uVar5 = (uint)S32(0x80093D6C);
                                cVar2 = S8(Enderecos.g_difficulty);
                                W8(Enderecos.g_difficulty, cVar2);
                                W32(0x80093D6C, uVar5);
                                FUN_8004f490();
                            }
                            goto LAB_80051990;
                        }
                        if (S32(0x80092850) == S32(0x8009285C))
                        {
                            if (((U32(puVar11) & 0x80u) != 0u) && (0 < S8(Enderecos.g_difficulty)))
                            {
                                W8(Enderecos.g_difficulty, S8(Enderecos.g_difficulty) + -1);
                                FUN_8004f490();
                            }
                            if ((U32(puVar11) & 0x20u) != 0u)
                            {
                                uVar5 = (uint)S32(0x80093D6C);
                                cVar2 = (sbyte)(S8(Enderecos.g_difficulty) + 1);
                                if (S8(Enderecos.g_difficulty) < 2)
                                {
                                    W8(Enderecos.g_difficulty, cVar2);
                                    W32(0x80093D6C, uVar5);
                                    FUN_8004f490();
                                }
                            }
                            goto LAB_80051990;
                        }
                        // --- trecho 6/8: dificuldade, volumes e estéreo ---
                        if (S32(0x80092850) == S32(0x80092860))
                        {
                            uVar5 = U32(0x80093D6C) >> 0x18; // 8005164C: lbu 0x80093D6F
                            if ((U32(puVar12) & 0x80u) != 0u)
                            {
                                uVar5 = uVar5 - 2u;
                            }
                            if ((U32(puVar12) & 0x20u) != 0u)
                            {
                                uVar5 = uVar5 + 2u;
                            }
                            if (((int)uVar5) < 0)
                            {
                                uVar5 = 0u;
                            }
                            else if (0xFF < ((int)uVar5))
                            {
                                uVar5 = 0xFFu;
                            }
                            // 80051680/80051690 mantêm o mesmo valor em a0/a1; 800569BC lê a0 vivo.
                            Cpu.R[Cpu.A0] = Cpu.R[Cpu.A1] = uVar5;
                            FUN_800569bc();
                            W32(0x80093D6C, (uint)(S32(0x80093D6C) & 0xFFFFFF) | (uVar5 << 0x18));
                            iVar13 = S32(0x800927B4);
                        }
                        else if (S32(0x80092850) == S32(0x80092864))
                        {
                            uVar5 = (uint)((S32(0x80093D6C) >> 0x10) & 0xFF);
                            if ((U32(puVar12) & 0x80u) != 0u)
                            {
                                uVar5 = uVar5 - 2u;
                            }
                            if ((U32(puVar12) & 0x20u) != 0u)
                            {
                                uVar5 = uVar5 + 2u;
                            }
                            if (((int)uVar5) < 0)
                            {
                                uVar5 = 0u;
                            }
                            else if (0xFF < ((int)uVar5))
                            {
                                uVar5 = 0xFFu;
                            }
                            W32(0x80093D6C, ((uint)S32(0x80093D6C) & 0xFF00FFFFu) | (uVar5 << 0x10));
                            FUN_80056f08((uint)S32(0x80092750), 0x80);
                            iVar13 = S32(0x800927B4);
                        }
                        else
                        {
                            if (S32(0x80092850) == S32(0x80092868))
                            {
                                if (((U32(puVar11) & 0x80u) != 0u) && ((S32(0x80093D6C) & 1) != 0))
                                {
                                    W32(0x80093D6C, (uint)S32(0x80093D6C) & 0xFFFFFFFEu);
                                    FUN_8004f490();
                                }
                                if ((U32(puVar11) & 0x20u) != 0u)
                                {
                                    uVar5 = (uint)S32(0x80093D6C) | 1u;
                                    cVar2 = S8(Enderecos.g_difficulty);
                                    if ((S32(0x80093D6C) & 1) == 0)
                                    {
                                        W8(Enderecos.g_difficulty, cVar2);
                                        W32(0x80093D6C, uVar5);
                                        FUN_8004f490();
                                    }
                                }
                                goto LAB_80051990;
                            }
                            // --- trecho 7/8: ações de remapeamento, save e saída ---
                            if (S32(0x80092850) == S32(0x8009286C))
                            {
                                if ((U32(puVar11) & 0x4000u) == 0u)
                                {
                                    goto LAB_80051990;
                                }
                                FUN_8004f490();
                                W32(0x800927EC, 0x800519D4u);
                                iVar13 = S32(0x800927B4);
                            }
                            else if (S32(0x80092850) == S32(0x8009287C))
                            {
                                if ((U32(puVar11) & 0x4000u) == 0u)
                                {
                                    goto LAB_80051990;
                                }
                                FUN_8004f490();
                                W32(0x800927EC, 0x80051C98u);
                                iVar13 = S32(0x800927B4);
                            }
                            else if (S32(0x80092850) == S32(0x80092870))
                            {
                                if ((U32(puVar11) & 0x4000u) == 0u)
                                {
                                    goto LAB_80051990;
                                }
                                FUN_8004f490();
                                FUN_80052428();
                                iVar13 = S32(0x800927B4);
                            }
                            else if (S32(0x80092850) == S32(0x80092874))
                            {
                                if ((U32(puVar11) & 0x4000u) == 0u)
                                {
                                    goto LAB_80051990;
                                }
                                FUN_8004f490();
                                FUN_80052458();
                                iVar13 = S32(0x800927B4);
                            }
                            else
                            {
                                if (S32(0x80092850) != S32(0x80092878))
                                {
                                    if (S32(0x80092850) == S32(0x80092880))
                                    {
                                        if ((U32(puVar11) & 0x4000u) != 0u)
                                        {
                                            W32(0x800927EC, 0x80052624u);
                                            uVar5 = (uint)S32(0x80093D6C);
                                            cVar2 = S8(Enderecos.g_difficulty);
                                            W8(Enderecos.g_difficulty, cVar2);
                                            W32(0x80093D6C, uVar5);
                                            FUN_8004f490();
                                        }
                                    }
                                    else if ((S32(0x80092850) == S32(0x80092884)) && ((U32(puVar11) & 0x4000u) != 0u))
                                    {
                                        W32(0x800927EC, 0x80050270u);
                                        FUN_8004f980(0x80092720u, (short)0, (short)-0x2F00);
                                        uVar5 = (uint)S32(0x80093D6C);
                                        cVar2 = S8(Enderecos.g_difficulty);
                                        W8(Enderecos.g_difficulty, cVar2);
                                        W32(0x80093D6C, uVar5);
                                        FUN_8004f490();
                                    }
                                    goto LAB_80051990;
                                }
                                if ((U32(puVar11) & 0x4000u) == 0u)
                                {
                                    goto LAB_80051990;
                                }
                                FUN_8004f490();
                                FUN_80052484();
                                iVar13 = S32(0x800927B4);
                            }
                        }
                    }
                    goto LAB_80051994;
                LAB_80051990:
                    iVar13 = S32(0x800927B4);
                LAB_80051994:
                    // --- trecho 8/8: avança para o próximo controle ---
                    W32(0x800927B4, iVar13);
                    puVar11 = puVar11 + 1 * 4;
                    iVar14 = iVar14 + 4;
                    iVar10 = iVar10 + 1;
                    puVar12 = puVar12 + 1 * 4;
                } while (iVar10 < S32(0x800940B0));
            }
        }
        return;
    }
}
