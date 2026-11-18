// PS1 0x80014A34  FUN_80014a34
// Traduzido de: referencia/GAME/80014A34_FUN_80014a34.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80014A34)]
    public static uint FUN_80014a34()
    {
        using var quadro = new Quadro(104);   // moldura MIPS; preserva o SP das chamadas aninhadas com locais
        short sVar1;
        bool bVar2;
        int iVar3;
        int iVar4;
        byte uVar5;
        uint uVar6;
        uint uVar7;
        uint pcVar8;   // char*
        uint psVar9;   // short*
        uint uVar10;
        int iVar11;
        uint piVar12;   // int*
        int iVar13;
        uint puVar14;   // uint*

        FUN_8005eccc((short)((int)(S16(0x8007A0E0 + (uint)(S32(Enderecos.g_level) * 2)))));
        FUN_8004c1cc();
        FUN_80018318();
        FUN_80013a30();
        FUN_80061448(S32(Enderecos.g_level) + 5, 0x116000u);
        W32(0x800946BC, U32(0x800B3E00 + (uint)(S32(Enderecos.g_level) * 4)));
        Despacho.Chamar(U32(0x800A86D8 + (uint)(S32(Enderecos.g_level) * 4)));
        FUN_80060394(0);
        FUN_80056ccc((uint)(S32(Enderecos.g_level) + 0xAB));
        FUN_80016c18();
        Despacho.Chamar(U32(0x800BA180 + (uint)(S32(Enderecos.g_level) * 4)));
        FUN_8001440c();
        FUN_80017bb0();
        FUN_80013848();
        if (S32(0x800940B0) == 1)
        {
            W16(0x800B444E, (ushort)0);
        }
        find_player_pads();
        FUN_80014808();
        if (S32(Enderecos.g_level) == 0)
        {
            uVar10 = 0x16u;
            goto LAB_80014cc0;
        }
        if (S32(Enderecos.g_level) != 1)
        {
            if ((S32(Enderecos.g_level) == 2) || (S32(Enderecos.g_level) == 3))
            {
                goto LAB_80014cac;
            }
            if (S32(Enderecos.g_level) != 4)
            {
                if (S32(Enderecos.g_level) == 5)
                {
                    uVar10 = 0x10u;
                    goto LAB_80014cc0;
                }
                if (S32(Enderecos.g_level) == 6)
                {
                    goto LAB_80014c20;
                }
                else
                {
                    if (((S32(Enderecos.g_level) == 7) || (S32(Enderecos.g_level) == 8)) || (S32(Enderecos.g_level) == 9))
                    {
                        uVar10 = 0x12u;
                        goto LAB_80014cc0;
                    }
                    if ((S32(Enderecos.g_level) == 0xA) || (S32(Enderecos.g_level) == 0xB))
                    {
                        uVar10 = 0x11u;
                        goto LAB_80014cc0;
                    }
                    if (S32(Enderecos.g_level) != 0xC)
                    {
                        if (S32(Enderecos.g_level) == 0xD)
                        {
                            goto LAB_80014c20;
                        }
                        if (S32(Enderecos.g_level) != 0xE)
                        {
                            if ((S32(Enderecos.g_level) != 0xF) && (S32(Enderecos.g_level) != 0x10))
                            {
                                if ((S32(Enderecos.g_level) == 0x11) || (S32(Enderecos.g_level) == 0x12))
                                {
                                    uVar10 = 0x15u;
                                    goto LAB_80014cc0;
                                }
                                if (S32(Enderecos.g_level) != 0x13)
                                {
                                    if ((S32(Enderecos.g_level) == 0x14) || (S32(Enderecos.g_level) == 0x15))
                                    {
                                        uVar10 = 0x14u;
                                        goto LAB_80014cc0;
                                    }
                                    if (S32(Enderecos.g_level) == 0x16)
                                    {
                                        uVar10 = 0xEu;
                                        goto LAB_80014cc0;
                                    }
                                    if (S32(Enderecos.g_level) != 0x17)
                                    {
                                        uVar10 = 0x14u;
                                        if (S32(Enderecos.g_level) == 0x18)
                                        {
                                            uVar10 = 0x1Au;
                                        }
                                        goto LAB_80014cc0;
                                    }
                                    goto LAB_80014cac;
                                }
                            }
                            uVar10 = 0x13u;
                            goto LAB_80014cc0;
                        }
                    }
                    uVar10 = 0x17u;
                }
                goto LAB_80014cc0;
            }
        }
        uVar10 = 0xDu;
        goto LAB_80014cc0;
    LAB_80014c20:
        uVar10 = 0x19u;
        goto LAB_80014cc0;
    LAB_80014cac:
        uVar10 = 0xFu;
    LAB_80014cc0:
        FUN_80063870((int)uVar10);
        FUN_80057630();
        FUN_80014584();
        if (S32(0x80093D1C) != -1)
        {
            FUN_80061448((int)(U32((uint)((S32(0x80093D1C) * 0x14) + -0x7FF7E920))), (uint)(S32(0x800947F0) + 0x100));
            FUN_8005f058((uint)(S32(0x800947F0) + 0x100));
        }
        if (S32(0x80093D64) == 1)
        {
            W32(0x80093D64, 0u);
            iVar11 = 0;
            if (0 < S32(0x800940B0))
            {
                iVar13 = 0;
                do
                {
                    uVar6 = rand();
                    sVar1 = S16(0x8007A114 + (uVar6 & 3u) * 2u);
                    if (0 < (S16((uint)((unchecked((int)0x800B435Au)) + iVar13))))
                    {
                        if (sVar1 == 0x1F8)
                        {
                            uVar5 = (byte)(FUN_800167c4(0x1F8, (int)(U32((uint)((unchecked((int)0x800B4340u)) + iVar13))), 1, (int)(U32((uint)((unchecked((int)0x800B4348u)) + iVar13))), (ushort)0));
                            W8((uint)(((unchecked((int)0x800B4394u)) + iVar13) + 1), uVar5);
                            W8((uint)(((unchecked((int)0x800B4394u)) + iVar13) + 2), (byte)0xFF);
                        }
                        else
                        {
                            W8((uint)(((unchecked((int)0x800B4394u)) + iVar13) + 1), (byte)0xFF);
                            uVar5 = (byte)(FUN_800167c4((int)sVar1, (int)(U32((uint)((unchecked((int)0x800B4340u)) + iVar13))), 1, (int)(U32((uint)((unchecked((int)0x800B4348u)) + iVar13))), (ushort)0));
                            W8((uint)(((unchecked((int)0x800B4394u)) + iVar13) + 2), uVar5);
                        }
                    }
                    iVar11 = iVar11 + 1;
                    iVar13 = iVar13 + 0xF4;
                } while (iVar11 < S32(0x800940B0));
            }
        }
        do
        {
            FUN_8005f23c();
            W32(0x80093DD0, S32(0x80093DD0) + 1);
            W16(0x80093D34, U16(0x8008D490));
            W16(0x80093D36, U16(0x8008D492));
            W32(0x80093D28, S32(0x8008D4A4));
            W32(0x80093D2C, S32(0x8008D4A8));
            W32(0x80093D30, S32(0x8008D4AC));
            if (0x40000 < S32(0x80093DD0))
            {
                W32(0x80093DD0, 0x10000u);
            }
            FUN_80058634();
            FUN_8005c17c();
            FUN_800593fc();
            FUN_8001ee44();
            FUN_80024008();
            FUN_8004a704();
            FUN_8001e168();
            FUN_8001d640();
            FUN_80011d20();
            FUN_800101cc(S16(0x8008D492));
            FUN_8001033c(S16(0x8008D490));
            FUN_8001ef68();
            FUN_8001edb8();
            FUN_8001ed1c();
            if (0x180 < S32(0x80093DD4))
            {
                FUN_8005e138();
                FUN_80056ecc();
                FUN_8005f0c8();
                return 4u;
            }
            iVar11 = (int)FUN_800196a4(1);
            iVar13 = (int)FUN_800196a4(0);
            if ((2 - iVar11) != iVar13)
            {
                FUN_80047600();
                Despacho.Chamar(U32(0x800ADBE0 + (uint)(S32(Enderecos.g_level) * 4)));
            }
            if (S32(Enderecos.g_attract_mode) == 1)
            {
                uVar10 = 0xB4u;
                pcVar8 = (uint)S32(0x8009244C);
                if (S32(0x80093D70) == 1)
                {
                    FUN_80061adc(0x8008D808u, 0xAAu);
                    uVar10 = 0xBEu;
                    pcVar8 = 0x8008D818u;
                }
                FUN_80061adc(pcVar8, uVar10);
            }
            if ((S32(0x80093DD0) & 0x10) != 0)
            {
                if (S32(Enderecos.g_attract_mode) == 1)
                {
                    uVar10 = 0x78u;
                    pcVar8 = (uint)S32(0x80092448);
                }
                else
                {
                    uVar10 = 0xBEu;
                    if (S32(Enderecos.g_attract_mode) != 2)
                    {
                        goto LAB_80015030;
                    }
                    pcVar8 = 0x8008D82Cu;
                }
                FUN_80061adc(pcVar8, uVar10);
            }
        LAB_80015030:
            FUN_80058c14();
            if (S32(0x800941B8) == 0)
            {
                iVar11 = FUN_8004b228();
                if (((S32(Enderecos.g_level) == 0x17) && (S32(0x80093D60) != 0)) && (S32(0x800941B8) == 0))
                {
                    W32(0x800941B8, 1u);
                }
                iVar13 = 2;
                if (iVar11 == -1)
                {
                    iVar11 = 0x1E8;
                    do
                    {
                        if (((S16((uint)((unchecked((int)0x800B434Cu)) + iVar11))) != -1) && ((S16((uint)((unchecked((int)0x800B434Cu)) + iVar11))) != 0x11))
                        {
                            break;
                        }
                        iVar13 = iVar13 + 1;
                        iVar11 = iVar11 + 0xF4;
                    } while (iVar13 < 8);
                    if ((iVar13 == 8) && (S32(0x800941B8) == 0))
                    {
                        W32(0x800941B8, 1u);
                    }
                }
                iVar11 = FUN_8001886c() ? 1 : 0;
                if ((iVar11 != 0) && (S32(0x800941B8) == 0))
                {
                    W32(0x800941B8, 1u);
                }
            }
            else
            {
                if (S32(0x800941B8) == 1)
                {
                    iVar13 = 0;
                    iVar11 = 0;
                    do
                    {
                        iVar13 = iVar13 + 1;
                        W16((uint)((unchecked((int)0x800B43A4u)) + iVar11), U16((uint)((unchecked((int)0x800B43A2u)) + iVar11)));
                        iVar4 = S32(0x800940B0);
                        iVar3 = S32(Enderecos.g_level);
                        iVar11 = iVar11 + 0xF4;
                    } while (iVar13 < 2);
                    iVar11 = 0;
                    if (0 < S32(0x800940B0))
                    {
                        psVar9 = 0x800B435Au;
                        uVar6 = (uint)(S32(Enderecos.g_level) - 0x14);
                        do
                        {
                            if (0 < S16(psVar9))
                            {
                                iVar13 = ((int)S16(psVar9)) + (((int)(((uint)((ushort)S16(psVar9 + 3 * 2))) << 0x10)) >> 0x12);
                                if (((iVar3 == 6) || (iVar3 == 0xD)) || (uVar6 < 2u))
                                {
                                    iVar13 = (int)S16(psVar9 + 3 * 2);
                                }
                                if ((S16(psVar9 + 3 * 2) + -4) < iVar13)
                                {
                                    iVar13 = S16(psVar9 + 3 * 2) + -4;
                                }
                                W16(psVar9, (short)iVar13);
                            }
                            iVar11 = iVar11 + 1;
                            psVar9 = psVar9 + 122 * 2;
                        } while (iVar11 < iVar4);
                    }
                }
                iVar11 = S32(0x800941B8) << 3;
                if (0x20 < iVar11)
                {
                    iVar11 = 0x20;
                }
                FUN_8005ee58(0xFF - iVar11);
                if ((0x5A < S32(0x800941B8)) && ((S32(0x800941B8) & 3) == 0))
                {
                    bVar2 = false;
                    iVar11 = 0;
                    if (0 < S32(0x800940B0))
                    {
                        psVar9 = 0x800B43A2u;
                        piVar12 = 0x80094030u;
                        iVar13 = 0;
                        do
                        {
                            if (0 < S16(psVar9 - 36 * 2))
                            {
                                if (0 < S16(psVar9))
                                {
                                    W16(psVar9, S16(psVar9) + -1);
                                    bVar2 = true;
                                    W32(piVar12, S32(piVar12) + 0xFA);
                                    refresh_score((uint)iVar11);
                                }
                                if ((S32((uint)((unchecked((int)0x800941B0u)) + iVar13))) < S32(piVar12))
                                {
                                    W32(0x80093D50, S32(0x80093D50) + 1);
                                    W32((uint)((unchecked((int)0x800941B0u)) + iVar13), S32(piVar12) + 0xC350);
                                    FUN_800149ec();
                                    W32(0x80094190, 4u);
                                }
                            }
                            if (bVar2)
                            {
                                FUN_80056670(0x2E, 0xFF, 0x1C00);
                            }
                            piVar12 = piVar12 + 1 * 4;
                            iVar13 = iVar13 + 4;
                            iVar11 = iVar11 + 1;
                            psVar9 = psVar9 + 122 * 2;
                        } while (iVar11 < S32(0x800940B0));
                    }
                }
                W32(0x800941B8, S32(0x800941B8) + 1);
                if ((S32(0x800941B8) == 0xF0) || ((iVar11 = FUN_8001886c() ? 1 : 0) != 0))
                {
                    iVar11 = FUN_8001886c() ? 1 : 0;
                    if (iVar11 != 0)
                    {
                        iVar11 = 0xE0;
                        if (S32(Enderecos.g_level) == 0xD)
                        {
                            goto LAB_800152e0;
                        }
                        W32(0x80093D64, 1u);
                        FUN_800149ec();
                        W32(0x80094190, 4u);
                    }
                    iVar11 = 0xE0;
                LAB_800152e0:
                    do
                    {
                        FUN_8001453c((uint)iVar11);
                        iVar11 = iVar11 + -0x10;
                    } while (0 < iVar11);
                    FUN_8005ed78();
                    FUN_80056ecc();
                    FUN_8005f0c8();
                    return 2u;
                }
            }
            if ((((0x20 < S32(0x80093DD0)) && (S32(0x80093DD4) == 0)) && (S32(0x80093D1C) == -1)) && (S32(0x800941B8) == 0))
            {
                uVar6 = 0u;
                if (S32(0x800940B0) <= 0)
                {
                    goto LAB_8001551c;
                }
                puVar14 = Enderecos.pad_ids;
                iVar11 = 0;
                do
                {
                    if ((S16((uint)((unchecked((int)0x800B435Au)) + iVar11))) != 0)
                    {
                        uVar7 = (uint)(FUN_8005f5ac((int)U32(puVar14)));
                        if (S8(0x80094114) == -1)
                        {
                            W8(0x80093DD8, U8(0x80093DD8) | ((byte)(5 << (int)(uVar6 & 0x1Fu))));
                        }
                        if ((uVar7 & 8u) != 0u)
                        {
                            W8(0x80093DD8, U8(0x80093DD8) | ((byte)(1 << (int)(uVar6 & 0x1Fu))));
                        }
                        if (U8(0x80093DD8) != 0)
                        {
                            goto LAB_80015530;
                        }
                    }
                    puVar14 = puVar14 + 1 * 4;
                    uVar6 = uVar6 + 1u;
                    iVar11 = iVar11 + 0xF4;
                } while (((int)uVar6) < S32(0x800940B0));
            }
        LAB_8001551c:
            if (U8(0x80093DD8) == 0)
            {
                continue;
            }
        LAB_80015530:
            {
                iVar11 = (int)FUN_8005dbbc();
                if (iVar11 != 0)
                {
                    FUN_8005e138();
                    FUN_80056ecc();
                    FUN_8005f0c8();
                    return 1u;
                }
                W8(0x80093DD8, (byte)0);
            }
        } while (true);
    }
}
