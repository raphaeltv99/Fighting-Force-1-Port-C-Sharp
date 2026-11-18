// PS1 0x80024008  FUN_80024008
// Traduzido de: referencia/GAME/80024008_FUN_80024008.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Aviso do Ghidra: Removing unreachable block (ram,0x80024970)
// conferir-ignora: LAB_80024c50 — a condição comum mantém uVar15=4 para modelo 0 ou modelo 3 com ação 0x27.
// conferir-ignora: LAB_80024fe0 — os ramos 0x9E/0x27 convergem na mesma chamada antes de LAB_80024fe8.
// conferir-ignora: LAB_80026da0 — o bloco comum recebe as ações 0x19/0xB1/0x96/0x5C sem saltar para dentro de um if.
// conferir-ignora: LAB_80026dac — a exceção dos modelos 1/2/3 permanece restrita à ação 0xB1.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80024008)]
    public static void FUN_80024008()
    {
        using var quadro = new Quadro(24);   // locais com endereço: local_110 +0x0, local_100 +0x10, local_fc +0x14
        sbyte cVar1;
        int iVar2;
        int iVar3;
        uint uVar4;
        ushort uVar5;
        uint puVar6;   // uint*
        uint uVar7;
        uint uVar8;
        short sVar9;
        uint uVar10;
        uint psVar11;   // short*
        uint uVar12;
        uint puVar13;   // uint*
        int iVar14;
        uint uVar15;
        uint uVar16;
        uint piVar17;   // int*
        byte uVar18;
        int iVar19;
        uint uVar20;
        uint puVar21;   // uint*
        int iVar22;
        uint local_f8;
        int local_f0;
        sbyte local_e8;
        sbyte local_e0;
        int local_d8;

        puVar13 = Enderecos.g_chars;
        iVar19 = 0;
        if (0 < S32(0x800940B0))
        {
            do
            {
                iVar22 = (int)S16(puVar13 + 13 * 4);
                uVar20 = U32(0x800B3BE8 + (uint)(iVar22 * 4));
                local_f0 = (int)(S8((uint)(((int)puVar13) + 0x7A)));
                if (((iVar22 == 2) && (U32(puVar13 + 3 * 4) != 0x43u)) && (0 < S16(puVar13 + 34 * 4)))
                {
                    FUN_800567f8((uint)(S16(puVar13 + 34 * 4) + -1));
                    W16(puVar13 + 34 * 4, (ushort)0);
                }
                if (S16(puVar13 + 13 * 4) != -1)
                {
                    if (S16(puVar13 + 20 * 4) != 0)
                    {
                        W16(puVar13 + 20 * 4, S16(puVar13 + 20 * 4) + -1);
                    }
                    if (S32(0x800940B0) >= 2)
                    {
                        if (S8(puVar13 + 0x77) == 0)
                        {
                            if (S16(puVar13 + 0x42) > 0)
                            {
                                goto LAB_80024170;
                            }
                            if (S8(puVar13 + 0x7A) != -1)
                            {
                                W8(0x800B4390 + (uint)(S8(puVar13 + 0x7A) * 0xF4), 0xFF);
                                W8(puVar13 + 0x7A, 0xFF);
                            }
                            W8(puVar13 + 0x77, 1);
                        }
                        else
                        {
                            iVar22 = S8(puVar13 + 0x77) + 1;
                            W8(puVar13 + 0x77, (sbyte)iVar22);
                            if (0x3E < ((iVar22 * 0x1000000) >> 0x18))
                            {
                                W8(puVar13 + 0x77, 0x3E);
                                W32(puVar13, 0u);
                            }
                        }
                        goto LAB_80027d18;
                    }
                LAB_80024170:
                    {
                        if ((U32(puVar13 + 58 * 4) & 1u) != 0u)
                        {
                            FUN_80040cf4(iVar19);
                            if (S32(puVar13 + 44 * 4) < S32(0x80093DD0))
                            {
                                W32(puVar13 + 58 * 4, U32(puVar13 + 58 * 4) & 0xFFFFFFFEu);
                            }
                        }
                        if (S8(puVar13 + 30 * 4) == -1)
                        {
                            iVar14 = (int)(S8((uint)(((int)puVar13) + 0x7A)));
                            if (iVar14 == -1)
                            {
                                puVar21 = 0x800B49C4u;
                            }
                            else
                            {
                                puVar21 = Enderecos.g_chars + (uint)((iVar14 * 0x3D) * 4);
                                if (S16(0x800B435A + (uint)((iVar14 * 0x7A) * 2)) < 1)
                                {
                                    W8((uint)(((int)puVar13) + 0x7A), (byte)0xFF);
                                    FUN_800237cc((int)puVar13, uVar20, 0x45);
                                }
                            }
                            FUN_80017fe0(iVar19, 0x60u);
                            if (-1 < ((int)(U32(0x80094550 + (uint)(iVar19 * 4)))))
                            {
                                piVar17 = Enderecos.g_weapons + ((U32(0x80094550 + (uint)(iVar19 * 4))) * 9u) * 4;
                                iVar14 = S32(piVar17);
                                if (iVar14 == 0x256)
                                {
                                    iVar14 = (int)(S8((uint)(((int)puVar13) + 0x7E)));
                                    if (((iVar14 != -1) && (((U32(Enderecos.g_weapons + (uint)((iVar14 * 9) * 4))) - 0x1F3u) < 5u)) && (((short)(U16(0x8009A3DE + (uint)((iVar14 * 0x12) * 2)))) < 5))
                                    {
                                        W16(0x8009A3DE + (uint)((iVar14 * 0x12) * 2), (ushort)5);
                                        FUN_80056670(0x1C, 0xFF, 0x1800);
                                        W32(piVar17, 0xFFFFFFFFu);
                                    }
                                }
                                else if ((((uint)iVar14 - 0x24Bu) < 0xAu) && (0 < (S16((uint)(((int)puVar13) + 0x42)))))
                                {
                                    if (iVar14 == 0x24B)
                                    {
                                        W16((uint)(((int)puVar13) + 0x42), (S16((uint)(((int)puVar13) + 0x42))) + 0xA0);
                                    }
                                    if (iVar14 == 0x24C)
                                    {
                                        W16((uint)(((int)puVar13) + 0x42), (S16((uint)(((int)puVar13) + 0x42))) + 0x80);
                                    }
                                    if (iVar14 == 0x24D)
                                    {
                                        W16((uint)(((int)puVar13) + 0x42), (S16((uint)(((int)puVar13) + 0x42))) + 0x60);
                                    }
                                    if (iVar14 == 0x24F)
                                    {
                                        W16((uint)(((int)puVar13) + 0x42), (S16((uint)(((int)puVar13) + 0x42))) + 0x40);
                                    }
                                    if (iVar14 == 0x24E)
                                    {
                                        W16((uint)(((int)puVar13) + 0x42), (S16((uint)(((int)puVar13) + 0x42))) + 0x40);
                                    }
                                    if ((((uint)iVar14 - 0x251u) < 2u) || (((uint)iVar14 - 0x253u) < 2u))
                                    {
                                        W32(0x80094030 + (uint)(iVar19 * 4), (uint)((iVar14 + -0x250) * 0x1F4) + (U32(0x80094030 + (uint)(iVar19 * 4))));
                                        refresh_score((uint)iVar19);
                                    }
                                    W32(piVar17, 0xFFFFFFFFu);
                                    FUN_80056670(0x2E, 0xFF, 0x1C00);
                                    if (S16(puVar13 + 18 * 4) <= (S16((uint)(((int)puVar13) + 0x42))))
                                    {
                                        W16((uint)(((int)puVar13) + 0x42), S16(puVar13 + 18 * 4) + -4);
                                    }
                                }
                            }
                            local_f8 = get_pad_data_nt((int)(U32(Enderecos.pad_ids + (uint)(iVar19 * 4))));
                            if (((0 < S32(0x80093E04)) || ((S32(0x80093D5C) == 1) && (S32(0x80093DD0) < 0x3C))) || ((S32(Enderecos.g_level) == 4) && (S32(0x80093DD0) < 0x294)))
                            {
                                local_f8 = 0u;
                                W32(Enderecos.analog_y, 0u);
                                W32(Enderecos.analog_x, 0u);
                            }
                            uVar15 = local_f8 & 0xF0u;
                            iVar14 = FUN_8002371c((int)puVar13);
                            if ((((((((iVar14 == 0x93) || (((uint)iVar14 - 0x95u) < 2u)) || (((uint)iVar14 - 0xB1u) < 2u)) || (((iVar14 == 0xB3) || (iVar14 == 0x76)) || ((iVar14 == 0x79) || ((((uint)iVar14 - 0x7Bu) < 2u) || (iVar14 == 0x7E))))) || (((uint)iVar14 - 0x42u) < 2u)) || ((((((iVar14 == 0x41) || (iVar14 == 0x5C)) || (iVar14 == 0x22)) || ((iVar14 == 0x29) || (((uint)iVar14 - 3u) < 2u))) || (iVar14 == 0x21)) || ((((uint)iVar14 - 0xAAu) < 2u) || (iVar14 == 0xAD)))) || ((((uint)iVar14 - 0xB4u) < 2u) || (((((uint)iVar14 - 0xB6u) < 2u) || (((uint)iVar14 - 0xB8u) < 2u)) || (iVar14 == 0xBA)))) || (((((uint)iVar14 - 0x82u) < 2u) || ((S8((uint)(((int)puVar13) + 0x7A))) != -1)) || ((S16((uint)(((int)puVar13) + 0x42))) < 1)))
                            {
                                local_d8 = 1;
                            }
                            else
                            {
                                local_d8 = 0;
                            }
                            if (iVar14 == 0xA9)
                            {
                                local_d8 = 0;
                            }
                            local_e0 = (sbyte)0;
                            local_e8 = (sbyte)0;
                            uVar10 = (uint)(U16((uint)(((int)puVar13) + 0x3E)));
                            if (S8(0x80094114) == 0x16)
                            {
                                if ((S32(Enderecos.analog_x) == 0) && (S32(Enderecos.analog_y) == 0))
                                {
                                    local_f8 = local_f8 & 0xFFFFFF0Fu;
                                    uVar15 = 0u;
                                    goto LAB_800248b4;
                                }
                                local_f8 = local_f8 | 0xF0u;
                                uVar15 = 0xF0u;
                                iVar2 = FUN_8001614c(0, 0, S32(Enderecos.analog_x), -S32(Enderecos.analog_y));
                                uVar10 = (uint)U16(0x80093D34) + (uint)iVar2;
                                goto LAB_8002481c;
                            }
                            if (uVar15 == 0u)
                            {
                                goto LAB_800248b4;
                            }
                            if (uVar15 == 0x10u)
                            {
                                uVar10 = 0xFFFF8000u;
                            }
                            if (uVar15 == 0x30u)
                            {
                                uVar10 = 0x6000u;
                            }
                            if (uVar15 == 0x20u)
                            {
                                uVar10 = 0x4000u;
                            }
                            if (uVar15 == 0x60u)
                            {
                                uVar10 = 0x2000u;
                            }
                            if (uVar15 == 0x40u)
                            {
                                uVar10 = 0u;
                            }
                            if (uVar15 == 0xC0u)
                            {
                                uVar10 = 0xFFFFE000u;
                            }
                            if (uVar15 == 0x80u)
                            {
                                uVar10 = 0xFFFFC000u;
                            }
                            if (uVar15 == 0x90u)
                            {
                                uVar10 = 0xFFFFA000u;
                            }
                            uVar10 = uVar10 + (uint)U16(0x80093D34);
                        LAB_8002481c:
                            iVar2 = (int)((uint)U16(puVar13 + 14 * 4) * 0x20u - uVar10);
                            if ((((uint)iVar2 + 0x1FFFu) & 0xFFFFu) < 0x3FFFu)
                            {
                                local_e0 = (sbyte)1;
                            }
                            if ((((uint)iVar2 - 0x6001u) & 0xFFFFu) < 0x3FFFu)
                            {
                                local_e8 = (sbyte)1;
                            }
                            iVar2 = (int)U32(puVar13 + 3 * 4);
                            if (((iVar2 == 0x93) || (((uint)iVar2 - 0x95u) < 2u)) || (iVar2 == 0xA6))
                            {
                                uVar10 = U16(puVar13 + 0x3E);
                            }
                            if ((iVar14 == 0x9E) && ((int)U32(puVar13 + 1 * 4) < 8))
                            {
                                uVar10 = U16(puVar13 + 0x3E);
                            }
                        LAB_800248b4:
                            if (local_d8 == 0)
                            {
                                if ((local_e8 == 0) || (iVar14 != 0x45))
                                {
                                    W16((uint)(((int)puVar13) + 0x3E), (short)uVar10);
                                    iVar2 = ((int)((uVar10 + (((uint)U16(puVar13 + 14 * 4)) * 0xFFFFFFE0u)) * 0x10000u)) >> 0x17;
                                    iVar14 = iVar2 << 0x10;
                                    if (0x80 < iVar2)
                                    {
                                        iVar2 = 0x80;
                                        iVar14 = 0x800000;
                                    }
                                    sVar9 = (short)iVar2;
                                    iVar2 = iVar2 << 0x10;
                                    if ((iVar14 >> 0x10) < -0x80)
                                    {
                                        sVar9 = (short)-0x80;
                                        iVar2 = -0x800000;
                                    }
                                    if ((iVar2 == 0) && (uVar15 != 0u))
                                    {
                                        sVar9 = (short)(sVar9 + 1);
                                    }
                                    if (uVar15 != 0u)
                                    {
                                        W16(puVar13 + 14 * 4, (sVar9 + S16(puVar13 + 14 * 4)) & 0x7FF);
                                    }
                                }
                            }
                            else
                            {
                                local_f8 = local_f8 & 0xFFFFFF0Fu;
                            }
                            FUN_8005f8f0(iVar19, (~(U32(0x80093FF8 + (uint)(iVar19 * 4)))) & local_f8);
                            FUN_8005fa58(iVar19, local_f8);
                            if (S32(0x800941B8) != 0)
                            {
                                iVar14 = iVar19 * 6;
                                W8(0x80094103 + (uint)iVar14, (byte)0);
                                W8(0x80094102 + (uint)iVar14, (byte)0);
                                W8(0x80094100 + (uint)iVar14, (byte)0);
                            }
                            FUN_80049864(iVar19);
                            if ((local_f0 != -1) || (local_d8 != 0))
                            {
                                W32(0x80094110, 0u);
                                W32(0x80094118, 0u);
                            }
                            if ((S32(0x80094118) != 0) && (((ushort)((uint)U16(0x8009483C) + 0x1FFFu)) < 0x3FFF))
                            {
                                W16(puVar13 + 14 * 4, (S16(puVar13 + 14 * 4) + ((short)((sbyte)(U16(0x8009483C) >> 8)))) & 0x7FF);
                            }
                            if ((S32(0x80094110) != 0) && (((ushort)((uint)U16(0x8009410C) + 0x1FFFu)) < 0x3FFF))
                            {
                                W16(puVar13 + 14 * 4, (S16(puVar13 + 14 * 4) + ((short)((sbyte)(U16(0x8009410C) >> 8)))) & 0x7FF);
                            }
                            if (((local_f8 & 0xF0u) != 0u) && ((iVar14 = FUN_8002371c((int)puVar13)) == 0x45))
                            {
                                if ((U8(0x80094105 + (uint)(iVar19 * 6))) == 0)
                                {
                                    W32(puVar13 + 3 * 4, 0x52u);
                                    if (local_e8 == 1)
                                    {
                                        FUN_800237cc((int)puVar13, uVar20, 0x5C);
                                    }
                                    else
                                    {
                                        iVar14 = (int)FUN_8001a07c(iVar19);
                                        if (iVar14 == 0)
                                        {
                                            FUN_800237cc((int)puVar13, uVar20, 0x52);
                                            if ((iVar22 == 0) || (iVar22 == 2))
                                            {
                                                uVar15 = 0u;
                                                do
                                                {
                                                    FUN_80011a50((int)U32(0x80081720 + (uint)(iVar22 * 4)), puVar13, (int)(0x800BA210 + (uint)(iVar19 * 0x1F8)));
                                                    uVar15 = uVar15 + 1u;
                                                } while ((int)uVar15 < 0xC);
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    W32(puVar13 + 3 * 4, 0x57u);
                                    iVar14 = (int)FUN_8001a07c(iVar19);
                                    if (iVar14 == 0)
                                    {
                                        W32(puVar13 + 3 * 4, 0x45u);
                                        FUN_800237cc((int)puVar13, uVar20, 0x57);
                                        iVar14 = FUN_8002371c((int)puVar13);
                                        if (iVar14 != 0x57)
                                        {
                                            FUN_800237cc((int)puVar13, uVar20, 0x52);
                                        }
                                    }
                                }
                            }
                            iVar14 = FUN_8002371c((int)puVar13);
                            if ((S16((uint)(((int)puVar13) + 0x62))) != 0)
                            {
                                if ((iVar22 == 0) || ((iVar22 == 3) && (U32(puVar13 + 3 * 4) == 0x27u)))
                                {
                                    uVar15 = 4u;
                                }
                                else if ((iVar22 == 1) || (iVar22 == 3))
                                {
                                    uVar15 = 5u;
                                }
                                else if (iVar22 == 2)
                                {
                                    uVar15 = 3u;
                                }
                                FUN_80057ce4((uint)iVar19, uVar15);
                                W16((uint)(((int)puVar13) + 0x62), (S16((uint)(((int)puVar13) + 0x62))) + (S16(0x8007AF04 + (uint)(S16(puVar13 + 25 * 4) * 4))));
                            }
                            if (local_f0 == -1)
                            {
                                if ((S8(puVar13 + 0x7E) != -1) && ((U8(0x80094103 + (uint)(iVar19 * 6)) != 0) || (U8(0x80094102 + (uint)(iVar19 * 6)) != 0)) && ((iVar2 = FUN_8002371c((int)puVar13)) == 0x45))
                                {
                                    if (U32(puVar13 + 3 * 4) == 0x46u)
                                    {
                                        FUN_8005fb00(iVar19);
                                        uVar7 = 0xA1u;
                                    }
                                    else
                                    {
                                        FUN_8005fb00(iVar19);
                                        uVar7 = 0x9Fu;
                                    }
                                    FUN_800237cc((int)puVar13, uVar20, (int)uVar7);
                                }
                                if ((local_f0 == -1) && (S8(puVar13 + 0x7D) != -1) && ((U8(0x80094103 + (uint)(iVar19 * 6)) != 0) || (U8(0x80094102 + (uint)(iVar19 * 6)) != 0)) && ((iVar2 = FUN_8002371c((int)puVar13)) == 0x45))
                                {
                                    if (U32(puVar13 + 3 * 4) == 0x4Eu)
                                    {
                                        FUN_8005fb00(iVar19);
                                        uVar7 = 0xA3u;
                                    }
                                    else
                                    {
                                        FUN_8005fb00(iVar19);
                                        FUN_80017e30(iVar19);
                                        uVar7 = 0x45u;
                                    }
                                    FUN_800237cc((int)puVar13, uVar20, (int)uVar7);
                                }
                            }
                            if (((U8(0x80094101 + (uint)(iVar19 * 6))) != 0) && (((iVar14 == 0x45) || (iVar14 == 0x52)) || (iVar14 == 0x57)))
                            {
                                uVar15 = (uint)(S8((uint)(((unchecked((int)0x800B4394u)) + (iVar19 * 0xF4)) + 2)));
                                if ((uVar15 == 0xFFFFFFFFu) || (((int)(U32(Enderecos.g_weapons + (uVar15 * 9u) * 4))) < 0x20A))
                                {
                                    uVar15 = (uint)(S8((uint)(((unchecked((int)0x800B4394u)) + (iVar19 * 0xF4)) + 1)));
                                    if ((uVar15 == 0xFFFFFFFFu) || (((int)(U32(Enderecos.g_weapons + (uVar15 * 9u) * 4))) < 0x20A))
                                    {
                                        if ((U8(0x80094100 + (uint)(iVar19 * 6))) == 0)
                                        {
                                            if (U8(0x80094102 + (uint)(iVar19 * 6)) == 0)
                                            {
                                                if ((iVar14 == 0x57) || (U32(puVar13 + 3 * 4) == 0x57u))
                                                {
                                                    goto LAB_80024fe8;
                                                }
                                                W32(puVar13 + 9 * 4, 0u);
                                                uVar7 = 0x9Eu;
                                            }
                                            else
                                            {
                                                iVar2 = (int)FUN_8001a068((int)uVar20, 0x27);
                                                if (iVar2 == 0)
                                                {
                                                    goto LAB_80024ff4;
                                                }
                                                uVar7 = 0x27u;
                                            }
                                            FUN_800237cc((int)puVar13, uVar20, (int)uVar7);
                                        LAB_80024fe8:
                                            FUN_8005fb00(iVar19);
                                            goto LAB_80024ff4;
                                        }
                                        if ((S16((uint)(((int)puVar13) + 0x42))) < 0x21)
                                        {
                                            goto LAB_80024ff4;
                                        }
                                        W16((uint)(((int)puVar13) + 0x42), (S16((uint)(((int)puVar13) + 0x42))) + -0x20);
                                        W8((uint)(((int)puVar13) + 0x7F), (byte)0);
                                        FUN_80056670(0x2E, 0xFF, 0x1800);
                                        FUN_800237cc((int)puVar13, uVar20, 0x21);
                                    }
                                    FUN_8005fb00(iVar19);
                                    FUN_80017e30(iVar19);
                                }
                                else
                                {
                                    FUN_8005fb00(iVar19);
                                    FUN_800237cc((int)puVar13, uVar20, 0xA1);
                                }
                            }
                        LAB_80024ff4:
                            if ((U8(0x80094102 + (uint)(iVar19 * 6))) != 0)
                            {
                                if ((iVar14 == 0x45) || (iVar14 == 0x52))
                                {
                                    if ((U8(0x80094100 + (uint)(iVar19 * 6))) == 0)
                                    {
                                        if (S32(0x80094118) == 1)
                                        {
                                            uVar15 = U32(0x800B4324 + (uint)((S32(0x80094010) * 0x3D) * 4));
                                        }
                                        iVar2 = FUN_80023fd0(S16(0x800802D0 + (uint)(S16(puVar13 + 14 * 4) * 2)) * 0x200 + S32(puVar13 + 10 * 4), S32(puVar13 + 12 * 4) - S16(0x800806D0 + (uint)(S16(puVar13 + 14 * 4) * 2)) * 0x200);
                                        if (iVar2 == 0)
                                        {
                                            if ((S32(0x80094118) == 1) && (((ushort)((uint)U16(0x8009483C) + 0x3FFFu)) < 0x7FFF))
                                            {
                                                uVar7 = 0x1Cu;
                                                if ((2u <= uVar15 - 0xFCu) && (1u < uVar15 - 0xEDu))
                                                {
                                                    uVar7 = 0x1Au;
                                                    if (uVar15 == 0xEFu)
                                                    {
                                                        uVar7 = 0x1Cu;
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                uVar7 = 0x1Au;
                                            }
                                        }
                                        else
                                        {
                                            uVar7 = 0x1Cu;
                                        }
                                    }
                                    else
                                    {
                                        uVar7 = 0x1Cu;
                                    }
                                }
                                else
                                {
                                    if ((iVar14 != 0x1A) || ((U32(puVar13 + 7 * 4) & 0x200u) == 0u))
                                    {
                                        goto LAB_800251a4;
                                    }
                                    uVar7 = 0x1Bu;
                                }
                                FUN_800237cc((int)puVar13, uVar20, (int)uVar7);
                                FUN_8005fb00(iVar19);
                            }
                        LAB_800251a4:
                            if ((U8(0x80094100 + (uint)(iVar19 * 6))) != 0)
                            {
                                if (iVar14 == 0x57)
                                {
                                    FUN_800237cc((int)puVar13, uVar20, 0x43);
                                }
                                else
                                {
                                    if ((iVar14 != 0x45) && (iVar14 != 0x52))
                                    {
                                        if ((iVar14 == 0) && ((U32(puVar13 + 7 * 4) & 0x200u) != 0u))
                                        {
                                            uVar7 = 1u;
                                        }
                                        else if ((iVar14 == 1) && ((U32(puVar13 + 7 * 4) & 0x200u) != 0u))
                                        {
                                            uVar7 = 2u;
                                        }
                                        else if ((iVar14 == 0x23) && (((U32(puVar13 + 7 * 4) & 0x200u) != 0u) && ((S8((uint)(((int)puVar13) + 0x7E))) != -1)))
                                        {
                                            uVar7 = 0x25u;
                                        }
                                        else if ((iVar14 == 0x25) && (((U32(puVar13 + 7 * 4) & 0x200u) != 0u) && ((S8((uint)(((int)puVar13) + 0x7E))) != -1)))
                                        {
                                            uVar7 = 0x26u;
                                        }
                                        else
                                        {
                                            if ((iVar14 != 0x2B) || (((U32(puVar13 + 7 * 4) & 0x200u) == 0u) || ((S8((uint)(((int)puVar13) + 0x7E))) == -1)))
                                            {
                                                goto LAB_80025808;
                                            }
                                            uVar7 = 0x2Cu;
                                        }
                                        goto LAB_800257f4;
                                    }
                                    FUN_80017fe0(iVar19, 0x60u);
                                    if (((U16((uint)(((int)puVar13) + 0x66))) & 0xF) == 0)
                                    {
                                        if (((U32(puVar13 + 31 * 4) & 0xFFFF00u) == 0xFFFF00u) && ((uVar15 = U32(0x80094550 + (uint)(iVar19 * 4))) != 0xFFFFFFFFu))
                                        {
                                            iVar2 = (int)(U32(Enderecos.g_weapons + (uVar15 * 9u) * 4));
                                            W8((uint)(((int)puVar13) + 0x83), (sbyte)uVar15);
                                            if (0xBu < ((uint)iVar2 - 0x24Au))
                                            {
                                                if (iVar2 < 0x20A)
                                                {
                                                    if (((uint)iVar2 - 0x1FAu) < 2u)
                                                    {
                                                        uVar7 = 0x7Bu;
                                                    }
                                                    else if (iVar2 == 0x203)
                                                    {
                                                        uVar7 = 0x7Eu;
                                                    }
                                                    else if (iVar2 == 0x1F8)
                                                    {
                                                        uVar7 = 0x80u;
                                                    }
                                                    else
                                                    {
                                                        uVar7 = 0x76u;
                                                    }
                                                }
                                                else
                                                {
                                                    uVar7 = 0x79u;
                                                }
                                                goto LAB_800257f4;
                                            }
                                        }
                                        else
                                        {
                                            iVar2 = (int)(S8((uint)(((int)puVar13) + 0x7E)));
                                            if (iVar2 == -1)
                                            {
                                                iVar2 = (int)(S8((uint)(((int)puVar13) + 0x7D)));
                                                if (iVar2 == -1)
                                                {
                                                    if (S32(0x80094118) == 1)
                                                    {
                                                        uVar15 = U32(0x800B4324 + (uint)((S32(0x80094010) * 0x3D) * 4));
                                                    }
                                                    iVar2 = FUN_80023fd0(S16(0x800802D0 + (uint)(S16(puVar13 + 14 * 4) * 2)) * 0x200 + S32(puVar13 + 10 * 4), S32(puVar13 + 12 * 4) - S16(0x800806D0 + (uint)(S16(puVar13 + 14 * 4) * 2)) * 0x200);
                                                    if (iVar2 == 0)
                                                    {
                                                        if ((S32(0x80094118) == 1) && (((ushort)((uint)U16(0x8009483C) + 0x3FFFu)) < 0x7FFF))
                                                        {
                                                            uVar7 = 0x1Cu;
                                                            if ((2u <= uVar15 - 0xFCu) && (1u < uVar15 - 0xEDu))
                                                            {
                                                                uVar7 = 0u;
                                                                if (uVar15 == 0xEFu)
                                                                {
                                                                    uVar7 = 0x1Cu;
                                                                }
                                                            }
                                                        }
                                                        else
                                                        {
                                                            uVar7 = 0u;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        uVar7 = 0x1Cu;
                                                    }
                                                }
                                                else
                                                {
                                                    psVar11 = Enderecos.g_weapons + (uint)((iVar2 * 9) * 4);
                                                    if (S16(psVar11) == 0x203)
                                                    {
                                                        sVar9 = (short)(U16(0x8009A3DE + (uint)((iVar2 * 0x12) * 2)));
                                                        goto joined_r0x800253d8;
                                                    }
                                                    if (S16(psVar11) == 0x1F8)
                                                    {
                                                        if (((short)(U16(0x8009A3DE + (uint)((iVar2 * 0x12) * 2)))) < 1)
                                                        {
                                                            goto LAB_800255bc;
                                                        }
                                                        W16(0x8009A3DE + (uint)((iVar2 * 0x12) * 2), (U16(0x8009A3DE + (uint)((iVar2 * 0x12) * 2))) + -1);
                                                        FUN_80030440(iVar19);
                                                        uVar7 = 0xC4u;
                                                    }
                                                    else
                                                    {
                                                        uVar7 = 0x23u;
                                                    }
                                                }
                                                goto LAB_800257f4;
                                            }
                                            else
                                            {
                                                psVar11 = Enderecos.g_weapons + (uint)((iVar2 * 9) * 4);
                                                sVar9 = S16(psVar11);
                                                iVar3 = (int)sVar9;
                                                if (0x209 < iVar3)
                                                {
                                                    uVar7 = 0xA1u;
                                                    goto LAB_800257f4;
                                                }
                                                if ((((uint)iVar3 - 0x1F0u) & 0xFFFFu) < 2u)
                                                {
                                                    FUN_800237cc((int)puVar13, uVar20, 0x9F);
                                                    if ((U16(0x8009A3DE + (uint)((iVar2 * 0x12) * 2))) == 0)
                                                    {
                                                        W16(0x8009A3DE + (uint)((iVar2 * 0x12) * 2), (ushort)0x10E);
                                                        FUN_80031a28(iVar19, 0x241u);
                                                    }
                                                    goto LAB_800257fc;
                                                }
                                                if (sVar9 == 0x201)
                                                {
                                                    uVar7 = 0x9Fu;
                                                    goto LAB_800257f4;
                                                }
                                                if (sVar9 == 0x203)
                                                {
                                                    sVar9 = (short)(U16(0x8009A3DE + (uint)((iVar2 * 0x12) * 2)));
                                                    goto joined_r0x800253d8;
                                                }
                                                if ((((uint)iVar3 - 0x1F3u) & 0xFFFFu) < 5u)
                                                {
                                                    if (0 < ((short)(U16(0x8009A3DE + (uint)((iVar2 * 0x12) * 2)))))
                                                    {
                                                        W16(0x8009A3DE + (uint)((iVar2 * 0x12) * 2), (U16(0x8009A3DE + (uint)((iVar2 * 0x12) * 2))) + -1);
                                                        FUN_80030440(iVar19);
                                                        uVar7 = 0xC0u;
                                                        goto LAB_800257f4;
                                                    }
                                                    goto LAB_800255bc;
                                                }
                                                else
                                                {
                                                    if (sVar9 != 0x1F9)
                                                    {
                                                        if (((((((uint)iVar3 - 0x1E6u) & 0xFFFFu) < 3u) || (sVar9 == 0x1DF)) || (sVar9 == 0x1E1)) || (sVar9 == 0x1E3))
                                                        {
                                                            uVar7 = 0x2Bu;
                                                        }
                                                        else
                                                        {
                                                            if ((((uint)iVar3 - 0x1FAu) & 0xFFFFu) < 2u)
                                                            {
                                                                if (((short)(U16(0x8009A3DE + (uint)((iVar2 * 0x12) * 2)))) < 1)
                                                                {
                                                                    goto LAB_800255bc;
                                                                }
                                                                W16(0x8009A3DE + (uint)((iVar2 * 0x12) * 2), (U16(0x8009A3DE + (uint)((iVar2 * 0x12) * 2))) + -1);
                                                                FUN_800237cc((int)puVar13, uVar20, 0xC3);
                                                                FUN_800301cc(iVar19);
                                                                goto LAB_800257fc;
                                                            }
                                                            uVar7 = 0x23u;
                                                        }
                                                        goto LAB_800257f4;
                                                    }
                                                    if (((short)(U16(0x8009A3DE + (uint)((iVar2 * 0x12) * 2)))) < 1)
                                                    {
                                                        goto LAB_800255bc;
                                                    }
                                                    W16(0x8009A3DE + (uint)((iVar2 * 0x12) * 2), (U16(0x8009A3DE + (uint)((iVar2 * 0x12) * 2))) + -1);
                                                    FUN_800301cc(iVar19);
                                                    FUN_800237cc((int)puVar13, uVar20, 0xC0);
                                                    W16(puVar13 + 21 * 4, (ushort)1);
                                                }
                                            }
                                            goto LAB_800257fc;
                                        }
                                    }
                                    else
                                    {
                                        iVar2 = (int)(FUN_8001a068((int)uVar20, 0x82));
                                        if (iVar2 != 0)
                                        {
                                            FUN_80017e30(iVar19);
                                            FUN_800237cc((int)puVar13, uVar20, 0x82);
                                        }
                                    }
                                }
                            }
                            goto LAB_80025808;
                        joined_r0x800253d8:
                            if (sVar9 < 1)
                            {
                                goto LAB_800255bc;
                            }
                            W16(psVar11 + 11 * 2, sVar9 + -1);
                            FUN_800237cc((int)puVar13, uVar20, 0xC1);
                            FUN_80030310(iVar19);
                            goto LAB_800257fc;
                        LAB_800255bc:
                            FUN_80056670(0x1A, 0xFF, 0x1800);
                            goto LAB_800257fc;
                        LAB_800257f4:
                            FUN_800237cc((int)puVar13, uVar20, (int)uVar7);
                        LAB_800257fc:
                            FUN_8005fb00(iVar19);
                        LAB_80025808:
                            if ((U8(0x80094103 + (uint)(iVar19 * 6))) != 0)
                            {
                                if (iVar14 == 0x45)
                                {
                                    FUN_8005fb00(iVar19);
                                    uVar7 = 0x18u;
                                }
                                else
                                {
                                    if ((iVar14 != 0x18) || ((U32(puVar13 + 7 * 4) & 0x200u) == 0u))
                                    {
                                        goto LAB_80025880;
                                    }
                                    FUN_8005fb00(iVar19);
                                    uVar7 = 0x19u;
                                }
                                FUN_800237cc((int)puVar13, uVar20, (int)uVar7);
                            }
                        LAB_80025880:
                            iVar14 = (int)U32(puVar13 + 3 * 4);
                            uVar10 = U32(puVar13 + 7 * 4);
                            if ((uVar10 & 0x800u) != 0u)
                            {
                                W16((uint)(((int)puVar13) + 0x52), (ushort)0);
                            }
                            if ((((uVar10 & 1u) != 0u) && ((iVar2 = FUN_8001ced0((uint)iVar19, 1)) == 1)) && ((iVar22 == 0) || (((iVar22 == 1) || (iVar22 == 2)) || (iVar22 == 3))))
                            {
                                FUN_80056670(0x2B, 0xFF, 0x1800);
                            }
                            if (((uVar10 & 0x20u) != 0u) && ((iVar2 = FUN_8001ced0((uint)iVar19, 6)) == 1))
                            {
                                if (iVar22 == 0)
                                {
                                    if (iVar14 == 0x18)
                                    {
                                        uVar7 = 0x21u;
                                        goto LAB_80025990;
                                    }
                                }
                                else if (iVar22 == 1)
                                {
                                    if (iVar14 == 0x18)
                                    {
                                        uVar7 = 0x39u;
                                        goto LAB_80025990;
                                    }
                                }
                                else if (iVar22 == 2)
                                {
                                    if (iVar14 == 0x18)
                                    {
                                        FUN_80056670(0x4C, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0x42)
                                    {
                                        uVar7 = 0x4Du;
                                        goto LAB_80025990;
                                    }
                                }
                                else if ((iVar22 == 3) && (iVar14 == 0x18))
                                {
                                    uVar7 = 0x5Du;
                                    goto LAB_80025990;
                                }
                                goto LAB_8002599c;
                            LAB_80025990:
                                FUN_80056670((int)uVar7, 0xFF, 0x1800);
                            }
                        LAB_8002599c:
                            if (((uVar10 & 0x40u) != 0u) && ((iVar2 = FUN_8001ced0((uint)iVar19, 7)) == 1))
                            {
                                if (iVar22 == 0)
                                {
                                    if (iVar14 == 0x19)
                                    {
                                        uVar7 = 0x22u;
                                        goto LAB_80025a60;
                                    }
                                }
                                else if (iVar22 == 1)
                                {
                                    if (iVar14 == 0x19)
                                    {
                                        uVar7 = 0x3Au;
                                        goto LAB_80025a60;
                                    }
                                }
                                else if (iVar22 == 2)
                                {
                                    if (iVar14 == 0x19)
                                    {
                                        FUN_80056670(0x4D, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0x42)
                                    {
                                        uVar7 = 0x4Du;
                                        goto LAB_80025a60;
                                    }
                                }
                                else if (iVar22 == 3)
                                {
                                    if (iVar14 == 0x19)
                                    {
                                        FUN_80056670(0x5E, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 2)
                                    {
                                        uVar7 = 0x5Fu;
                                        goto LAB_80025a60;
                                    }
                                }
                                goto LAB_80025a6c;
                            LAB_80025a60:
                                FUN_80056670((int)uVar7, 0xFF, 0x1800);
                            }
                        LAB_80025a6c:
                            if (((uVar10 & 2u) != 0u) && ((iVar2 = FUN_8001ced0((uint)iVar19, 2)) == 1))
                            {
                                if (iVar22 == 0)
                                {
                                    if (iVar14 == 1)
                                    {
                                        FUN_80056670(0x22, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0xB)
                                    {
                                        FUN_80056670(0x2C, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0x18)
                                    {
                                        FUN_80056670(0x21, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0x19)
                                    {
                                        uVar7 = 0x23u;
                                        goto LAB_80025c74;
                                    }
                                }
                                else if (iVar22 == 1)
                                {
                                    if (iVar14 == 1)
                                    {
                                        FUN_80056670(0x3A, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0xB)
                                    {
                                        FUN_80056670(0x39, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0x18)
                                    {
                                        FUN_80056670(0x39, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0x19)
                                    {
                                        uVar7 = 0x3Bu;
                                        goto LAB_80025c74;
                                    }
                                }
                                else if (iVar22 == 2)
                                {
                                    if (iVar14 == 1)
                                    {
                                        FUN_80056670(0x4D, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0xB)
                                    {
                                        FUN_80056670(0x4C, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0x18)
                                    {
                                        FUN_80056670(0x4C, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0x19)
                                    {
                                        FUN_80056670(0x4E, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0x42)
                                    {
                                        uVar7 = 0x4Du;
                                        goto LAB_80025c74;
                                    }
                                }
                                else if (iVar22 == 3)
                                {
                                    if (iVar14 == 1)
                                    {
                                        FUN_80056670(0x5E, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0xB)
                                    {
                                        FUN_80056670(0x5D, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0x18)
                                    {
                                        FUN_80056670(0x5D, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0x19)
                                    {
                                        FUN_80056670(0x5F, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0xF)
                                    {
                                        uVar7 = 0x5Eu;
                                        goto LAB_80025c74;
                                    }
                                }
                                goto LAB_80025c80;
                            LAB_80025c74:
                                FUN_80056670((int)uVar7, 0xFF, 0x1800);
                            }
                        LAB_80025c80:
                            if (((uVar10 & 4u) != 0u) && ((iVar2 = FUN_8001ced0((uint)iVar19, 3)) == 1))
                            {
                                if (iVar22 == 0)
                                {
                                    if (iVar14 == 0)
                                    {
                                        FUN_80056670(0x21, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 2)
                                    {
                                        FUN_80056670(0x23, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0x19)
                                    {
                                        uVar7 = 0x22u;
                                        goto LAB_80025e50;
                                    }
                                }
                                else if (iVar22 == 1)
                                {
                                    if (iVar14 == 0)
                                    {
                                        FUN_80056670(0x39, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 2)
                                    {
                                        FUN_80056670(0x3B, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0x19)
                                    {
                                        FUN_80056670(0x3A, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0x14)
                                    {
                                        FUN_80056670(0x39, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0x15)
                                    {
                                        uVar7 = 0x3Au;
                                        goto LAB_80025e50;
                                    }
                                }
                                else if (iVar22 == 2)
                                {
                                    if (iVar14 == 0)
                                    {
                                        FUN_80056670(0x4C, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 2)
                                    {
                                        FUN_80056670(0x4E, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0x19)
                                    {
                                        FUN_80056670(0x4D, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0x42)
                                    {
                                        uVar7 = 0x4Du;
                                        goto LAB_80025e50;
                                    }
                                }
                                else if (iVar22 == 3)
                                {
                                    if (iVar14 == 0)
                                    {
                                        FUN_80056670(0x5D, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 2)
                                    {
                                        FUN_80056670(0x5F, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0x19)
                                    {
                                        FUN_80056670(0x5E, 0xFF, 0x1800);
                                    }
                                    if (iVar14 == 0xE)
                                    {
                                        uVar7 = 0x5Du;
                                        goto LAB_80025e50;
                                    }
                                }
                                goto LAB_80025e5c;
                            LAB_80025e50:
                                FUN_80056670((int)uVar7, 0xFF, 0x1800);
                            }
                        LAB_80025e5c:
                            if (((uVar10 & 8u) != 0u) && ((iVar2 = FUN_8001ced0((uint)iVar19, 4)) == 1))
                            {
                                if (iVar22 == 0)
                                {
                                    uVar7 = 0x25u;
                                    if (iVar14 == 0x1A)
                                    {
                                        uVar7 = 0x24u;
                                    }
                                }
                                else
                                {
                                    if (iVar22 != 1)
                                    {
                                        if (iVar22 == 2)
                                        {
                                            uVar7 = 0x24u;
                                            goto LAB_80025ebc;
                                        }
                                        if (iVar22 != 3)
                                        {
                                            goto LAB_80025ecc;
                                        }
                                    }
                                    uVar7 = 0x3Cu;
                                }
                            LAB_80025ebc:
                                FUN_80056670((int)uVar7, 0xFF, 0x1800);
                            }
                        LAB_80025ecc:
                            if (((uVar10 & 0x10u) != 0u) && ((iVar14 = FUN_8001ced0((uint)iVar19, 5)) == 1))
                            {
                                if (iVar22 == 0)
                                {
                                    uVar7 = 0x25u;
                                }
                                else
                                {
                                    if (iVar22 != 1)
                                    {
                                        if (iVar22 == 2)
                                        {
                                            uVar7 = 0x25u;
                                            goto LAB_80025f1c;
                                        }
                                        if (iVar22 != 3)
                                        {
                                            goto LAB_80025f2c;
                                        }
                                    }
                                    uVar7 = 0x3Du;
                                }
                            LAB_80025f1c:
                                FUN_80056670((int)uVar7, 0xFF, 0x1800);
                            }
                        LAB_80025f2c:
                            if (((uVar10 & 0x80u) != 0u) && ((iVar14 = FUN_8001ced0((uint)iVar19, 8)) == 1))
                            {
                                if ((iVar22 == 0) && (U32(puVar13 + 3 * 4) == 0x28u))
                                {
                                    FUN_80056670(0x2D, 0xFF, 0x1800);
                                }
                                if ((iVar22 == 1) && (U32(puVar13 + 3 * 4) == 0x28u))
                                {
                                    FUN_80056670(0x2D, 0xFF, 0x1800);
                                }
                                if ((iVar22 == 2) && (U32(puVar13 + 3 * 4) == 0x28u))
                                {
                                    FUN_80056670(0x2D, 0xFF, 0x1800);
                                }
                                if ((iVar22 == 3) && (U32(puVar13 + 3 * 4) == 0x28u))
                                {
                                    FUN_80056670(0x2D, 0xFF, 0x1800);
                                }
                            }
                            if ((uVar10 & 0x100u) != 0u)
                            {
                                FUN_8001ced0((uint)iVar19, 9u);
                            }
                            if ((uVar10 & 0x400u) != 0u)
                            {
                                iVar14 = FUN_8001d10c((uint)iVar19, 0);
                                if (iVar14 == 3)
                                {
                                    iVar2 = (int)rand();
                                    FUN_80056670((iVar2 % 3) + 0x21, 0xFF, 0x1800);
                                }
                                if ((iVar14 == 0) && ((iVar14 = FUN_8001d10c((uint)iVar19, 1)) == 3))
                                {
                                    iVar14 = (int)rand();
                                    FUN_80056670((iVar14 % 3) + 0x21, 0xFF, 0x1800);
                                }
                            }
                            if ((uVar10 & 0x1000u) != 0u)
                            {
                                Despacho.Chamar(U32(0x800BB9B0 + U32(puVar13 + 3 * 4) * 4), (uint)iVar19);
                                W16(puVar13 + 21 * 4, S16(puVar13 + 21 * 4) + 1);
                            }
                            if ((uVar10 & 0x2000u) != 0u)
                            {
                                uVar12 = (uint)(U16((uint)(((int)puVar13) + 0x3E)));
                                if (S8(0x80094114) == 0x16)
                                {
                                    iVar14 = FUN_8001614c(0, 0, S32(Enderecos.analog_x), -S32(Enderecos.analog_y));
                                    uVar12 = ((uint)U16(0x80093D34)) + (uint)iVar14;
                                    uVar16 = 1u;
                                    iVar14 = FUN_800163f4(0, 0, S32(Enderecos.analog_x), S32(Enderecos.analog_y));
                                    uVar4 = (uint)(iVar14 >> 1);
                                }
                                else
                                {
                                    uVar16 = local_f8 & 0xF0u;
                                    if ((uVar16 != 0u) && (((int)U32(puVar13 + 9 * 4)) < 0x40))
                                    {
                                        W32(puVar13 + 9 * 4, U32(puVar13 + 9 * 4) + 8u);
                                    }
                                    if (uVar16 == 0x10u)
                                    {
                                        uVar12 = 0xFFFF8000u;
                                    }
                                    if (uVar16 == 0x30u)
                                    {
                                        uVar12 = 0x6000u;
                                    }
                                    if (uVar16 == 0x20u)
                                    {
                                        uVar12 = 0x4000u;
                                    }
                                    if (uVar16 == 0x60u)
                                    {
                                        uVar12 = 0x2000u;
                                    }
                                    if (uVar16 == 0x40u)
                                    {
                                        uVar12 = 0u;
                                    }
                                    if (uVar16 == 0xC0u)
                                    {
                                        uVar12 = 0xFFFFE000u;
                                    }
                                    if (uVar16 == 0x80u)
                                    {
                                        uVar12 = 0xFFFFC000u;
                                    }
                                    if (uVar16 == 0x90u)
                                    {
                                        uVar12 = 0xFFFFA000u;
                                    }
                                    uVar12 = (uint)U16(0x80093D34) + uVar12;
                                    uVar4 = U32(puVar13 + 9 * 4);
                                }
                                uVar15 = 0u;
                                if (uVar16 != 0u)
                                {
                                    uVar15 = (uVar12 >> 4) & 0xFFEu;
                                    W32(quadro.Endereco + 0x10, (uint)S16(0x800802D0u + uVar15) * uVar4 + U32(puVar13 + 10 * 4));
                                    W32(quadro.Endereco + 0x14, U32(puVar13 + 12 * 4) - (uint)S16(0x800806D0u + uVar15) * uVar4);
                                    FUN_8001a4d0((int)puVar13, quadro.Endereco + 0x10, quadro.Endereco + 0x14);
                                    iVar14 = (int)FUN_8001a07c(iVar19);
                                    uVar15 = uVar4;
                                    if (iVar14 == 0)
                                    {
                                        W32(puVar13 + 10 * 4, S32(quadro.Endereco + 0x10));
                                        W32(puVar13 + 12 * 4, S32(quadro.Endereco + 0x14));
                                    }
                                }
                            }
                            if ((uVar10 & 0x4000u) != 0u)
                            {
                                if (iVar22 == 0)
                                {
                                    uVar15 = 0x34u;
                                }
                                if (iVar22 == 1)
                                {
                                    uVar15 = 0x48u;
                                }
                                if (iVar22 == 2)
                                {
                                    uVar15 = 0x57u;
                                }
                                if (iVar22 == 3)
                                {
                                    uVar15 = 0x48u;
                                }
                                uVar10 = rand();
                                FUN_80056670((int)(uVar15 + (uVar10 & 3u)), 0xFF, 0x1800);
                            }
                            iVar14 = FUN_8002371c((int)puVar13);
                            if (iVar14 == 0xD)
                            {
                                if ((S8((uint)(((int)puVar13) + 0x7A))) == -1)
                                {
                                    goto LAB_80026778;
                                }
                                goto LAB_80026d54;
                            }
                            if (iVar14 == 0x52)
                            {
                                if ((local_f8 & 0xF0u) == 0u)
                                {
                                    FUN_800237cc((int)puVar13, uVar20, 0x45);
                                }
                                iVar14 = (int)FUN_8001a07c(iVar19);
                                if (iVar14 != 0)
                                {
                                    FUN_800237cc((int)puVar13, uVar20, 0x45);
                                }
                                if ((U8(0x80094105 + (uint)(iVar19 * 6))) != 0)
                                {
                                    FUN_800237cc((int)puVar13, uVar20, 0x57);
                                }
                                if (((((U8(0x80094103 + (uint)(iVar19 * 6))) != 0) && (local_e8 == 0)) && (S32(0x80094118) == 1)) && (S32(0x8009418C) < 0xC0))
                                {
                                    FUN_80023dc0(iVar19);
                                    goto LAB_800265ec;
                                }
                                goto LAB_80026d54;
                            }
                            if (iVar14 == 0x57)
                            {
                                if ((local_f8 & 0xF0u) == 0u)
                                {
                                    FUN_800237cc((int)puVar13, uVar20, 0x45);
                                }
                                iVar14 = (int)FUN_8001a07c(iVar19);
                                if (iVar14 != 0)
                                {
                                    FUN_800237cc((int)puVar13, uVar20, 0x45);
                                }
                                if (((U8(0x80094102 + (uint)(iVar19 * 6))) != 0) && (S16(puVar13 + 16 * 4) == 0x57))
                                {
                                    uVar7 = 0x42u;
                                    goto LAB_800265e4;
                                }
                                goto LAB_80026d54;
                            }
                            if (iVar14 == 0x27)
                            {
                                if ((U32(puVar13 + 7 * 4) & 0x2000u) != 0u)
                                {
                                    uVar7 = 4u;
                                    if (iVar22 == 2)
                                    {
                                        uVar7 = 8u;
                                    }
                                    FUN_8001f0b4((uint)iVar19, uVar7);
                                }
                                goto LAB_80026d54;
                            }
                            if (iVar14 != 0x9E)
                            {
                                if (((uint)iVar14 - 0xEu) < 2u)
                                {
                                    if ((S8((uint)(((int)puVar13) + 0x7A))) == -1)
                                    {
                                        FUN_800237cc((int)puVar13, uVar20, 0x12);
                                    }
                                    goto LAB_80026d54;
                                }
                                uVar18 = (byte)iVar19;
                                if (iVar14 == 0xA9)
                                {
                                    iVar14 = (int)(S8((uint)(((int)puVar13) + 0x7A)));
                                    if (iVar14 == -1)
                                    {
                                        goto LAB_80026778;
                                    }
                                    else
                                    {
                                        puVar21 = Enderecos.g_chars + (uint)((iVar14 * 0x3D) * 4);
                                        FUN_80023664((int)puVar13, (int)puVar21);
                                        if (U8(0x80094100 + (uint)(iVar19 * 6)) != 0)
                                        {
                                            FUN_8005fb00(iVar19);
                                            if (iVar22 == 2)
                                            {
                                                FUN_800237cc((int)puVar13, uVar20, 0xB2);
                                                W8((uint)(((int)puVar13) + 0x7A), (byte)0xFF);
                                                FUN_800237cc((int)puVar21, U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar14 * 0x7A) * 2)))) * 4)), 0xB8);
                                                W8(0x800B4390 + (uint)(iVar14 * 0xF4), (byte)0xFF);
                                                W8(0x800B4399 + (uint)(iVar14 * 0xF4), uVar18);
                                            }
                                        }
                                        if (U8(0x80094102 + (uint)(iVar19 * 6)) != 0)
                                        {
                                            FUN_8005fb00(iVar19);
                                            if (iVar22 == 2)
                                            {
                                                FUN_800237cc((int)puVar13, uVar20, 0xB3);
                                                W8((uint)(((int)puVar13) + 0x7A), (byte)0xFF);
                                                uVar8 = 0xBDu;
                                                puVar6 = puVar21;
                                                uVar7 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar14 * 0x7A) * 2)))) * 4));
                                                goto LAB_80026b20;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    if (iVar14 != 0x4A)
                                    {
                                        goto LAB_80026d54;
                                    }
                                    cVar1 = S8((uint)(((int)puVar13) + 0x7A));
                                    iVar14 = (int)cVar1;
                                    if (iVar14 == -1)
                                    {
                                        goto LAB_80026778;
                                    }
                                    iVar2 = iVar14 * 0xF4;
                                    puVar21 = Enderecos.g_chars + (uint)((iVar14 * 0x3D) * 4);
                                    if (local_e8 == 1)
                                    {
                                        FUN_800237cc((int)puVar13, uVar20, 0x45);
                                        W8(0x800B4390 + (uint)iVar2, (byte)0xFF);
                                        FUN_800237cc((int)puVar21, U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar14 * 0x7A) * 2)))) * 4)), 0x45);
                                        W8((uint)(((int)puVar13) + 0x7A), (byte)0xFF);
                                    }
                                    else if ((U8(0x80094103 + (uint)(iVar19 * 6))) == 0)
                                    {
                                        if ((U8(0x80094101 + (uint)(iVar19 * 6))) != 0)
                                        {
                                            FUN_8005fb00(iVar19);
                                            W8((uint)(((int)puVar13) + 0x7A), (byte)0xFF);
                                            if (iVar22 == 2)
                                            {
                                                uVar7 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar14 * 0x7A) * 2)))) * 4));
                                                uVar8 = 0xB5u;
                                                goto LAB_80026b0c;
                                            }
                                            else
                                            {
                                                if (iVar22 == 1)
                                                {
                                                    uVar7 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar14 * 0x7A) * 2)))) * 4));
                                                    uVar8 = 0xB6u;
                                                    goto LAB_80026b0c;
                                                }
                                                if (iVar22 != 3)
                                                {
                                                    uVar7 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar14 * 0x7A) * 2)))) * 4));
                                                    uVar8 = 0xB4u;
                                                    goto LAB_80026b0c;
                                                }
                                                FUN_800237cc((int)puVar21, U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar14 * 0x7A) * 2)))) * 4)), 0xB7);
                                                W8(puVar13 + 29 * 4, cVar1);
                                                W8((uint)(((int)puVar13) + 0x76), (byte)0);
                                            }
                                            goto LAB_80026b14;
                                        LAB_80026b0c:
                                            FUN_800237cc((int)puVar21, uVar7, (int)uVar8);
                                        LAB_80026b14:
                                            uVar8 = 0xB1u;
                                            puVar6 = puVar13;
                                            uVar7 = uVar20;
                                            goto LAB_80026b20;
                                        }
                                        if ((U8(0x80094100 + (uint)(iVar19 * 6))) == 0)
                                        {
                                            if ((U8(0x80094102 + (uint)(iVar19 * 6))) != 0)
                                            {
                                                FUN_8005fb00(iVar19);
                                                if (iVar22 != 0)
                                                {
                                                    if (iVar22 == 1)
                                                    {
                                                        FUN_800237cc((int)puVar21, U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar14 * 0x7A) * 2)))) * 4)), 0x8C);
                                                        uVar7 = 0x29u;
                                                    }
                                                    else if (iVar22 == 3)
                                                    {
                                                        FUN_800237cc((int)puVar21, U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar14 * 0x7A) * 2)))) * 4)), 0x8C);
                                                        uVar7 = 0x29u;
                                                    }
                                                    else
                                                    {
                                                        if (iVar22 != 2)
                                                        {
                                                            goto LAB_80026d54;
                                                        }
                                                        FUN_800237cc((int)puVar21, U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar14 * 0x7A) * 2)))) * 4)), 0x8E);
                                                        uVar7 = 4u;
                                                    }
                                                    goto LAB_80026d40;
                                                }
                                                FUN_800237cc((int)puVar13, uVar20, 0x28);
                                            }
                                        }
                                        else
                                        {
                                            FUN_8005fb00(iVar19);
                                            W16((uint)(((int)puVar13) + 0x56), (ushort)0);
                                            if (iVar22 == 0)
                                            {
                                                FUN_800237cc((int)puVar13, uVar20, 0xA);
                                            }
                                            else if (iVar22 == 1)
                                            {
                                                FUN_800237cc((int)puVar13, uVar20, 0x13);
                                            }
                                            else if (iVar22 == 2)
                                            {
                                                FUN_800237cc((int)puVar21, U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar14 * 0x7A) * 2)))) * 4)), 0x8D);
                                                FUN_800237cc((int)puVar13, uVar20, 3);
                                                W8(0x800B4399 + (uint)iVar2, uVar18);
                                                W8(0x800B4390 + (uint)iVar2, (byte)0xFF);
                                                W8((uint)(((int)puVar13) + 0x7A), (byte)0xFF);
                                                W8(puVar13 + 29 * 4, cVar1);
                                                W8((uint)(((int)puVar13) + 0x76), (byte)0);
                                            }
                                            else if (iVar22 == 3)
                                            {
                                                FUN_800237cc((int)puVar21, U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar14 * 0x7A) * 2)))) * 4)), 0xAE);
                                                FUN_800237cc((int)puVar13, uVar20, 0xA8);
                                                W8((uint)(((int)puVar13) + 0x79), (byte)2);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        FUN_8005fb00(iVar19);
                                        if (iVar22 == 2)
                                        {
                                            W8(0x800B4391 + (uint)iVar2, (byte)1);
                                            FUN_800237cc((int)puVar21, U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar14 * 0x7A) * 2)))) * 4)), 0xAC);
                                            FUN_800237cc((int)puVar13, uVar20, 0xA7);
                                        }
                                        else
                                        {
                                            if (iVar22 == 1)
                                            {
                                                if (local_e0 == 0)
                                                {
                                                    FUN_800237cc((int)puVar21, U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar14 * 0x7A) * 2)))) * 4)), 0xBA);
                                                    uVar7 = 0xB2u;
                                                }
                                                else
                                                {
                                                    FUN_800237cc((int)puVar21, U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar14 * 0x7A) * 2)))) * 4)), 0xBC);
                                                    uVar7 = 0xB3u;
                                                }
                                            }
                                            else
                                            {
                                                if (iVar22 != 3)
                                                {
                                                    if (iVar22 == 0)
                                                    {
                                                        if (local_e0 != 0)
                                                        {
                                                            FUN_800237cc((int)puVar21, U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar14 * 0x7A) * 2)))) * 4)), 0xBB);
                                                            uVar7 = 0xB3u;
                                                            goto LAB_80026d40;
                                                        }
                                                        FUN_800237cc((int)puVar21, U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar14 * 0x7A) * 2)))) * 4)), 0xAB);
                                                        FUN_800237cc((int)puVar13, uVar20, 0x22);
                                                        W8((uint)(((int)puVar13) + 0x7A), (byte)0xFF);
                                                        W8(0x800B4390 + (uint)iVar2, (byte)0xFF);
                                                        W32(0x800B43C8 + (uint)((iVar14 * 0x3D) * 4), S32(0x80093DD0) + 0xF);
                                                    }
                                                    goto LAB_80026d54;
                                                }
                                                if (local_e0 == 0)
                                                {
                                                    FUN_800237cc((int)puVar21, U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar14 * 0x7A) * 2)))) * 4)), 0xB9);
                                                    uVar7 = 0xB2u;
                                                }
                                                else
                                                {
                                                    FUN_800237cc((int)puVar21, U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar14 * 0x7A) * 2)))) * 4)), 0x8E);
                                                    uVar7 = 0xB3u;
                                                }
                                            }
                                            goto LAB_80026d40;
                                        }
                                    }
                                }
                                goto LAB_80026d54;
                            LAB_80026b20:
                                FUN_800237cc((int)puVar6, uVar7, (int)uVar8);
                                W8(puVar21 + 30 * 4, (byte)0xFF);
                                W8(puVar21 + 0x81, uVar18);
                                goto LAB_80026d54;
                            LAB_80026d40:
                                FUN_800237cc((int)puVar13, uVar20, (int)uVar7);
                                W8(0x800B4399 + (uint)iVar2, uVar18);
                                W8(0x800B4390 + (uint)iVar2, (byte)0xFF);
                                W8(puVar13 + 0x7A, (byte)0xFF);
                                goto LAB_80026d54;
                            }
                            if (((U32(puVar13 + 7 * 4) & 0x200u) != 0u) && ((U8(0x80094103 + (uint)(iVar19 * 6))) != 0))
                            {
                                FUN_80023a48(iVar19);
                                FUN_8005fb00(iVar19);
                            }
                            if (7 < ((int)U32(puVar13 + 1 * 4)))
                            {
                                goto LAB_80026d54;
                            }
                            if (U32(puVar13 + 1 * 4) != 0xFFFFFFFFu)
                            {
                                if ((U8(0x80094100 + (uint)(iVar19 * 6))) == 0)
                                {
                                    if ((U8(0x80094102 + (uint)(iVar19 * 6))) != 0)
                                    {
                                        W8((uint)(((int)puVar13) + 0x7F), (byte)0);
                                        uVar7 = 0x27u;
                                        goto LAB_800265e4;
                                    }
                                }
                                else if (0x20 < (S16((uint)(((int)puVar13) + 0x42))))
                                {
                                    W16((uint)(((int)puVar13) + 0x42), (S16((uint)(((int)puVar13) + 0x42))) + -0x20);
                                    W8((uint)(((int)puVar13) + 0x7F), (byte)0);
                                    FUN_80056670(0x2E, 0xFF, 0x1800);
                                    FUN_800237cc((int)puVar13, uVar20, 0x21);
                                    FUN_8005fb00(iVar19);
                                    FUN_80017e30(iVar19);
                                }
                                goto LAB_80026d54;
                            }
                            goto LAB_80026d64;
                        LAB_800265e4:
                            FUN_800237cc((int)puVar13, uVar20, (int)uVar7);
                        LAB_800265ec:
                            FUN_8005fb00(iVar19);
                            goto LAB_80026d54;
                        LAB_80026778:
                            FUN_800237cc((int)puVar13, uVar20, 0x45);
                        LAB_80026d54:
                            if (U32(puVar13 + 1 * 4) != 0xFFFFFFFFu)
                            {
                                goto LAB_80027cc0;
                            }
                        LAB_80026d64:
                            FUN_80017fe0(iVar19, 0x80u);
                            iVar14 = FUN_8002371c((int)puVar13);
                            puVar6 = puVar13;
                            if (iVar14 == 0x19 || iVar14 == 0xB1 || iVar14 == 0x96 || iVar14 == 0x5C)
                            {
                                if (iVar14 == 0xB1)
                                {
                                    if ((iVar22 == 1) || (((uint)iVar22 - 2u) < 2u))
                                    {
                                        goto LAB_80027cb4;
                                    }
                                }
                                uVar5 = U16(puVar13 + 14 * 4);
                                W16(puVar13 + 14 * 4, uVar5 ^ 0x400);
                                W16((uint)(((int)puVar13) + 0x3E), (uVar5 ^ 0x400) << 5);
                                goto LAB_80027cb4;
                            }
                            if (iVar14 == 0xA8)
                            {
                                uVar7 = 0xEu;
                                goto LAB_80027cb8;
                            }
                            else
                            {
                                if (iVar14 == 0xE)
                                {
                                    if ((((U8(0x80094100 + (uint)(iVar19 * 6))) == 0) || ((S8((uint)(((int)puVar13) + 0x7A))) == -1)) || ((S16(0x800B435A + (uint)(((S8((uint)(((int)puVar13) + 0x7A))) * 0x7A) * 2))) < 1))
                                    {
                                        uVar7 = 0x10u;
                                    }
                                    else
                                    {
                                        FUN_8005fb00(iVar19);
                                        uVar7 = 0xFu;
                                    }
                                    goto LAB_80027cb8;
                                }
                                if (iVar14 == 0xF)
                                {
                                    if ((((U8(0x80094100 + (uint)(iVar19 * 6))) == 0) || ((S8((uint)(((int)puVar13) + 0x7A))) == -1)) || ((S16(0x800B435A + (uint)(((S8((uint)(((int)puVar13) + 0x7A))) * 0x7A) * 2))) < 1))
                                    {
                                        uVar7 = 0x11u;
                                    }
                                    else
                                    {
                                        sVar9 = (short)((S16((uint)(((int)puVar13) + 0x56))) + 1);
                                        W16((uint)(((int)puVar13) + 0x56), sVar9);
                                        uVar7 = 0x11u;
                                        if (sVar9 < 2)
                                        {
                                            FUN_8005fb00(iVar19);
                                            uVar7 = 0xEu;
                                        }
                                    }
                                    goto LAB_80027cb8;
                                }
                                if (((uint)iVar14 - 0x10u) < 2u)
                                {
                                    iVar22 = (int)(S8((uint)(((int)puVar13) + 0x7A)));
                                    if (iVar22 != -1)
                                    {
                                        W8(0x800B4390 + (uint)(iVar22 * 0xF4), (byte)0xFF);
                                        W8(0x800B4391 + (uint)(iVar22 * 0xF4), (byte)0);
                                        FUN_800237cc((int)(Enderecos.g_chars + (uint)((iVar22 * 0x3D) * 4)), U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar22 * 0x7A) * 2)))) * 4)), 0x45);
                                    }
                                    W8((uint)(((int)puVar13) + 0x7A), (byte)0xFF);
                                    goto LAB_80027cb4;
                                }
                                if (iVar14 == 0xA)
                                {
                                    if ((S8((uint)(((int)puVar13) + 0x7A))) != -1)
                                    {
                                        uVar7 = 0xBu;
                                        goto LAB_80027cb8;
                                    }
                                    goto LAB_80027cb4;
                                }
                                if (iVar14 == 0xB)
                                {
                                    if ((S8((uint)(((int)puVar13) + 0x7A))) != -1)
                                    {
                                        if ((U8(0x80094100 + (uint)(iVar19 * 6))) != 0)
                                        {
                                            uVar7 = 0xCu;
                                            goto LAB_80027220;
                                        }
                                        uVar7 = 0xDu;
                                        goto LAB_80027cb8;
                                    }
                                    goto LAB_80027cb4;
                                }
                                if (iVar14 == 0xC)
                                {
                                    if ((S8((uint)(((int)puVar13) + 0x7A))) != -1)
                                    {
                                        sVar9 = (short)((S16((uint)(((int)puVar13) + 0x56))) + 1);
                                        W16((uint)(((int)puVar13) + 0x56), sVar9);
                                        if (2 < sVar9)
                                        {
                                            iVar22 = (int)(S8((uint)(((int)puVar13) + 0x7A)));
                                            FUN_800237cc((int)(Enderecos.g_chars + (uint)((iVar22 * 0x3D) * 4)), U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar22 * 0x7A) * 2)))) * 4)), 0xAB);
                                            FUN_800237cc((int)puVar13, uVar20, 0x22);
                                            W8((uint)(((int)puVar13) + 0x7A), (byte)0xFF);
                                            W8(0x800B4390 + (uint)(iVar22 * 0xF4), (byte)0xFF);
                                            W32(0x800B43C8 + (uint)((iVar22 * 0x3D) * 4), S32(0x80093DD0) + 0xF);
                                            goto LAB_80027cc0;
                                        }
                                        uVar7 = 0xBu;
                                        goto LAB_80027cb8;
                                    }
                                    goto LAB_80027cb4;
                                }
                                if (((iVar14 == 0xD) || (iVar14 == 0x28)) || (((uint)iVar14 - 0x16u) < 2u))
                                {
                                    if ((S8((uint)(((int)puVar13) + 0x7A))) != -1)
                                    {
                                        uVar7 = 0x4Au;
                                        goto LAB_80027cb8;
                                    }
                                    goto LAB_80027cb4;
                                }
                                if (iVar14 == 0x13)
                                {
                                    if ((S8((uint)(((int)puVar13) + 0x7A))) != -1)
                                    {
                                        uVar7 = 0x14u;
                                        goto LAB_80027cb8;
                                    }
                                    goto LAB_80027cb4;
                                }
                                if (iVar14 == 0x14)
                                {
                                    if ((S8((uint)(((int)puVar13) + 0x7A))) != -1)
                                    {
                                        if ((U8(0x80094100 + (uint)(iVar19 * 6))) != 0)
                                        {
                                            uVar7 = 0x15u;
                                            goto LAB_80027220;
                                        }
                                        uVar7 = 0x16u;
                                        goto LAB_80027cb8;
                                    }
                                    goto LAB_80027cb4;
                                }
                                if (iVar14 == 0x15)
                                {
                                    if ((S8((uint)(((int)puVar13) + 0x7A))) != -1)
                                    {
                                        if ((U8(0x80094100 + (uint)(iVar19 * 6))) != 0)
                                        {
                                            sVar9 = (short)((S16((uint)(((int)puVar13) + 0x56))) + 1);
                                            W16((uint)(((int)puVar13) + 0x56), sVar9);
                                            if (sVar9 < 2)
                                            {
                                                uVar7 = 0x14u;
                                                goto LAB_80027220;
                                            }
                                            FUN_800237cc((int)puVar13, uVar20, 0x17);
                                            W8(0x800B4390 + (uint)((S8((uint)(((int)puVar13) + 0x7A))) * 0xF4), (byte)0xFF);
                                            W8((uint)(((int)puVar13) + 0x7A), (byte)0xFF);
                                            goto LAB_80027228;
                                        }
                                        uVar7 = 0x17u;
                                        goto LAB_80027cb8;
                                    }
                                    goto LAB_80027cb4;
                                }
                                if (iVar14 == 0xC5)
                                {
                                    piVar17 = 0x8008E504 + (uint)(iVar19 * 4);
                                    W32(piVar17, S32(piVar17) + -1);
                                    if ((local_f8 & 0x4000u) != 0u)
                                    {
                                        W32(piVar17, 4u);
                                    }
                                    if (0 < ((int)(U32(0x8008E504 + (uint)(iVar19 * 4)))))
                                    {
                                        FUN_800237cc((int)puVar13, uVar20, 0xC5);
                                        W16(0x8009A3E4 + (uint)((S8((uint)(((int)puVar13) + 0x7E))) * 0x24), (ushort)2);
                                        goto LAB_80027cc0;
                                    }
                                    goto LAB_80027cb4;
                                }
                                if (iVar14 == 0xBE)
                                {
                                    if (S8(puVar13 + 32 * 4) != 0)
                                    {
                                        uVar7 = 0xBEu;
                                        goto LAB_80027cb8;
                                    }
                                    goto LAB_80027cb4;
                                }
                                if (iVar14 == 0x9F)
                                {
                                    FUN_800237cc((int)puVar13, uVar20, 0xA0);
                                    iVar14 = (int)(S8((uint)(((int)puVar13) + 0x7E)));
                                    W8((uint)(((int)puVar13) + 0x7E), (byte)0xFF);
                                    iVar22 = iVar14 * 0x24;
                                    W16(0x8009A3E0 + (uint)((iVar14 * 0x12) * 2), (ushort)0x80);
                                    W16(0x8009A3E8 + (uint)iVar22, (ushort)0x40);
                                    W16(0x8009A3E2 + (uint)iVar22, (ushort)0x1980);
                                    W16(0x8009A3D8 + (uint)((iVar14 * 0x12) * 2), S16(puVar13 + 14 * 4) << 5);
                                    uVar20 = 3u;
                                    goto LAB_80027478;
                                }
                                else
                                {
                                    if (iVar14 == 0xA1)
                                    {
                                        FUN_800237cc((int)puVar13, uVar20, 0xA2);
                                        iVar14 = (int)(S8((uint)(((int)puVar13) + 0x7E)));
                                        W8((uint)(((int)puVar13) + 0x7E), (byte)0xFF);
                                        iVar22 = iVar14 * 0x24;
                                        W16(0x8009A3E0 + (uint)((iVar14 * 0x12) * 2), (ushort)0x80);
                                        W16(0x8009A3E8 + (uint)iVar22, (ushort)0x20);
                                        W16(0x8009A3E2 + (uint)iVar22, (ushort)0x1980);
                                        W16(0x8009A3D8 + (uint)((iVar14 * 0x12) * 2), S16(puVar13 + 14 * 4) << 5);
                                        uVar20 = 3u;
                                        goto LAB_80027478;
                                    }
                                    if (iVar14 == 0xA3)
                                    {
                                        FUN_800237cc((int)puVar13, uVar20, 0xA4);
                                        iVar14 = (int)(S8((uint)(((int)puVar13) + 0x7D)));
                                        W8((uint)(((int)puVar13) + 0x7D), (byte)0xFF);
                                        iVar22 = iVar14 * 0x24;
                                        W16(0x8009A3E0 + (uint)((iVar14 * 0x12) * 2), (ushort)0x80);
                                        W16(0x8009A3E8 + (uint)iVar22, (ushort)0x20);
                                        W16(0x8009A3E2 + (uint)iVar22, (ushort)0x1980);
                                        W16(0x8009A3D8 + (uint)((iVar14 * 0x12) * 2), S16(puVar13 + 14 * 4) << 5);
                                        uVar20 = 2u;
                                        goto LAB_80027478;
                                    }
                                    if (iVar14 == 0x52)
                                    {
                                        if ((local_f8 & 0xF0u) != 0u)
                                        {
                                            if ((U8(0x80094105 + (uint)(iVar19 * 6))) == 0)
                                            {
                                                uVar7 = 0x52u;
                                            }
                                            else
                                            {
                                                FUN_800237cc((int)puVar13, uVar20, 0x57);
                                                iVar22 = FUN_8002371c((int)puVar13);
                                                if (iVar22 == 0x57)
                                                {
                                                    goto LAB_80027cc0;
                                                }
                                                uVar7 = 0x52u;
                                            }
                                            goto LAB_80027cb8;
                                        }
                                        goto LAB_80027cb4;
                                    }
                                    if (iVar14 == 0x57)
                                    {
                                        if ((local_f8 & 0xF0u) != 0u)
                                        {
                                            if ((U8(0x80094105 + (uint)(iVar19 * 6))) == 0)
                                            {
                                                uVar7 = 0x52u;
                                            }
                                            else
                                            {
                                                uVar7 = 0x57u;
                                            }
                                            goto LAB_80027cb8;
                                        }
                                        goto LAB_80027cb4;
                                    }
                                    if (((((uint)iVar14 - 0x85u) < 2u) || (((uint)iVar14 - 0x87u) < 2u)) || (iVar14 == 0x89))
                                    {
                                        goto LAB_80027cb4;
                                    }
                                    uVar7 = 0x45u;
                                    if (((uint)iVar14 - 0x98u) < 2u)
                                    {
                                        goto LAB_80027cb8;
                                    }
                                    if (((iVar14 != 0x93) && (iVar14 != 0x9A)) && ((iVar14 != 0xFB) && (iVar14 != 0xB4)))
                                    {
                                        if (iVar14 == 0x76)
                                        {
                                            cVar1 = S8((uint)(((int)puVar13) + 0x83));
                                            iVar14 = (int)cVar1;
                                            if ((U32(0x8009A3D0 + (uint)((iVar14 * 9) * 4))) != 1u)
                                            {
                                                if ((U32(Enderecos.g_weapons + (uint)((iVar14 * 9) * 4))) == 0x203u)
                                                {
                                                    if (iVar22 == 2)
                                                    {
                                                        W8((uint)(((int)puVar13) + 0x7E), cVar1);
                                                    }
                                                    else
                                                    {
                                                        W8((uint)(((int)puVar13) + 0x7D), cVar1);
                                                    }
                                                    uVar7 = 0x7Eu;
                                                }
                                                else if (((U32(Enderecos.g_weapons + (uint)((iVar14 * 9) * 4))) - 0x1F3u) < 5u)
                                                {
                                                    W8((uint)(((int)puVar13) + 0x7E), cVar1);
                                                    uVar7 = 0x7Du;
                                                }
                                                else
                                                {
                                                    W8((uint)(((int)puVar13) + 0x7E), cVar1);
                                                    uVar7 = 0x77u;
                                                }
                                                FUN_800237cc((int)puVar13, uVar20, (int)uVar7);
                                                W32(0x8009A3D0 + (uint)((iVar14 * 9) * 4), 1u);
                                                W32(0x80094550 + (uint)(iVar19 * 4), 0xFFFFFFFFu);
                                                goto LAB_80027cc0;
                                            }
                                            uVar7 = 0x77u;
                                        }
                                        else if (iVar14 == 0x7B)
                                        {
                                            cVar1 = S8((uint)(((int)puVar13) + 0x83));
                                            if ((U32(0x8009A3D0 + (uint)((cVar1 * 9) * 4))) == 1u)
                                            {
                                                uVar7 = 0x77u;
                                            }
                                            else
                                            {
                                                W8((uint)(((int)puVar13) + 0x7E), cVar1);
                                                W32(0x8009A3D0 + (uint)((cVar1 * 9) * 4), 1u);
                                                W32(0x80094550 + (uint)(iVar19 * 4), 0xFFFFFFFFu);
                                                uVar7 = 0x7Cu;
                                            }
                                        }
                                        else
                                        {
                                            if (iVar14 == 0x77)
                                            {
                                                FUN_800237cc((int)puVar13, uVar20, 0x45);
                                                iVar22 = (int)(S8((uint)(((int)puVar13) + 0x7E)));
                                                if ((iVar22 != -1) && ((U32(Enderecos.g_weapons + (uint)((iVar22 * 9) * 4))) == 0x200u))
                                                {
                                                    FUN_80056670(0x7A, 0xFF, 0x1800);
                                                    W16(0x8009A3E6 + (uint)(iVar22 * 0x24), (ushort)0);
                                                    FUN_800237cc((int)puVar13, uVar20, 0x84);
                                                    sVar9 = (short)((S16((uint)(((int)puVar13) + 0x42))) + 0x20);
                                                    W16((uint)(((int)puVar13) + 0x42), sVar9);
                                                    if (S16(puVar13 + 18 * 4) <= sVar9)
                                                    {
                                                        W16((uint)(((int)puVar13) + 0x42), S16(puVar13 + 18 * 4) + -4);
                                                    }
                                                }
                                                goto LAB_80027cc0;
                                            }
                                            if (iVar14 == 0x78)
                                            {
                                                goto LAB_80027cb4;
                                            }
                                            if (iVar14 == 0x7E)
                                            {
                                                cVar1 = S8((uint)(((int)puVar13) + 0x83));
                                                if ((U32(0x8009A3D0 + (uint)((cVar1 * 9) * 4))) == 1u)
                                                {
                                                    uVar7 = 0x77u;
                                                }
                                                else
                                                {
                                                    if (iVar22 == 2)
                                                    {
                                                        W8((uint)(((int)puVar13) + 0x7E), cVar1);
                                                    }
                                                    else
                                                    {
                                                        W8((uint)(((int)puVar13) + 0x7D), cVar1);
                                                    }
                                                    W32(0x8009A3D0 + (uint)((cVar1 * 9) * 4), 1u);
                                                    uVar7 = 0x7Fu;
                                                }
                                            }
                                            else
                                            {
                                                if (iVar14 == 0x7F)
                                                {
                                                    goto LAB_80027cb4;
                                                }
                                                if (iVar14 == 0x79)
                                                {
                                                    iVar22 = (int)(S8((uint)(((int)puVar13) + 0x83)));
                                                    if ((U32(0x8009A3D0 + (uint)((iVar22 * 9) * 4))) == 1u)
                                                    {
                                                        uVar7 = 0x77u;
                                                    }
                                                    else
                                                    {
                                                        W8((uint)(((int)puVar13) + 0x7E), S8((uint)(((int)puVar13) + 0x83)));
                                                        piVar17 = Enderecos.g_weapons + (uint)((iVar22 * 9) * 4);
                                                        iVar14 = S32(piVar17);
                                                        if (iVar14 == 0x20A)
                                                        {
                                                            W32(piVar17, 0x20Bu);
                                                            iVar14 = S32(piVar17);
                                                        }
                                                        if (iVar14 == 0x20C)
                                                        {
                                                            W32(piVar17, 0x20Du);
                                                        }
                                                        W32(0x8009A3D0 + (uint)((iVar22 * 9) * 4), 1u);
                                                        W32(0x80094550 + (uint)(iVar19 * 4), 0xFFFFFFFFu);
                                                        uVar7 = 0x7Au;
                                                    }
                                                }
                                                else if (iVar14 == 0x80)
                                                {
                                                    cVar1 = S8((uint)(((int)puVar13) + 0x83));
                                                    if ((U32(0x8009A3D0 + (uint)((cVar1 * 9) * 4))) == 1u)
                                                    {
                                                        uVar7 = 0x77u;
                                                    }
                                                    else
                                                    {
                                                        W8((uint)(((int)puVar13) + 0x7D), cVar1);
                                                        W32(0x8009A3D0 + (uint)((cVar1 * 9) * 4), 1u);
                                                        uVar7 = 0x81u;
                                                    }
                                                }
                                                else if ((iVar14 == 0x4A) || (iVar14 == 0xA6))
                                                {
                                                    uVar7 = 0x4Au;
                                                }
                                                else
                                                {
                                                    if (iVar14 == 0xA7)
                                                    {
                                                        FUN_800237cc((int)puVar21, U32(0x800B3BE8 + (uint)(S16(puVar21 + 13 * 4) * 4)), 0x4D);
                                                        FUN_800237cc((int)puVar13, uVar20, 0xA9);
                                                        FUN_800235c4((int)puVar13, (int)puVar21);
                                                        goto LAB_80027cc0;
                                                    }
                                                    if (iVar14 == 0xA9)
                                                    {
                                                        FUN_800237cc((int)puVar13, uVar20, 0xA9);
                                                        uVar20 = U32(0x800B3BE8 + (uint)(S16(puVar21 + 13 * 4) * 4));
                                                        uVar7 = 0x4Du;
                                                        puVar6 = puVar21;
                                                    }
                                                    else
                                                    {
                                                        if (iVar14 != 0x4D)
                                                        {
                                                            if ((iVar14 == 0xB3) && (iVar22 == 1))
                                                            {
                                                                W16(puVar13 + 14 * 4, ((uint)S16(puVar13 + 14 * 4) - 0x200u) & 0x7FFu);
                                                                goto LAB_80027cb4;
                                                            }
                                                            if (iVar14 == 0xB5)
                                                            {
                                                                uVar5 = U16(puVar13 + 14 * 4);
                                                                W16(puVar13 + 14 * 4, uVar5 ^ 0x400);
                                                                W16((uint)(((int)puVar13) + 0x3E), (uVar5 ^ 0x400) << 5);
                                                            }
                                                            else
                                                            {
                                                                if (iVar14 == 0xB6)
                                                                {
                                                                    goto LAB_80027ca4;
                                                                }
                                                                if (iVar14 == 0xB7)
                                                                {
                                                                    if (iVar22 == 2)
                                                                    {
                                                                        if ((S16((uint)(((int)puVar13) + 0x42))) < 1)
                                                                        {
                                                                            uVar7 = 0x9Au;
                                                                            goto LAB_80027cb8;
                                                                        }
                                                                        goto LAB_80027cb4;
                                                                    }
                                                                    if (iVar22 == 1)
                                                                    {
                                                                        goto LAB_80027ca4;
                                                                    }
                                                                }
                                                                else if (iVar14 != 0xBB)
                                                                {
                                                                    if ((iVar14 == 0xB8) || (iVar14 == 0x8D))
                                                                    {
                                                                        uVar5 = (ushort)(((uint)S16(puVar13 + 14 * 4) - 0x200u) & 0x7FFu);
                                                                        W16(puVar13 + 14 * 4, uVar5);
                                                                        if (iVar14 == 0x8D)
                                                                        {
                                                                            W16(puVar13 + 14 * 4, uVar5 ^ 0x400);
                                                                        }
                                                                    }
                                                                    else if ((1u < ((uint)iVar14 - 0xB9u)) && (iVar14 != 0xBB))
                                                                    {
                                                                        if (((uint)iVar14 - 0xBCu) < 2u)
                                                                        {
                                                                            W16(puVar13 + 14 * 4, ((uint)S16(puVar13 + 14 * 4) + 0x200u) & 0x7FFu);
                                                                        }
                                                                        else if (iVar14 == 0x8C)
                                                                        {
                                                                            if (iVar22 == 2)
                                                                            {
                                                                                goto LAB_80027c68;
                                                                            }
                                                                            if (iVar22 == 0)
                                                                            {
                                                                                uVar5 = U16(puVar13 + 14 * 4);
                                                                                W16(puVar13 + 14 * 4, uVar5 ^ 0x400);
                                                                                W16((uint)(((int)puVar13) + 0x3E), (uVar5 ^ 0x400) << 5);
                                                                            }
                                                                        }
                                                                        else if (iVar14 != 0x8E)
                                                                        {
                                                                            goto LAB_80027cb4;
                                                                        }
                                                                        goto LAB_80027ca4;
                                                                    }
                                                                }
                                                            }
                                                            goto LAB_80027c68;
                                                        LAB_80027ca4:
                                                            W32(puVar13 + 3 * 4, 0x9Au);
                                                            goto LAB_800275e4;
                                                        LAB_80027c68:
                                                            W32(puVar13 + 3 * 4, 0x93u);
                                                            goto LAB_800275e4;
                                                        }
                                                        uVar7 = 0x4Du;
                                                    }
                                                }
                                            }
                                        }
                                        goto LAB_80027cb8;
                                    }
                                LAB_800275e4:
                                    W16((uint)(((int)puVar13) + 0x4A), (ushort)0);
                                    if (0 < (S16((uint)(((int)puVar13) + 0x42))))
                                    {
                                        W32(puVar13 + 44 * 4, S32(0x80093DD0) + 0x2D);
                                        if (iVar14 == 0x9A)
                                        {
                                            uVar7 = 0x96u;
                                        }
                                        else
                                        {
                                            uVar7 = 0x95u;
                                        }
                                        goto LAB_80027cb8;
                                    }
                                    if (S32(0x800940B0) == 1)
                                    {
                                        if (S32(0x80093DD4) == 0)
                                        {
                                            W32(0x80093DD4, S32(0x800940B0));
                                            W32(0x80093D4C, 0u);
                                        }
                                    }
                                    else if (((S16(0x800B435A) < 1) && (S16(0x800B444E) < 1)) && (S32(0x80093DD4) == 0))
                                    {
                                        W32(0x80093DD4, 1u);
                                        W32(0x80093D4C, 0u);
                                    }
                                }
                            }
                            goto LAB_80027cc0;
                        LAB_80027220:
                            FUN_800237cc((int)puVar13, uVar20, (int)uVar7);
                        LAB_80027228:
                            FUN_8005fb00(iVar19);
                            goto LAB_80027cc0;
                        LAB_80027478:
                            FUN_8001b9f4(iVar19, (int)uVar20, quadro.Endereco);
                            W32(0x8009A3CCu + (uint)iVar22, U32(quadro.Endereco));
                            W32(0x8009A3D0u + (uint)iVar22, U32(quadro.Endereco + 4));
                            W32(0x8009A3D4u + (uint)iVar22, U32(quadro.Endereco + 8));
                            W16(0x8009A3E4 + (uint)iVar22, (short)iVar19);
                            goto LAB_80027cc0;
                        LAB_80027cb4:
                            uVar7 = 0x45u;
                        LAB_80027cb8:
                            FUN_800237cc((int)puVar6, uVar20, (int)uVar7);
                        LAB_80027cc0:
                            if (0 < S8(puVar13 + 32 * 4))
                            {
                                W8(puVar13 + 32 * 4, S8(puVar13 + 32 * 4) + -1);
                            }
                            if (0 < (S8((uint)(((int)puVar13) + 0x76))))
                            {
                                W8((uint)(((int)puVar13) + 0x76), (S8((uint)(((int)puVar13) + 0x76))) + -1);
                            }
                            if (0 < ((int)U32(puVar13 + 9 * 4)))
                            {
                                W32(puVar13 + 9 * 4, U32(puVar13 + 9 * 4) + 0xFFFFFFFFu);
                            }
                            W32(0x80093FF8 + (uint)(iVar19 * 4), local_f8);
                        }
                        else
                        {
                            FUN_80017e30(iVar19);
                            W16((uint)(((int)puVar13) + 0x62), (ushort)0);
                            if ((S8((uint)(((int)puVar13) + 0x79))) != 1)
                            {
                                FUN_8004ada8((int)S8(puVar13 + 30 * 4), iVar19);
                                if (U32(puVar13 + 1 * 4) == 0xFFFFFFFFu)
                                {
                                    FUN_800237cc((int)puVar13, U32(0x800B3BE8 + (uint)(iVar22 * 4)), 0xAB);
                                }
                                local_f8 = get_pad_data_nt((int)(U32(Enderecos.pad_ids + (uint)(iVar19 * 4))));
                                FUN_8005f8f0(iVar19, (~(U32(0x80093FF8 + (uint)(iVar19 * 4)))) & local_f8);
                                FUN_8005fa58(iVar19, local_f8);
                                if ((U8(0x80094100 + (uint)(iVar19 * 6))) != 0)
                                {
                                    cVar1 = (sbyte)(U8(0x800B4390 + (uint)(iVar19 * 0xF4)));
                                    if (cVar1 != -1)
                                    {
                                        W8(0x800B4390 + (uint)(iVar19 * 0xF4), (byte)0xFF);
                                        W8(0x800B4392 + (uint)(cVar1 * 0xF4), (byte)0xFF);
                                    }
                                }
                            }
                        }
                    }
                }
            LAB_80027d18:
                iVar19 = iVar19 + 1;
                puVar13 = puVar13 + 61 * 4;
            } while (iVar19 < S32(0x800940B0));
        }
        return;
    }
}
