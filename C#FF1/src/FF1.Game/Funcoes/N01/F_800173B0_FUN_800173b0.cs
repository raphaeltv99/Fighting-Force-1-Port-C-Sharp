// PS1 0x800173B0  FUN_800173b0
// Traduzido de: referencia/GAME/800173B0_FUN_800173b0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800173B0)]
    public static void FUN_800173b0(int param_1)
    {
        byte bVar1;
        sbyte cVar2;
        byte bVar3;
        short sVar8;
        int iVar9;
        int iVar10;
        uint puVar11;
        uint puVar12;
        int iVar13;
        int iVar14;
        int iVar15;
        int iVar16;
        uint piVar17;
        uint pbVar18;
        uint pbVar19;
        uint pbVar20;
        uint pbVar21;
        uint pbVar22;
        int iVar23;

        // --- trecho 1/3 (linhas 79-139 do .c): lista de objetos do mapa, 5 bytes por registro ---
        W32(0x8009403C, 0u);
        W32(0x800942DC, 0u);
        memset(0x800B89F0u, 0, 0x1200);
        pbVar18 = (uint)(param_1 + 0x2000);
        piVar17 = 0x800B89F0u;
        bVar3 = U8(pbVar18);
        bVar1 = bVar3;
        while (bVar1 != 0xFF)
        {
            pbVar19 = pbVar18 + 1;
            iVar23 = (int)S16((uint)(((((int)(((uint)bVar3) << 0x18)) >> 0x17) + S32(0x800946BC)) - 2));
            pbVar20 = pbVar18 + 2;
            pbVar21 = pbVar18 + 3;
            pbVar22 = pbVar18 + 4;
            pbVar18 = pbVar18 + 5;
            iVar9 = ((((sbyte)U8(pbVar19)) * 0x100) + (int)U8(pbVar20)) * -0x80000;
            iVar13 = ((((sbyte)U8(pbVar21)) * 0x100) + (int)U8(pbVar22)) * -0x80000;
            if (((uint)iVar23 - 0x1DDu) < 0x56u)
            {
                iVar9 = FUN_800167c4(iVar23, iVar9, 0, iVar13, (ushort)0);
                sVar8 = (short)rand();
                W16(0x8009A3D8 + (uint)((iVar9 * 0x12) * 2), sVar8 << 1);
            }
            else if (((uint)iVar23 - 0x24Bu) < 0xAu)
            {
                iVar9 = FUN_80016654(iVar23, iVar9, 0, iVar13);
                sVar8 = (short)rand();
                W16(0x8009A3D8 + (uint)((iVar9 * 0x12) * 2), sVar8 << 1);
            }
            else
            {
                W32(piVar17 + 1 * 4, iVar9);
                W32(piVar17 + 3 * 4, iVar13);
                W32(piVar17, iVar23);
                W32(0x8009403C, S32(0x8009403C) + 1);
                if (((uint)iVar23 - 0x1D0u) < 8u)
                {
                    puVar11 = 0x800940B8u + (uint)(S32(0x800942DC) * 4);
                    W32(0x800942DC, S32(0x800942DC) + 1);
                    W32(puVar11, piVar17);
                }
                if (iVar23 == 0x1D2)
                {
                    W32(0x800942DC, S32(0x800942DC) + -1);
                    W32(0x800940D4, piVar17);
                }
                piVar17 = piVar17 + 9 * 4;
                iVar10 = (int)FUN_80034244(piVar17, iVar23, iVar9, (uint)iVar13);
                piVar17 = piVar17 + (uint)((iVar10 * 9) * 4);
                W32(0x8009403C, iVar10 + S32(0x8009403C));
                iVar10 = (int)FUN_8003eecc(piVar17, iVar23, (uint)iVar9, (uint)iVar13);
                W32(0x8009403C, iVar10 + S32(0x8009403C));
                // FUN_800406c4 recebe 4 argumentos no assembly, mas o C (e o porte) só declara
                // param_1/param_2; a2/a3 não são lidos pela função, então a chamada tem 2 argumentos.
                iVar9 = (int)FUN_800406c4(piVar17 + (uint)((iVar10 * 9) * 4), iVar23);
                piVar17 = piVar17 + (uint)((iVar10 * 9) * 4) + (uint)((iVar9 * 9) * 4);
                W32(0x8009403C, iVar9 + S32(0x8009403C));
            }
            bVar3 = U8(pbVar18);
            bVar1 = U8(pbVar18);
        }
        if (S32(Enderecos.g_level) == 1)
        {
            W32(piVar17 + 3 * 4, 0x180000u);
            W32(piVar17, 0x7Bu);
            W32(0x8009403C, S32(0x8009403C) + 1);
            puVar11 = 0x800940B8u + (uint)(S32(0x800942DC) * 4);
            W32(0x800942DC, S32(0x800942DC) + 1);
            W32(puVar11, S32(0x800940D4));
        }
        if (S32(Enderecos.g_level) == 2)
        {
            puVar11 = FUN_80030f44();
            W32(puVar11, 5u);
        }
        iVar9 = S32(0x8009403C);
        piVar17 = 0x800B89F0u;
        iVar13 = 0;
        if (0 < S32(0x8009403C))
        {
            do
            {
                iVar23 = S32(piVar17);
                if ((1u < ((uint)iVar23 - 0x1D9u)) && (iVar23 != 0x1DB))
                {
                    W32(piVar17 + 2 * 4, ((int)S16(0x800A7290 + (uint)(iVar23 * 2))) << 0x10);
                }
                iVar13 = iVar13 + 1;
                piVar17 = piVar17 + 9 * 4;
            } while (iVar13 < iVar9);
        }

        // --- trecho 2/3 (linhas 157-348 do .c): caixas de colisão de 24 bytes por registro ---
        // O C grava/relê os snapshots de DAT_800941C8/CC/D0 no laço, mas o assembly não tem
        // essas cópias: as comparações do despacho leem os próprios globais (lw 0x0(t1) etc.).
        // Os rótulos do C, que saltam para dentro de blocos (proibido no C#), viraram a cadeia de
        // if/else abaixo: LAB_800174d8 (0x800174D8), LAB_80017888 (0x80017888), LAB_800178c0
        // (0x800178C0), LAB_800178d4 (0x800178D4), LAB_800178e8 (0x800178E8), LAB_80017938
        // (0x80017938), LAB_80017950 (0x80017950), LAB_800179cc (0x800179CC) e LAB_800179d0
        // (0x800179D0).
        pbVar18 = pbVar18 + 1;
        memset(0x8009EC70u, 0, 0xC00);
        W32(0x800941CC, 0u);
        W32(0x800941C8, 0u);
        puVar12 = 0x8009EC70u;
        W32(0x8009479C, 0u);
        bVar3 = U8(pbVar18);
        bVar1 = bVar3;
        do
        {
            if (bVar1 == 0xFF)
            {
                return;
            }
            iVar9 = (int)((sbyte)bVar3);
            if (iVar9 == 0x13)
            {
                W32(0x800941CC, puVar12);
                iVar9 = 0;
            }
            else if (iVar9 == 0x14)
            {
                W32(0x800941D0, puVar12);
                iVar9 = 0x11;
            }
            else if (iVar9 == 0x15)
            {
                W32(0x800941D4, puVar12);
                iVar9 = 0;
            }
            else if (iVar9 == 0x16)
            {
                W32(0x800941D8, puVar12);
                iVar9 = 0x11;
            }
            else if (iVar9 == 0x0F)
            {
                W32(0x800941CC, puVar12);
                iVar9 = 0x11;
            }
            else if (iVar9 == 0x10)
            {
                W32(0x800941D0, puVar12);
                iVar9 = 0;
            }
            else if (iVar9 == 0x12)
            {
                W32(0x800941D4, puVar12);
                iVar9 = 0x11;
            }
            else if ((iVar9 == 0x17) || (iVar9 == 0x1A))
            {
                W32(0x800941CC, puVar12);
                iVar9 = 0;
            }
            else if (iVar9 == 0x0E)
            {
                bool temC8 = S32(0x800941C8) != 0;
                if (temC8)
                {
                    W32(0x800941CC, puVar12);
                }
                else
                {
                    W32(0x800941C8, puVar12);
                }
                iVar9 = 0;
            }
            else if (iVar9 == 0x1B)
            {
                W32(0x800941DC, puVar12);
                iVar9 = 0;
            }
            else if (iVar9 == 0x1C)
            {
                W32(0x800941E0, puVar12);
                iVar9 = 0x11;
            }
            else if ((iVar9 == 0x1D) || (iVar9 == 0x1E))
            {
                W32(0x800941D0, puVar12);
                iVar9 = 0x11;
            }
            else if (iVar9 == 0x1F)
            {
                W32(0x800941D4, puVar12);
                iVar9 = 0x11;
            }
            else if (iVar9 == 0x20)
            {
                W32(0x800941D8, puVar12);
                iVar9 = 0x11;
            }
            else if (iVar9 == 0x21)
            {
                W32(0x800941DC, puVar12);
                iVar9 = 0;
            }
            else if (iVar9 == 0x22)
            {
                W32(0x800941E0, puVar12);
                iVar9 = 0;
            }
            else if (iVar9 == 0x23)
            {
                W32(0x800941E4, puVar12);
                iVar9 = 0;
            }
            else if (iVar9 == 0x28)
            {
                W32(0x800941E8, puVar12);
                iVar9 = 0;
            }
            else if (iVar9 == 0x29)
            {
                W32(0x800941EC, puVar12);
                iVar9 = 0;
            }
            else if (iVar9 == 0x2A)
            {
                W32(0x800941F0, puVar12);
                iVar9 = 0;
            }
            else if (iVar9 == 0x25)
            {
                if (S32(0x800941CC) != 0)
                {
                    W32(0x800941D0, puVar12);
                }
                else if (S32(0x800941C8) != 0)
                {
                    W32(0x800941CC, puVar12);
                }
                else
                {
                    W32(0x800941C8, puVar12);
                }
                iVar9 = 0;
            }
            W16(puVar12 + 4 * 2, (short)iVar9);
            cVar2 = (sbyte)U8(0x80094488 + (uint)iVar9);
            W16(puVar12 + 5 * 2, (short)cVar2);
            W16(puVar12 + 6 * 2, (short)((sbyte)U8(0x800946D8 + (uint)iVar9)));
            pbVar19 = pbVar18 + 5;
            iVar9 = ((((sbyte)U8(pbVar18 + 1)) * 0x100) + (int)U8(pbVar18 + 2)) * -8;
            iVar13 = ((((sbyte)U8(pbVar18 + 3)) * 0x100) + (int)U8(pbVar18 + 4)) * -8;
            pbVar20 = pbVar18 + 6;
            pbVar21 = pbVar18 + 7;
            pbVar22 = pbVar18 + 8;
            pbVar18 = pbVar18 + 9;
            iVar23 = ((((sbyte)U8(pbVar19)) * 0x100) + (int)U8(pbVar20)) * -8;
            iVar10 = ((((sbyte)U8(pbVar21)) * 0x100) + (int)U8(pbVar22)) * -8;
            if (cVar2 == 2)
            {
                iVar16 = (iVar23 + iVar9) >> 1;
                iVar15 = (iVar10 + iVar13) >> 1;
                iVar23 = iVar9 - iVar16;
                if ((iVar9 - iVar16) < (iVar13 - iVar15))
                {
                    iVar23 = iVar13 - iVar15;
                }
            }
            else
            {
                puVar11 = 0x800B89F0u;
                iVar14 = 0;
                iVar15 = iVar13;
                iVar16 = iVar9;
                if (0 < S32(0x8009403C))
                {
                    do
                    {
                        if ((((iVar23 <= S16((uint)(((int)puVar11) + 6))) && (iVar10 <= S16((uint)(((int)puVar11) + 0xE))))) &&
                            ((S16((uint)(((int)puVar11) + 6)) <= iVar9) && (S16((uint)(((int)puVar11) + 0xE)) <= iVar13)))
                        {
                            W32(puVar12 + 10 * 2, puVar11);
                            break;
                        }
                        iVar14 = iVar14 + 1;
                        puVar11 = puVar11 + 9 * 4;
                    } while (iVar14 < S32(0x8009403C));
                }
            }
            W16(puVar12, (short)iVar23);
            W16(puVar12 + 1 * 2, (short)iVar10);
            W16(puVar12 + 2 * 2, (short)iVar16);
            W16(puVar12 + 3 * 2, (short)iVar15);
            W32(0x8009479C, S32(0x8009479C) + 1);
            bVar3 = U8(pbVar18);
            bVar1 = U8(pbVar18);
            puVar12 = puVar12 + 12 * 2;
        } while (true);
    }
}
