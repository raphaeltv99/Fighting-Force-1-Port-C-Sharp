// PS1 0x80060394  FUN_80060394
// Traduzido de: referencia/GAME/80060394_FUN_80060394.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Moldura de 112 bytes (addiu sp,sp,-112): auStack_60 em sp+0x10 e usada como RECT do
// FUN_80066acc/LoadImage; o resto da moldura (local_58 em +0x18 ate local_30 em +0x40) e
// tratado como variavel C#.
// Globais: g_level (0x80093D58), tex_files (0x800BBE38), 0x800BA040 (tabela de ids de modelo),
// 0x800B434C/0x800B4440 (jogadores), 0x80093A58 (contador 8x8), 0x8009440C (indice de
// paleta), 0x80094838 (cursor de sprites), 0x80094570, 0x800947CC/CE (celula), 0x8009ACC8 e
// 0x800AF418 (tabela de paletas por arquivo), 0x800A8768 (sprites de 0xC bytes), 0x800A1870,
// 0x80094418/0x800944B8/0x800944C8/0x80094520/0x80094588/0x800945CC/0x800945D8, 0x800AF4B2,
// 0x8009F870 (0x1000 shorts), 0x8008012C (tabela de modos de CLUT), 0x80094844? nao.
// 0x800B4AB8 nao esta no cabecalho do .c: o elemento e undefined4 e o passo real e
// (local_50+1)*0x200 bytes (sll v1,t5,9 em 0x80060724), nao *0x80.
// DAT_80094838 e word; os shorts recebem o truncamento (lhu em 0x800609CC, 0x80060DB0).
// O goto LAB_80060d4c vira a flag "lab" (CS0159).
// Os dois ramos do C em 250-275 (local_30 alinhado ou nao) tem o mesmo corpo copiado pelo
// compilador (lwl/lwr em 0x8006074C-0x80060798 e lw/sw em 0x800607A0-0x800607C8); mantidos
// duplicados para bater com a contagem de lacos do C.
// GetTPage: 3o argumento e (int)((0x800947CC & 0xff00) << 0x10) >> 0x11, com sra (0x80060A84).
// FUN_80061140 recebe em a0 o id do arquivo (lw a0,0x0(s0) antes do jal).
// conferir-ignora: aritmética escala operador (o *0x80 do C e em undefined4* e virou *0x200 bytes
// conforme sll v1,t5,9; DAT_800b4ab8 sem tipo no cabecalho).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80060394)]
    public static void FUN_80060394(int param_1)
    {
        using var quadro = new Quadro(0x70);
        uint rect = quadro.Endereco + 0x10;
        int local_58 = param_1;
        int local_50 = 2;
        int local_48 = 0;
        int local_40 = 0;
        int local_38 = 0;
        bool bVar1;
        bool lab;
        uint local_30;
        uint psVar22;
        uint psVar23;
        uint puVar20;
        uint puVar21;
        uint puVar3;
        uint puVar25;
        uint pcVar24;
        uint uVar14;
        uint uVar19;
        uint uVar26;
        ushort uVar5;
        ushort uVar10;
        sbyte cVar4;
        short sVar7;
        short sVar12;
        short sVar16;
        int iVar6;
        int iVar8;
        int iVar13;
        int iVar17;
        int iVar18;
        int iVar27;

        FUN_80066ef4();
        W32(0x8009440C, 0u);
        W32(0x80094838, 0u);
        W32(0x80093A58, 0u);
        iVar27 = 0;
        do
        {
            bVar1 = false;
            if ((iVar27 == 0x24) && (S16(0x800B434C) != 0))
            {
                bVar1 = S16(0x800B4440) != 0;
            }
            if (((iVar27 == 0x25) && (S16(0x800B434C) != 1)) && (S16(0x800B4440) != 1))
            {
                bVar1 = true;
            }
            if (((iVar27 == 0x26) && (S16(0x800B434C) != 2)) && (S16(0x800B4440) != 2))
            {
                bVar1 = true;
            }
            if (((iVar27 == 0x27) && (S16(0x800B434C) != 3)) && (S16(0x800B4440) != 3))
            {
                bVar1 = true;
            }
            if (((iVar27 == 0x28) && (S16(0x800B434C) != 4)) && (S16(0x800B4440) != 4))
            {
                bVar1 = true;
            }
            if (local_58 != 0)
            {
                bVar1 = false;
            }
            if (!bVar1)
            {
                // --- trecho 1/6: paleta do modelo (iVar27 == 0), linhas 173-276 do .c ---
                if (U32(0x800BA040u + (uint)(iVar27 * 4)) != 0u)
                {
                    if (FUN_80061140(U32(0x800BA040u + (uint)(iVar27 * 4))) != 0u)
                    {
                        local_30 = (uint)FUN_800611f8(U32(0x800BA040u + (uint)(iVar27 * 4)));
                        if (iVar27 == 0)
                        {
                            iVar6 = 0;
                            do
                            {
                                puVar21 = local_30 + 0x50 * 2;
                                iVar18 = 0;
                                do
                                {
                                    uVar10 = U16(puVar21);
                                    iVar8 = (int)((uint)uVar10 << 0x10);
                                    puVar21 = puVar21 + 2;
                                    iVar17 = (uVar10 & 0x1F) + iVar6 * -4;
                                    iVar13 = (iVar8 >> 0x15 & 0x1F) + iVar6 * -4;
                                    iVar8 = (iVar8 >> 0x1A & 0x1F) + iVar6 * -4;
                                    if (iVar17 < 0)
                                    {
                                        iVar17 = 0;
                                    }
                                    if (iVar13 < 0)
                                    {
                                        iVar13 = 0;
                                    }
                                    if (iVar8 < 0)
                                    {
                                        iVar8 = 0;
                                    }
                                    W16(0x800A1870u + (uint)((iVar6 * 0x10 + iVar18) * 2),
                                        (ushort)((short)iVar17 + (short)iVar13 * 0x20 + (short)iVar8 * 0x400 + -0x8000));
                                    iVar18 = iVar18 + 1;
                                } while (iVar18 < 0x10);
                                iVar6 = iVar6 + 1;
                                psVar22 = local_30 + 0x20;
                            } while (iVar6 < 9);
                            iVar6 = 0;
                            do
                            {
                                W16(0x800947F8u + (uint)(iVar6 * 2), (ushort)S16(psVar22));
                                iVar6 = iVar6 + 1;
                                psVar22 = psVar22 + 2;
                            } while (iVar6 < 0xF);
                            if (S32(Enderecos.g_level) == 0)
                            {
                                psVar23 = local_30 + 0x60;
                                iVar6 = 0;
                                psVar22 = 0x80094418u;
                                do
                                {
                                    sVar16 = S16(psVar23);
                                    uVar19 = (uint)((int)sVar16 | 0x8000);
                                    W16(psVar23, (ushort)uVar19);
                                    psVar23 = psVar23 + 2;
                                    W16(psVar22, (ushort)uVar19);
                                    uVar26 = (uint)((int)sVar16 & 0x1F);
                                    sVar16 = (short)uVar26;
                                    uVar14 = (uint)(((int)uVar19 >> 5) & 0x1F);
                                    sVar12 = (short)uVar14;
                                    uVar19 = (uint)(((int)uVar19 >> 10) & 0x1F);
                                    sVar7 = (short)uVar19;
                                    if (uVar26 != 0u)
                                    {
                                        sVar16 = (short)(sVar16 + -1);
                                    }
                                    if (uVar14 != 0u)
                                    {
                                        sVar12 = (short)(sVar12 + -1);
                                    }
                                    if (uVar19 != 0u)
                                    {
                                        sVar7 = (short)(sVar7 + -1);
                                    }
                                    W16(psVar22 + 0x20, (ushort)((sVar16 + sVar12 * 0x20 + sVar7 * 0x400) | 0x8000));
                                    iVar6 = iVar6 + 1;
                                    psVar22 = psVar22 + 2;
                                } while (iVar6 < 8);
                            }
                            if ((S32(Enderecos.g_level) == 1) || ((uint)S32(Enderecos.g_level) - 3u < 2u))
                            {
                                iVar6 = 1;
                                do
                                {
                                    bVar1 = iVar6 < 0xC0;
                                    iVar6 = iVar6 + 1;
                                } while (bVar1);
                            }
                        }
                        // --- trecho 2/6: copia do bloco para 0x800B4AB8, linhas 247-275 ---
                        local_50 = local_50 + 1;
                        puVar20 = 0x800B4AB8u + (uint)(local_50 * 0x200);
                        psVar22 = local_30;
                        if ((local_30 & 3u) == 0u)
                        {
                            do
                            {
                                uint uVar9 = U32(psVar22 + 4);
                                uint uVar11 = U32(psVar22 + 8);
                                uint uVar15 = U32(psVar22 + 12);
                                W32(puVar20, U32(psVar22));
                                W32(puVar20 + 4, uVar9);
                                W32(puVar20 + 8, uVar11);
                                W32(puVar20 + 12, uVar15);
                                psVar22 = psVar22 + 16;
                                puVar20 = puVar20 + 16;
                            } while (psVar22 != local_30 + 0x200);
                        }
                        else
                        {
                            do
                            {
                                uint uVar9 = U32(psVar22 + 4);
                                uint uVar11 = U32(psVar22 + 8);
                                uint uVar15 = U32(psVar22 + 12);
                                W32(puVar20, U32(psVar22));
                                W32(puVar20 + 4, uVar9);
                                W32(puVar20 + 8, uVar11);
                                W32(puVar20 + 12, uVar15);
                                psVar22 = psVar22 + 16;
                                puVar20 = puVar20 + 16;
                            } while (psVar22 != local_30 + 0x200);
                        }
                    }
                }
                // --- trecho 3/6: texturas, linhas 277-331 ---
                if (U32(Enderecos.tex_files + (uint)(iVar27 * 4)) != 0u)
                {
                    if (FUN_80061140(U32(Enderecos.tex_files + (uint)(iVar27 * 4))) != 0u)
                    {
                        iVar6 = 0;
                        local_30 = (uint)FUN_800611f8(U32(Enderecos.tex_files + (uint)(iVar27 * 4)));
                        W16(0x800AF418u + (uint)(iVar27 * 2), (ushort)U32(0x8009440C));
                        psVar22 = local_30;
                        if (local_30 < (uint)((int)local_30 + S32(0x80094570)))
                        {
                            do
                            {
                                sVar16 = S16(psVar22);
                                iVar8 = sVar16;
                                sVar7 = S16(psVar22 + 2);
                                iVar13 = sVar7;
                                uVar26 = (uint)(((int)(sbyte)S16(psVar22 + 4)) & 3);
                                iVar18 = S8(psVar22 + 5);
                                psVar23 = psVar22 + 0x20;
                                if ((0x101 < iVar8) || (0x101 < iVar13))
                                {
                                    do
                                    {
                                        FUN_80061120();
                                    } while (true);
                                }
                                if (iVar18 == 0)
                                {
                                    iVar17 = (iVar8 * iVar13 >> 1) + 0x20;
                                }
                                else
                                {
                                    iVar17 = iVar8 * iVar13;
                                    if (iVar18 != 1)
                                    {
                                        iVar17 = iVar17 * 2;
                                    }
                                }
                                uVar19 = (uint)(iVar17 + 0x1F) & 0xFFFFFFE0u;
                                if ((iVar8 == 8) && (iVar13 == 8))
                                {
                                    uVar26 = 0u;
                                    iVar18 = 1;
                                    W32(0x80093A58, (uint)(S32(0x80093A58) + 1));
                                    iVar17 = 0;
                                }
                                else
                                {
                                    iVar17 = 1;
                                    if (iVar18 == 0)
                                    {
                                        if (local_48 == 0)
                                        {
                                            FUN_80066d14();
                                            local_40 = S16(0x800947CC);
                                            local_38 = S16(0x800947CE);
                                            local_48 = 8;
                                        }
                                        LoadClut2(psVar23, (uint)local_40, (uint)local_38);
                                        local_38 = local_38 + 1;
                                        local_48 = local_48 + -1;
                                        psVar23 = psVar22 + 0x40;
                                        uVar19 = uVar19 - 0x20u;
                                    }
                                    FUN_80066acc(iVar8, iVar13, (uint)iVar18, rect);
                                    LoadImage(rect, psVar23);
                                    DrawSync(0);
                                    psVar23 = psVar23 + uVar19;
                                }
                                // --- trecho 4/6: sprites, linhas 332-370 ---
                                W16(0x8009ACC8u + U32(0x8009440C) * 2, (ushort)U32(0x80094838));
                                iVar13 = (S32(0x80094838) + 1) - iVar17;
                                iVar8 = iVar13 * 0xC;
                                pcVar24 = 0x800A8768u + (uint)iVar8;
                                W32(0x80094838, (uint)(iVar17 + S32(0x80094838)));
                                W16(0x800A876Au + (uint)(iVar13 * 6) * 2, (ushort)((local_50 + 0x1F0) * 0x40));
                                if (iVar18 == 0)
                                {
                                    W16(0x800A876Au + (uint)(iVar13 * 6) * 2,
                                        (ushort)((local_40 >> 4) + (local_38 - 1) * 0x40));
                                }
                                uVar5 = (ushort)GetTPage((uint)iVar18, U32(0x8008012Cu + uVar26 * 4),
                                    (uint)((((int)U16(0x800947CC) & 0xFF00) << 0x10) >> 0x11),
                                    (uint)(U16(0x800947CE) & 0x100));
                                W16(0x800A876Eu + (uint)(iVar13 * 6) * 2, uVar5);
                                W16(0x800947CE, (ushort)(U16(0x800947CE) & 0xFF));
                                uVar10 = (ushort)(U16(0x800947CC) & 0xFF);
                                if (iVar18 == 0)
                                {
                                    uVar10 = (ushort)(uVar10 << 1);
                                    if (0xFF < (uint)uVar10)
                                    {
                                        W16(0x800A876Eu + (uint)(iVar13 * 6) * 2,
                                            (ushort)(U16(0x800A876Eu + (uint)(iVar13 * 6) * 2) + 1));
                                        uVar10 = (ushort)(uVar10 & 0xFF);
                                    }
                                }
                                W16(0x800947CC, uVar10);
                                if (iVar18 == 2)
                                {
                                    W16(0x800947CC, (ushort)(S16(0x800947CC) >> 1));
                                }
                                cVar4 = (sbyte)(byte)U16(0x800947CC);
                                W8(0x800A8770u + (uint)iVar8, (byte)U16(0x800947CC));
                                W8(pcVar24, (byte)cVar4);
                                W8(0x800A876Du + (uint)iVar8, (byte)U16(0x800947CE));
                                W8(0x800A8769u + (uint)iVar8, (byte)U16(0x800947CE));
                                cVar4 = (sbyte)((byte)U16(0x800947CC) + (sbyte)sVar16 + -1);
                                W8(0x800A8772u + (uint)iVar8, (byte)cVar4);
                                W8(0x800A876Cu + (uint)iVar8, (byte)cVar4);
                                cVar4 = (sbyte)((byte)U16(0x800947CE) + (sbyte)sVar7 + -1);
                                W8(0x800A8773u + (uint)iVar8, (byte)cVar4);
                                W8(0x800A8771u + (uint)iVar8, (byte)cVar4);
                                if (uVar26 != 0u)
                                {
                                    W8(pcVar24, (byte)(S8(pcVar24) + 1));
                                }
                                cVar4 = (sbyte)(byte)U16(0x800947CE);
                                // --- trecho 5/6: tabelas por id (goto LAB_80060d4c), linhas 371-414 ---
                                lab = false;
                                if (iVar27 == 0x46)
                                {
                                    if ((S32(Enderecos.g_level) == 0) && ((uint)(iVar6 - 6) < 2u))
                                    {
                                        W8(0x800A8769u + (uint)iVar8, (byte)U16(0x800947CE));
                                        W16(0x800945CCu + (uint)(iVar6 * 2), (short)cVar4);
                                        cVar4 = (sbyte)((byte)U16(0x800947CE) + 0x1F);
                                        W8(0x800A8773u + (uint)iVar8, (byte)cVar4);
                                        W8(0x800A8771u + (uint)iVar8, (byte)cVar4);
                                    }
                                    if (((uint)S32(Enderecos.g_level) - 0xCu < 2u) && ((uint)(iVar6 - 0x88) < 4u))
                                    {
                                        cVar4 = (sbyte)(byte)U16(0x800947CE);
                                        W8(0x800A8769u + (uint)iVar8, (byte)U16(0x800947CE));
                                        W16(0x800944C8u + (uint)(iVar6 * 2), (short)cVar4);
                                        lab = true;
                                    }
                                }
                                else if (iVar27 == 8)
                                {
                                    if (iVar6 == 0x3E)
                                    {
                                        W8(0x800A8769u + (uint)iVar8, (byte)U16(0x800947CE));
                                        W16(0x800945D8, (short)cVar4);
                                        lab = true;
                                    }
                                }
                                else if (iVar27 == 9)
                                {
                                    if ((uint)(iVar6 - 0x28) < 4u)
                                    {
                                        W8(0x800A8769u + (uint)iVar8, (byte)U16(0x800947CE));
                                        W16(0x80094588u + (uint)(iVar6 * 2), (short)cVar4);
                                        lab = true;
                                    }
                                }
                                else if (iVar27 == 0x14)
                                {
                                    if ((uint)(iVar6 - 0x90) < 6u)
                                    {
                                        W8(0x800A8769u + (uint)iVar8, (byte)U16(0x800947CE));
                                        W16(0x800944B8u + (uint)(iVar6 * 2), (short)cVar4);
                                        lab = true;
                                    }
                                }
                                else if ((iVar27 == 0x17) && ((uint)(iVar6 - 0x5C) < 2u))
                                {
                                    W8(0x800A8769u + (uint)iVar8, (byte)U16(0x800947CE));
                                    W16(0x80094520u + (uint)(iVar6 * 2), (short)cVar4);
                                    lab = true;
                                }
                                if (lab)
                                {
                                    cVar4 = (sbyte)((byte)U16(0x800947CE) + 0x1F);
                                    W8(0x800A8773u + (uint)iVar8, (byte)cVar4);
                                    W8(0x800A8771u + (uint)iVar8, (byte)cVar4);
                                }
                                W32(0x8009440C, (uint)(S32(0x8009440C) + 1));
                                iVar6 = iVar6 + 1;
                                psVar22 = psVar23;
                            } while (psVar23 < (uint)((int)local_30 + S32(0x80094570)));
                        }
                    }
                }
            }
            iVar27 = iVar27 + 1;
            if (0x4E < iVar27)
            {
                // --- trecho 6/6: sprites de 4x4 celulas e tabela 0x8009F870, linhas 424-530 ---
                W16(0x800AF4B2, (ushort)U32(0x80094838));
                uVar26 = 0u;
                puVar3 = 0x800A8768u + U32(0x80094838) * 0xC;
                do
                {
                    puVar25 = puVar3;
                    W16(0x800947CC, (ushort)((uVar26 & 7u) << 5));
                    W16(0x800947CE, (ushort)(((int)uVar26 >> 3) << 5));
                    W16(puVar25 + 2, 0x7C40);
                    uVar5 = (ushort)GetTPage(1u, 0u, 0x300u, 0u);
                    W16(puVar25 + 6, uVar5);
                    W8(puVar25 + 8, (byte)U16(0x800947CC));
                    W8(puVar25, (byte)U16(0x800947CC));
                    cVar4 = (sbyte)((byte)U16(0x800947CE) + 0x1F);
                    W8(puVar25 + 5, (byte)cVar4);
                    W8(puVar25 + 1, (byte)cVar4);
                    cVar4 = (sbyte)((byte)U16(0x800947CC) + 0x1F);
                    W8(puVar25 + 0xA, (byte)cVar4);
                    W8(puVar25 + 4, (byte)cVar4);
                    W8(puVar25 + 0xB, (byte)U16(0x800947CE));
                    W8(puVar25 + 9, (byte)U16(0x800947CE));
                    W16(puVar25 + 0xE, 0x7C40);
                    uVar5 = (ushort)GetTPage(1u, 0u, 0x300u, 0u);
                    W16(puVar25 + 0x12, uVar5);
                    cVar4 = (sbyte)((byte)U16(0x800947CC) + 0x1F);
                    W8(puVar25 + 0x14, (byte)cVar4);
                    W8(puVar25 + 0xC, (byte)cVar4);
                    cVar4 = (sbyte)((byte)U16(0x800947CE) + 0x1F);
                    W8(puVar25 + 0x11, (byte)cVar4);
                    W8(puVar25 + 0xD, (byte)cVar4);
                    W8(puVar25 + 0x16, (byte)U16(0x800947CC));
                    W8(puVar25 + 0x10, (byte)U16(0x800947CC));
                    W8(puVar25 + 0x17, (byte)U16(0x800947CE));
                    W8(puVar25 + 0x15, (byte)U16(0x800947CE));
                    W16(puVar25 + 0x1A, 0x7C40);
                    uVar5 = (ushort)GetTPage(1u, 0u, 0x300u, 0u);
                    W16(puVar25 + 0x1E, uVar5);
                    W8(puVar25 + 0x20, (byte)U16(0x800947CC));
                    W8(puVar25 + 0x18, (byte)U16(0x800947CC));
                    W8(puVar25 + 0x1D, (byte)U16(0x800947CE));
                    W8(puVar25 + 0x19, (byte)U16(0x800947CE));
                    cVar4 = (sbyte)((byte)U16(0x800947CC) + 0x1F);
                    W8(puVar25 + 0x22, (byte)cVar4);
                    W8(puVar25 + 0x1C, (byte)cVar4);
                    cVar4 = (sbyte)((byte)U16(0x800947CE) + 0x1F);
                    W8(puVar25 + 0x23, (byte)cVar4);
                    W8(puVar25 + 0x21, (byte)cVar4);
                    W16(puVar25 + 0x26, 0x7C40);
                    uVar5 = (ushort)GetTPage(1u, 0u, 0x300u, 0u);
                    W16(puVar25 + 0x2A, uVar5);
                    cVar4 = (sbyte)((byte)U16(0x800947CC) + 0x1F);
                    W8(puVar25 + 0x2C, (byte)cVar4);
                    W8(puVar25 + 0x24, (byte)cVar4);
                    W8(puVar25 + 0x29, (byte)U16(0x800947CE));
                    W8(puVar25 + 0x25, (byte)U16(0x800947CE));
                    W8(puVar25 + 0x2E, (byte)U16(0x800947CC));
                    W8(puVar25 + 0x28, (byte)U16(0x800947CC));
                    cVar4 = (sbyte)((byte)U16(0x800947CE) + 0x1F);
                    W8(puVar25 + 0x2F, (byte)cVar4);
                    W8(puVar25 + 0x2D, (byte)cVar4);
                    uVar26 = uVar26 + 1u;
                    W32(0x80094838, (uint)(S32(0x80094838) + 4));
                    puVar3 = puVar25 + 0x30;
                } while ((int)uVar26 < 0x40);
                W16(puVar25 + 0x32, 0x7C40);
                uVar5 = (ushort)GetTPage(1u, 0u, 0u, 0x100u);
                W16(puVar25 + 0x36, uVar5);
                W8(puVar25 + 0x38, 0u);
                W8(puVar25 + 0x30, 0u);
                W8(puVar25 + 0x35, 0xE0u);
                W8(puVar25 + 0x31, 0xE0u);
                W8(puVar25 + 0x3A, 0xFFu);
                W8(puVar25 + 0x34, 0xFFu);
                W8(puVar25 + 0x3B, 0xEFu);
                W8(puVar25 + 0x39, 0xEFu);
                W16(puVar25 + 0x3E, 0x7C40);
                uVar5 = (ushort)GetTPage(1u, 0u, 0x80u, 0x100u);
                W16(puVar25 + 0x42, uVar5);
                W8(puVar25 + 0x44, 0u);
                W8(puVar25 + 0x3C, 0u);
                W8(puVar25 + 0x41, 0xE0u);
                W8(puVar25 + 0x3D, 0xE0u);
                W8(puVar25 + 0x46, 0x3Fu);
                W8(puVar25 + 0x40, 0x3Fu);
                W8(puVar25 + 0x47, 0xEFu);
                W8(puVar25 + 0x45, 0xEFu);
                psVar22 = 0x8009F870u;
                iVar27 = 0;
                do
                {
                    sVar16 = S16(psVar22);
                    if (sVar16 != -4)
                    {
                        sVar16 = (short)((sVar16 + S16(0x800AF4B2)) * 3);
                    }
                    W16(psVar22, (ushort)sVar16);
                    iVar27 = iVar27 + 1;
                    psVar22 = psVar22 + 2;
                } while (iVar27 < 0x1000);
                return;
            }
        } while (true);
    }
}
