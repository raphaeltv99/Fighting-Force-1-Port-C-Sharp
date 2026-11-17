// PS1 0x8001E168  FUN_8001e168
// Traduzido de: referencia/GAME/8001E168_FUN_8001e168.c
// Atualização por fase (g_level): 0/1 chamam os scripts de nível; 2 é a máquina de
// estados da câmera; 3, 4, 6, 7, 10, 11, 12/13, 14, 17 e 20 têm blocos próprios.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001E168)]
    public static void FUN_8001e168()
    {
        int iVar1;
        uint uVar2;
        uint uVar3;
        int iVar5;
        int iVar6;
        int iVar7;

        if (0 < S32(0x80093DFCu))
        {
            W32(0x80093DFCu, (uint)(S32(0x80093DFCu) - 1));
        }
        if (S32(Enderecos.g_level) == 0)
        {
            FUN_800580ac();
            return;
        }
        if (S32(Enderecos.g_level) == 1)
        {
            FUN_8005813c();
            return;
        }
        if (S32(Enderecos.g_level) != 2)
        {
            if (S32(Enderecos.g_level) == 3)
            {
                if (S32(0x80093D60u) == 1 && FUN_800473b0(0x200000))
                {
                    FUN_80056670(0x13, 0xFF, 0x1800);
                    FUN_80056670(200, 0xFF, 0x1800);
                    W32(0x80093D60u, 2);
                    W8(0x80093DDAu, 1);
                    W32(0x80093DDCu, 0);
                    FUN_80031c50(0x37D, 0xFD000000u, 0xFE800000u, 0x3C00000u);
                    FUN_80031c50(0x37D, 0xFD000000u, 0xFF000000u, 0x3C00000u);
                    FUN_80031c50(0x37D, 0xFD000000u, 0xFF800000u, 0x3C00000u);
                    FUN_80031c50(0x25B, 0xFD000000u, 0, 0x3C00000u);
                    FUN_80031c50(0x37D, 0x3000000u, 0xFE800000u, 0x3C00000u);
                    FUN_80031c50(0x37D, 0x3000000u, 0xFF000000u, 0x3C00000u);
                    FUN_80031c50(0x37D, 0x3000000u, 0xFF800000u, 0x3C00000u);
                    FUN_80031c50(0x25B, 0x3000000u, 0, 0x3C00000u);
                    W32(0x800941A8u, 0x10);
                    W32(0x80094190u, 4);
                    FUN_80056670(0x13, 0xC0, 0x1300);
                    iVar6 = 0;
                    do
                    {
                        iVar6 = iVar6 + 1;
                        uVar2 = rand();
                        uVar3 = rand();
                        // C: (uVar3 & 0xff) * -0x10000 — MIPS: subu 0 - x; sll 16.
                        FUN_80031da8((int)((uVar2 & 3u) + 0x386u), unchecked((int)0xFD000000),
                                     unchecked((int)((uVar3 & 0xFFu) * 0xFFFF0000u)), 0x3C00000, 0x600);
                    } while (iVar6 < 0x10);
                    iVar6 = 0;
                    do
                    {
                        iVar6 = iVar6 + 1;
                        uVar2 = rand();
                        uVar3 = rand();
                        FUN_80031da8((int)((uVar2 & 3u) + 0x386u), 0x3000000,
                                     unchecked((int)((uVar3 & 0xFFu) * 0xFFFF0000u)), 0x3C00000, 0x200);
                    } while (iVar6 < 0x10);
                    FUN_80056670(0x13, 0x80, 0xE00);
                    W8(0x80093DD9u, 0);
                }
                FUN_80058238();
                FUN_800582dc();
                return;
            }
            if (S32(Enderecos.g_level) == 4)
            {
                FUN_8001ddbc();
                return;
            }
            if (S32(Enderecos.g_level) == 6)
            {
                FUN_8005862c();
                if (S32(0x80093DD0u) < 0x3D)
                {
                    return;
                }
                if (S32(0x80093D60u) == 0)
                {
                    return;
                }
                iVar6 = 0;
                if ((U32(0x80093DD0u) & 7u) != 0)
                {
                    return;
                }
                iVar1 = 0;
                if (S32(0x8009403Cu) < 1)
                {
                    return;
                }
                do
                {
                    if (unchecked(U32(0x800B89F0u + (uint)(iVar1 * 36)) - 200u) < 2u)
                    {
                        FUN_80056670(0x13, 0xFF, 0x1800);
                        iVar7 = 0;
                        W32(0x800941A8u, 0x10);
                        W32(0x80094190u, 4);
                        do
                        {
                            iVar7 = iVar7 + 1;
                            uVar2 = rand();
                            // C: FUN_80031cd8(..., puVar8[-2], 0, *puVar8) — stride 36 (9 words).
                            FUN_80031cd8((uVar2 & 3u) + 0x386u, U32(0x800B89F4u + (uint)(iVar1 * 36)), 0,
                                         U32(0x800B89FCu + (uint)(iVar1 * 36)));
                        } while (iVar7 < 4);
                        W32(0x800B89F0u + (uint)(iVar1 * 36), 0x37);
                        iVar6 = iVar6 + 1;
                        if (4 < iVar6)
                        {
                            return;
                        }
                    }
                    iVar1 = iVar1 + 1;
                    if (S32(0x8009403Cu) <= iVar1)
                    {
                        return;
                    }
                } while (true);
            }
            if (S32(Enderecos.g_level) != 7)
            {
                if (S32(Enderecos.g_level) == 10)
                {
                    if (U8(0x80093DD9u) == 0)
                    {
                        return;
                    }
                    if (S32(0x80093D60u) != 1)
                    {
                        return;
                    }
                    if (!FUN_800473b0(unchecked((int)0xE6800000)))
                    {
                        return;
                    }
                    W32(0x80093D60u, 2);
                    W8(0x80093DD9u, 0);
                    return;
                }
                if (S32(Enderecos.g_level) == 0xB)
                {
                    if (U8(0x80093DD9u) == 0)
                    {
                        return;
                    }
                    if (S32(0x80093D60u) != 1)
                    {
                        return;
                    }
                    if (!FUN_800473b0(0x7800000))
                    {
                        return;
                    }
                    W32(0x80093D60u, 2);
                }
                else if ((uint)(S32(Enderecos.g_level) - 0xC) < 2u)
                {
                    if (U8(0x80093DD9u) != 0 && S32(0x80093D60u) == 0 && FUN_800473b0(0))
                    {
                        W8(0x80093DD9u, 0);
                        W32(0x80093D60u, (uint)(S32(0x80093D60u) + 1));
                        W16(U32(0x800941D0u) + 0xC, 3);
                    }
                    FUN_800582e4();
                    return;
                }
                else if (S32(Enderecos.g_level) == 0xE)
                {
                    FUN_8001da84();
                    return;
                }
                else if (S32(Enderecos.g_level) == 0x11)
                {
                    FUN_80058524();
                    return;
                }
                else
                {
                    if (S32(Enderecos.g_level) != 0x14)
                    {
                        return;
                    }
                    if (U8(0x80093DD9u) == 0)
                    {
                        return;
                    }
                    if (!FUN_8004732c(0x11D00000))
                    {
                        return;
                    }
                }
                W8(0x80093DD9u, 0);
                W16(U32(0x800941D0u) + 0xC, 3);
                return;
            }

            iVar6 = S32(0x80094794u);
            if (U8(0x800941A4u) == 1 && S32(0x80094794u) == 0x30)
            {
                // C: iVar6 = DAT_80094794 + 2; depois o ramo igual a 0x30 restaura iVar6.
                W16(U32(0x800941C8u) + 0xC, 0);
                iVar6 = S32(0x80094794u);
            }
            else if (U8(0x800941A4u) == 1)
            {
                iVar6 = S32(0x80094794u) + 2;
            }
            W32(0x80094794u, (uint)iVar6);
            iVar6 = S32(0x80093DD9u);
            if (iVar6 != 1)
            {
                return;
            }
            if (S32(0x80093D60u) == 0)
            {
                iVar1 = S32(0x80094674u) + 1;
                if (S32(0x80094674u) == 0)
                {
                    if (!FUN_800473b0(unchecked((int)0xF1280000)))
                    {
                        return;
                    }
                    W32(0x80094674u, (uint)iVar6);
                    W16(U32(0x800941D0u) + 0xC, 3);
                    FUN_80056670(0x7C, 0xC0, 0x1600);
                    return;
                }
                if (iVar1 != 0x20)
                {
                    W32(0x80094674u, (uint)iVar1);
                    return;
                }
                W32(0x80093D60u, (uint)iVar6);
                W32(0x80094674u, (uint)iVar1);
                W16(U32(0x800941CCu) + 0xC, 0);
                return;
            }
            if (S32(0x80093D60u) == 2)
            {
                if (S32(0x80094674u) == 0)
                {
                    if (!FUN_8004732c(0x7800000))
                    {
                        return;
                    }
                    W16(U32(0x800941E0u) + 0xC, 3);
                    FUN_80056670(0x7C, 0xC0, 0x1600);
                    W32(0x80094674u, (uint)iVar6);
                    return;
                }
                // C: joined_r0x8001e9e8 com uVar4 = 3 e iVar6 = DAT_800941dc.
                if (S32(0x80094674u) + 1 != 0x20)
                {
                    W32(0x80094674u, (uint)(S32(0x80094674u) + 1));
                    return;
                }
                W32(0x80094674u, (uint)(S32(0x80094674u) + 1));
                W32(0x80093D60u, 3);
                W16(U32(0x800941DCu) + 0xC, 0);
                return;
            }
            if (S32(0x80093D60u) == 4)
            {
                if (S32(0x80094674u) == 0)
                {
                    if (!FUN_8004732c(unchecked((int)0xF3D00000)))
                    {
                        return;
                    }
                    W16(U32(0x800941D8u) + 0xC, 3);
                    FUN_80056670(0x7C, 0xC0, 0x1600);
                    iVar1 = (int)FUN_80056670(0xE7, 0x70, 0x1800);
                    W32(0x800944B8u, (uint)(iVar1 + 1));
                    W32(0x80094674u, (uint)iVar6);
                    return;
                }
                if (S32(0x80094674u) + 1 != 0x20)
                {
                    W32(0x80094674u, (uint)(S32(0x80094674u) + 1));
                    return;
                }
                W32(0x80094674u, (uint)(S32(0x80094674u) + 1));
                W32(0x80093D60u, 5);
                W16(U32(0x800941D4u) + 0xC, 0);
                return;
            }

            int proximoEstado;
            int blocoSom;
            if (S32(0x80093D60u) == 1)
            {
                if (!FUN_800473b0(unchecked((int)0xF6280000)))
                {
                    return;
                }
                proximoEstado = 2;
                blocoSom = S32(0x800941CCu);
            }
            else if (S32(0x80093D60u) == 3)
            {
                if (!FUN_8004732c(0x4200000))
                {
                    return;
                }
                proximoEstado = 4;
                blocoSom = S32(0x800941DCu);
            }
            else if (S32(0x80093D60u) == 5)
            {
                if (!FUN_8004732c(unchecked((int)0xF1780000)))
                {
                    return;
                }
                proximoEstado = 6;
                blocoSom = S32(0x800941D4u);
            }
            else
            {
                return;
            }
            W32(0x80093D60u, (uint)proximoEstado);
            W32(0x80094674u, 0);
            W8(0x80093DD9u, 0);
            W16((uint)blocoSom + 0xC, 3);
            return;
        }

        if ((S32(0x80093DB0u) & 1) == 0)
        {
            if (S32(0x80093DA8u) == 0)
            {
                if (S32(0x80093DB4u) == 0)
                {
                    W32(0x80093DACu, 0);
                    W8(0x80093DD9u, 1);
                    if (S32(0x80094674u) == 0)
                    {
                        FUN_80056670(0x7C, 0xFF, 0x1700);
                        FUN_80056670(0xEA, 0xFF, 0x1800);
                    }
                    // C: ((DAT_80093db0 & 2) != 0 || 0x3c < DAT_80093dd0) e, no operador vírgula,
                    // DAT_80094674 = DAT_80094674 + 1; o teste é o valor novo == 0x20.
                    if ((S32(0x80093DB0u) & 2) != 0 || 0x3C < S32(0x80093DD0u))
                    {
                        W32(0x80094674u, (uint)(S32(0x80094674u) + 1));
                        if (S32(0x80094674u) == 0x20)
                        {
                            W8(0x80093DD9u, 0);
                            W32(0x80093DB4u, 1);
                        }
                    }
                }
                else if (S32(0x80093DB4u) == 1)
                {
                    W8(0x80093DD9u, 0);
                    if (0 < S32(0x80093DBCu))
                    {
                        W32(0x80093DB4u, (uint)S32(Enderecos.g_level));
                    }
                }
                else if (S32(0x80093DB4u) == 2 && 0x3C < S32(0x80093DD0u))
                {
                    if (S32(0x80094674u) == 0x1E)
                    {
                        FUN_80056670(0x7C, 0xFF, 0x1700);
                    }
                    iVar1 = 0;
                    iVar6 = 0;
                    do
                    {
                        iVar7 = (int)FUN_800196a4(iVar1);
                        if (iVar7 == 0 && 0x2000000 < S32(0x800B4348u + (uint)iVar6))
                            break;
                        iVar1 = iVar1 + 1;
                        iVar6 = iVar6 + 0xF4;
                    } while (iVar1 < 8);
                    if (U8(0x80094670u) == 1)
                    {
                        if (iVar1 == 8 && 0 < S32(0x80094674u))
                        {
                            W32(0x80094674u, (uint)(S32(0x80094674u) - 1));
                        }
                        if (U8(0x80093DD9u) == 1)
                        {
                            if (0 < S32(0x80094674u))
                            {
                                W32(0x80094674u, (uint)(S32(0x80094674u) - 1));
                            }
                            if (S32(0x80094674u) == 0)
                            {
                                W32(0x80093DB4u, 0);
                                W32(0x80093DA8u, (uint)(S32(0x80093DA8u) + 1));
                            }
                        }
                    }
                    else
                    {
                        W8(0x800941A4u, 1);
                        W16(U32(0x800941C8u) + 0xC, 0);
                    }
                }
            }
            if (0 < S32(0x80093DA8u))
            {
                iVar6 = S32(0x80093DACu) + 1;
                if (0x3F < S32(0x80093DACu))
                    goto Lab_8001e4b0;
                W32(0x80093DACu, (uint)iVar6);
            }
        }
        else
        {
            if (0x800 < S32(0x80093DA8u))
            {
                iVar6 = S32(0x80093DACu) - 1;
                if (S32(0x80093DACu) < 2)
                    goto Lab_8001e4b0;
                W32(0x80093DACu, (uint)iVar6);
            }
        }
    Lab_8001e4b0: // C: LAB_8001e4b0
        W32(0x80093DA8u, (uint)(S32(0x80093DA8u) + S32(0x80093DACu)));
        FUN_80056840(U32(0x800944B8u), S32(0x80093DACu) * 4 + 0x1400);
        iVar6 = S32(0x80094620u);
        if (0xFFF < S32(0x80093DA8u))
        {
            W32(0x80093DA8u, (uint)(S32(0x80093DA8u) - 0x1000));
            W32(0x80093DB0u, (uint)(S32(0x80093DB0u) + 1));
        }
        iVar1 = S32(0x80093DA8u) * 0x600;
        if (iVar1 < 0)
        {
            iVar1 = iVar1 + 0xFFF;
        }
        iVar1 = ((iVar1 >> 0xC) + -0xE10) * 0x8000;
        iVar7 = 0;
        do
        {
            iVar5 = iVar6 + iVar7;
            iVar7 = iVar7 + 1;
            // C: (&DAT_800b89f8)[iVar5 * 9] e [(iVar5 + 4) * 9] (array de undefined4).
            W32(0x800B89F8u + (uint)(iVar5 * 9 * 4), (uint)iVar1);
            W32(0x800B89F8u + (uint)((iVar5 + 4) * 9 * 4), (uint)iVar1);
            iVar1 = iVar1 + 0x3000000;
        } while (iVar7 < 4);
        FUN_800581a8();
        return;
    }
}
