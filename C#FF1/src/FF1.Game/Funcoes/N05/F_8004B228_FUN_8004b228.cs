// PS1 0x8004B228  FUN_8004b228
// Traduzido de: referencia/GAME/8004B228_FUN_8004b228.c
// Interpretador da tabela de eventos apontada por 0x800946B8. Primeiro atualiza o contador
// 0x80093D40 (31 quadros -> reset de estado), sai se 0x80093DD9 estiver ligado ou se
// FUN_8004be28() == 0x80093E1C. Com 0x80093DBC == 0 le o proximo codigo de evento e o despacha
// (1..0x14: pausa/musica/editor de camera/spawnem de registros em 0x8009A3DE); com 0x80093DBC != 0
// conta os quadros em 0x80093DC4 e, ao zerar, le um registro de 6 shorts (tipo, x, z, y, 2 ids)
// para make_baddie, preenche os campos por tipo em 0x800B43B8..0x800B43D4, resolve os ids por
// FUN_800167c4 e aplica as variantes 0xCB/0xCD/0xCF/0x11F antes de FUN_8004c4d8/FUN_80011a50/
// FUN_8001ae7c. Decrementa os contadores e devolve 0 (ou -1 quando a tabela termina).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004B228)]
    public static int FUN_8004b228()
    {
        int d40 = S32(0x80093D40u);
        if (0 < d40)
        {
            d40 = d40 + 1;
            W32(0x80093D40u, unchecked((uint)d40));
            if (0x1E < d40)
            {
                W32(0x80093D60u, 1u);
                W32(0x80093DD0u, 0u);
                FUN_80014808();
                W32(0x800B431Cu, 0xFFFFFFFFu); // C: DAT_800b431c = 0xffffffff
                W32(0x800B4410u, 0xFFFFFFFFu);
                W32(0x80093D40u, 0u);
            }
        }
        if (U8(0x80093DD9u) != 0)
        {
            return 0;
        }
        if (FUN_8004be28() == S32(0x80093E1Cu))
        {
            return 0;
        }
        if (S32(0x80093DBCu) == 0)
        {
            uint p = U32(0x800946B8u);
            int evento = S16(p);
            if (evento == -1)
            {
                return -1; // C: return 0xffffffff;
            }
            W32(0x800946B8u, p + 2u);
            if (evento == 3)
            {
                W8(0x80093DD9u, 1);
                if (S32(Enderecos.g_level) == 6)
                {
                    W32(0x80093D40u, 1u);
                    goto LAB_8004b784;
                }
                W32(0x80093D60u, 1u);
                goto LAB_8004b784;
            }
            if (evento == 2)
            {
                W8(0x80093DD9u, 1);
                W8(0x800941A4u, 1);
                W32(0x800941B8u, 1u);
                if (S32(Enderecos.g_level) != 3)
                {
                    W16(U32(0x800941C8u) + 0xCu, 0); // C: *(undefined2 *)(DAT_800941c8 + 0xc) = 0
                }
                goto LAB_8004b784;
            }
            if (evento == 4)
            {
                W8(0x80093DD9u, 1);
                W32(0x80093D60u, 1u);
                goto LAB_8004b784;
            }
            if (evento == 6 || evento == 8)
            {
                W8(0x80093DD9u, 1);
                goto LAB_8004b784;
            }
            if (evento == 7)
            {
                W8(0x80094670u, 0);
                goto LAB_8004b784;
            }
            if (evento == 9)
            {
                W16(U32(0x800941CCu) + 0xCu, 0); // C: *(undefined2 *)(DAT_800941cc + 0xc) = 0
                W8(0x80093DD9u, 1);
                W16(unchecked((uint)S32(U32(0x800941CCu) + 0x14u) + 0x1Au), 1);
                goto LAB_8004b784;
            }
            if (evento == 0xA)
            {
                W8(0x80093DD9u, 1);
                W8(0x800941A4u, 1);
                goto LAB_8004b784;
            }
            if (evento == 0xB || evento == 0x10)
            {
                W32(0x80094198u, 0x400u);
                W8(0x80093E00u, 1);
                W32(0x80093DFCu, 0xF0u);
                W8(0x80093DD9u, 1);
                FUN_8002a154();
                uint q = U32(0x800946B8u);
                W16(0x80093DECu, U16(q));
                W16(0x80093DEEu, U16(q + 2u));
                W32(0x800946B8u, q + 4u);
                if (evento == 0x10)
                {
                    W32(0x80093DF0u, unchecked((uint)S16(q + 4u)));
                    W32(0x800946B8u, q + 6u);
                }
                else
                {
                    W32(0x80093D60u, 2u);
                }
                W32(U32(0x800947C8u) + 8u, 0xFD000000u); // C: *(undefined4 *)(DAT_800947c8 + 8) = 0xfd000000
                goto LAB_8004b784;
            }
            if (evento == 0xC)
            {
                FUN_8002a154();
                uint q = U32(0x800946B8u);
                W16(0x80093DECu, U16(q));
                W16(0x80093DEEu, U16(q + 2u));
                W8(0x80093E00u, 0);
                W32(0x80093DF8u, 0u);
                W32(0x80093DF4u, 0u);
                W32(0x800946B8u, q + 4u);
                goto LAB_8004b784;
            }
            if (evento == 0xE)
            {
                W8(0x80093E00u, 1);
                W32(0x80093DFCu, 0xF0u);
                W8(0x80093DD9u, 1);
                FUN_8003efec();
                goto LAB_8004b784;
            }
            if (evento == 0xF)
            {
                W8(0x80093DD9u, 1);
                W32(0x80093D60u, 1u);
                W16(U32(0x800941CCu) + 0xCu, 0);
                goto LAB_8004b784;
            }
            if (unchecked((uint)(evento - 0x11)) < 2u)
            {
                W8(0x80093DD9u, 1);
                W32(0x80093DBCu, 0u);
                uint v1 = U32(0x800946B8u);
                W32(0x800946B8u, v1 + 2u);
                int contagem = S16(v1);
                if (contagem <= 0)
                {
                    return 0;
                }
                while (0 < contagem)
                {
                    uint v2 = U32(0x800946B8u);
                    W32(0x800946B8u, v2 + 4u);
                    int tipoReg = 0x1CC;
                    if ((contagem & 1) != 0 && evento == 0x12)
                    {
                        tipoReg = 0x1CE;
                    }
                    int iVar8 = FUN_800168bc(tipoReg, S16(v2) << 0x10, 0, S16(v2 + 2u) << 0x10, 0x8000);
                    uint r = U32(0x800946B8u);
                    W32(0x800946B8u, r + 8u);
                    uint rec = unchecked((uint)iVar8) * 0x24u;
                    W16(0x8009A3DEu + rec, U16(r));       // C: (&DAT_8009a3de)[iVar8 * 0x12]
                    W16(0x8009A3E0u + rec, U16(r + 2u));  // C: (&DAT_8009a3e0)[iVar8 * 0x12]
                    W16(0x8009A3E2u + rec, U16(r + 4u));  // C: *(short *)(&DAT_8009a3e2 + iVar12)
                    W16(0x8009A3E4u + rec, U16(r + 6u));  // C: *(short *)(&DAT_8009a3e4 + iVar12)
                    W16(0x8009A3E8u + rec, unchecked((ushort)rand())); // C: = rand();
                    W32(0x80094198u, 1u);
                    contagem--;
                }
                return 0;
            }
            if (evento == 0x13)
            {
                W32(0x80094198u, 0u);
            }
            else if (evento == 0x14)
            {
                W8(0x80093DD9u, 1);
                W32(0x80093D60u, U32(0x80093D60u) + 1u);
            }
        LAB_8004b784:
            uint t = U32(0x800946B8u);
            W32(0x800946B8u, t + 2u);
            int eDbc = S16(t);
            W32(0x800946B8u, t + 4u);
            int eE1c = S16(t + 2u);
            W32(0x800946B8u, t + 6u);
            int eE18 = S16(t + 4u);
            W32(0x80094798u, 0xFFFFFFFFu); // C: DAT_80094798 = 0xffffffff
            W32(0x800947D8u, 0u);
            W32(0x80093DBCu, unchecked((uint)eDbc));
            W32(0x80093DC0u, unchecked((uint)eDbc));
            W32(0x80093E18u, unchecked((uint)eE18));
            W32(0x80093E1Cu, unchecked((uint)eE1c));
            W32(0x800944DCu, unchecked((uint)eE18));
            return 0;
        }
        if (S32(0x80093DC0u) < 1)
        {
            return 0;
        }
        if (U32(0x80093DC4u) == 0)
        {
            uint p = U32(0x800946B8u);
            W32(0x800946B8u, p + 2u);
            W32(0x80093DC4u, unchecked((uint)S16(p)));
            return 0;
        }
        uint dc4 = U32(0x80093DC4u) - 1u;
        W32(0x80093DC4u, dc4);
        if (dc4 != 0)
        {
            return 0;
        }
        uint v = U32(0x800946B8u);
        int tipo = S16(v);
        int sx16 = S16(v + 2u) << 0x10;   // C: iVar8 = *(v+1) * 0x10000
        int sz16 = S16(v + 4u) << 0x10;   // C: iVar12 = *(v+2) * 0x10000
        int y = S16(v + 6u);              // C: sVar3 = DAT_800946b8[3]
        int a5 = S16(v + 8u);             // C: *psVar7 (psVar7 = DAT_800946b8 + 4; psVar1 = DAT_800946b8 + 5)
        int a6 = S16(v + 0xAu);           // C: *psVar1
        W32(0x800946B8u, v + 0xCu);
        if (U8(0x80093E00u) != 0)
        {
            sx16 = unchecked(sx16 + (int)(U32(0x80093DF4u) << 0x10));
            sz16 = unchecked(sz16 + (int)(U32(0x80093DF8u) << 0x10));
        }
        int som = S32(0x800B3BE8u + unchecked((uint)tipo) * 4u); // C: uVar13 = (&DAT_800b3be8)[iVar6]
        int iVar9 = make_baddie(tipo, unchecked((uint)sx16), unchecked((uint)sz16), unchecked((ushort)y),
                                unchecked((byte)a5), unchecked((ushort)a6), 0u);
        uint s1 = 0x800B4318u + unchecked((uint)iVar9) * 0xF4u; // C: puVar14 = &g_chars + iVar9 * 0x3d
        if (unchecked((uint)(tipo - 0x2C)) < 2u || tipo == 0x2E)
        {
            int iVar11 = make_baddie(0x33, unchecked((uint)sx16), unchecked((uint)sz16), unchecked((ushort)y), 0, 0, 0u);
            W16(0x800B4370u + unchecked((uint)iVar9) * 0xF4u, unchecked((ushort)iVar11)); // C: (&DAT_800b4370)[iVar9 * 0x7a]
            W16(0x800B4370u + unchecked((uint)iVar11) * 0xF4u, unchecked((ushort)iVar9));
        }
        if (tipo == 0x1C)
        {
            W32(s1 + 0xA0u, 0x800B3E90u); // C: *(undefined4 **)(&DAT_800b43b8 + iVar10) = &DAT_800b3e90
        }
        else if (tipo == 0x20)
        {
            W32(s1 + 0xA0u, 0x8009CD48u);
        }
        else if (tipo == 0x30)
        {
            W32(s1 + 0xA0u, 0x80099F40u);
        }
        else if (tipo == 0x32)
        {
            W32(s1 + 0xA0u, 0x8009E3D0u);
        }
        else
        {
            W32(s1 + 0xA0u, 0x800AEE90u);
        }
        uint p2 = U32(0x800946B8u);
        int t2 = S16(p2);
        int v2b = S16(p2 + 2u);
        W32(0x800946B8u, p2 + 4u);
        W32(s1 + 0xA8u, unchecked((uint)v2b)); // C: *(int *)(&DAT_800b43c0 + iVar10) = (int)sVar3
        if (unchecked((uint)(t2 - 1)) < 2u && S32(0x800940B0u) <= v2b)
        {
            W32(s1 + 0xA8u, U32(0x800940B0u) - 1u);
            t2 = 2;
        }
        int iVar11b = S32(s1 + 0xB4u); // C: iVar11 = (&DAT_800b43cc)[iVar9 * 0x3d]
        W32(s1 + 0xA4u, unchecked((uint)t2)); // C: *(int *)(&DAT_800b43bc + iVar10) = iVar6
        uint p3 = U32(0x800946B8u);
        int espec = S16(p3);
        W32(0x800946B8u, p3 + 2u);
        W32(s1 + 0xB8u, unchecked((uint)espec)); // C: (&DAT_800b43d0)[iVar9 * 0x3d] = *DAT_800946b8
        W32(s1 + 0xBCu, 0u);                    // C: *(undefined4 *)(&DAT_800b43d4 + iVar10) = 0
        uint uVar15 = U8(unchecked((uint)(S32(s1 + 0xB8u) * 8 + iVar11b))); // C: *(byte *)(iVar6 * 8 + iVar11)
        int id1 = S16(p3 + 2u);
        W32(0x800946B8u, p3 + 4u);
        uint mascara = U32(0x80084F90u + uVar15 * 0x10u); // C: (&DAT_80084f90)[uVar15 * 4] — MIPS: lw 0xc(0x80084f84 + u8*16)
        uint idBits1 = U32(0x800846B8u + unchecked((uint)(id1 * 4))); // C: *(uint *)(&DAT_800846b8 + iVar6 * 4)
        if (id1 == -1 || (idBits1 & mascara) != (idBits1 & 0xFFFFu))
        {
            W8(s1 + 0x7Eu, 0xFF); // C: *(undefined1 *)((int)&DAT_800b4394 + iVar10 + 2) = 0xff
        }
        else
        {
            W8(s1 + 0x7Eu, unchecked((byte)FUN_800167c4(id1, sx16, 1, sz16, 0)));
        }
        uint p4 = U32(0x800946B8u);
        int id2 = S16(p4);
        W32(0x800946B8u, p4 + 2u);
        uint idBits2 = U32(0x800846B8u + unchecked((uint)(id2 * 4)));
        if (id2 == -1 || (idBits2 & mascara) != (idBits2 & 0xFFFFu))
        {
            W8(s1 + 0x7Du, 0xFF); // C: *(undefined1 *)((int)&DAT_800b4394 + iVar10 + 1) = 0xff
        }
        else
        {
            W8(s1 + 0x7Du, unchecked((byte)FUN_800167c4(id2, sx16, 1, sz16, 0)));
        }
        uint p5 = U32(0x800946B8u);
        int espec2 = S16(p5);
        W32(0x800946B8u, p5 + 2u);
        if (espec2 == -1)
        {
            W32(s1, 0u);                    // C: *puVar14 = 0
            W32(s1 + 0xCu, 0xFFFFFFFFu);    // C: (&DAT_800b4324)[iVar9 * 0x3d] = 0xffffffff
            W32(s1 + 4u, 0xFFFFFFFFu);      // C: (&DAT_800b431c)[iVar9 * 0x3d] = 0xffffffff
            goto LAB_8004bd84;
        }
        if (espec2 == 0xCB)
        {
            if (S32(Enderecos.g_level) == 8)
            {
                FUN_80056670(0xE4, 0xA0, 0x1800);
            }
            if (S32(Enderecos.g_level) == 2)
            {
                FUN_800313fc(S32(s1 + 0x28u), 0xFDC00000u, S32(s1 + 0x30u)); // C: FUN_800313fc((&DAT_800b4340)[...], 0xfdc00000, (&DAT_800b4348)[...])
                FUN_80056670(0x14, 0xFF, 0x1800);
                FUN_80056670(0x7F, 0x80, 0x1B00);
            }
            goto LAB_8004bc60;
        }
        else if (espec2 == 0xCD)
        {
            goto LAB_8004bc60;
        }
        // MIPS 0x8004BC54: bne s2, 0xCD, 0x8004BC68 — o store 0xFD800000 em +0x2C só
        // acontece para espec 0xCB/0xCD; os demais pulam direto para 0x8004BC68.
        if (espec2 != 0xCD)
        {
            goto LAB_8004bc68;
        }
    LAB_8004bc60:
        W32(s1 + 0x2Cu, 0xFD800000u); // C: (&DAT_800b4344)[iVar9 * 0x3d] = 0xfd800000
    LAB_8004bc68:
        if (espec2 == 0xCF)
        {
            W32(0x80091BF8u, 2u);
            W32(s1 + 0x2Cu, 0xED400000u);
        }
        if (espec2 == 0x11F)
        {
            int iVar8 = S32(0x80093DA8u);
            uint iVar12 = 0x2480u;
            if (0x247F < iVar8)
            {
                iVar8 = unchecked((iVar8 - 0x2480) % 0xD80);
                iVar12 = 0xD80u;
            }
            W32(s1 + 0x2Cu, iVar12 - unchecked((uint)iVar8)); // C: (&DAT_800b4344)[...] = iVar12 - iVar8
            W16(s1 + 0x50u, 10); // C: (&DAT_800b4368)[iVar9 * 0x7a] = 10
            int iVar8b = S32(s1 + 0x2Cu);
            W32(s1 + 0x2Cu, unchecked((uint)(iVar8b * -0x10000 + 0x7B0)));
        }
        FUN_8004c4d8(unchecked((int)s1), som, espec2);
        int id3 = S16(s1 + 0x34u); // C: (short)(&DAT_800b434c)[iVar9 * 0x7a]
        FUN_80011a50(S32(0x80081720u + unchecked((uint)(id3 * 4))), s1,
                     unchecked((int)(0x800BA210u + unchecked((uint)iVar9) * 0x7Eu * 4u))); // C: &DAT_800ba210 + iVar9 * 0x7e (undefined4*)
        FUN_8001ae7c(unchecked((int)s1));
    LAB_8004bd84:
        if (U8(0x80093E00u) != 0 && S32(U32(0x800940ACu)) == 0x30E && U32(0x80093D60u) == 1)
        {
            W16(s1 + 0x34u, 0xFFFF); // C: (&DAT_800b434c)[iVar9 * 0x7a] = 0xffff
            W32(0x80093DBCu, U32(0x80093DBCu) - 1u);
        }
        W32(0x80093DC0u, U32(0x80093DC0u) - 1u);
        return 0;
    }
}
