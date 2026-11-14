// PS1 0x800112A4  FUN_800112a4
// Traduzido de: referencia/GAME/800112A4_FUN_800112a4.c
// Assembly escrito à mão (gêmea de FUN_8001100c): o aviso "instruction overlaps" (0x800114D8) é um
// desvio para o delay slot; o C escreve puVar7[2] nos dois ramos do if. 0x001FE800 é RAM física.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800112A4)]
    public static void FUN_800112a4(uint param_1, int param_2, int param_3)
    {
        int iVar1;
        uint uVar2;
        uint uVar3;
        uint uVar4;
        uint puVar5;    // undefined4*
        int iVar6;
        uint puVar7;    // uint*
        int iVar8;
        uint uVar9;
        uint puVar10;   // undefined4*
        uint uVar11;
        uint puVar12;   // undefined2*
        uint puVar13;   // undefined2*
        uint uVar14;
        uint uVar15;
        uint uVar16;
        uint uVar17;
        int iVar18;
        int iVar19;
        uint uVar20;
        uint uVar21;
        uint uVar22;
        uint puVar23;   // uint*
        uint piVar24;   // int*

        iVar1 = 0;   // C não inicializa: é sempre atribuída no primeiro laço antes de ser usada
        uVar20 = (uint)(param_2 << 1);
        uVar22 = (uint)(param_3 << 7);
        setCopControlWord(2, 0, U32(U32(0x8008D494)));
        setCopControlWord(2, 0x800, U32(U32(0x8008D494) + 1 * 4));
        setCopControlWord(2, 0x1000, U32(U32(0x8008D494) + 2 * 4));
        setCopControlWord(2, 0x1800, U32(U32(0x8008D494) + 3 * 4));
        setCopControlWord(2, 0x2000, U32(U32(0x8008D494) + 4 * 4));
        setCopControlWord(2, 0x2800, S32(U32(0x8008D494) + 5 * 4) >> 0x10);
        setCopControlWord(2, 0x3000, S32(U32(0x8008D494) + 6 * 4) >> 0x10);
        setCopControlWord(2, 0x3800, S32(U32(0x8008D494) + 7 * 4) >> 0x10);
        puVar5 = 0x001FE800;    // &DAT_001fe800
        puVar12 = 0x1F800000;   // &DAT_1f800000
        iVar19 = 0x11;
        iVar8 = -0x800;
        do
        {
            iVar18 = 6;
            iVar6 = 0xF800;
            setCopReg(2, 0x800, iVar8);
            setCopReg(2, 0x1800, iVar8);
            setCopReg(2, 0x2800, iVar8);
            do
            {
                puVar13 = puVar12;
                puVar10 = puVar5;
                setCopReg(2, 0, iVar6);
                setCopReg(2, 0x1000, iVar6 + 0x100);
                setCopReg(2, 0x2000, iVar6 + 0x200);
                iVar6 = iVar6 + 0x300;
                copFunction(2, 0x280030);
                iVar18 = iVar18 + -1;
                uVar2 = getCopReg(2, 0xC);
                W32(puVar10, uVar2);
                uVar2 = getCopReg(2, 0xD);
                W32(puVar10 + 1 * 4, uVar2);
                uVar2 = getCopReg(2, 0xE);
                W32(puVar10 + 2 * 4, uVar2);
                uVar2 = getCopReg(2, 0x8800);
                uVar3 = getCopReg(2, 0x9000);
                uVar4 = getCopReg(2, 0x9800);
                W16(puVar13, (ushort)(short)uVar2);
                W16(puVar13 + 1 * 2, (ushort)(short)uVar3);
                W16(puVar13 + 2 * 2, (ushort)(short)uVar4);
                iVar1 = S32(0x80011590);
                puVar5 = puVar10 + 3 * 4;
                puVar12 = puVar13 + 3 * 2;
            } while (iVar18 != 0);
            iVar19 = iVar19 + -1;
            puVar5 = puVar10 + 2 * 4;
            puVar12 = puVar13 + 2 * 2;
            iVar8 = iVar8 + 0x100;
        } while (iVar19 != 0);
        piVar24 = U32(0x8008D4B4) + 8;   // (int *)(DAT_8008d4b4 + 8): soma em bytes
        puVar23 = U32(piVar24);
        iVar8 = 0x10;
        uVar16 = 0;
        do
        {
            iVar19 = 0x10;
            puVar7 = U32(0x8008D4B0);
            do
            {
                uVar17 = uVar16;
                uVar21 = uVar20 & 0x7E;
                uVar22 = uVar22 & 0x1F80;
                uVar20 = U16(0x8009F870 + uVar21 + uVar22);
                iVar19 = iVar19 + -1;
                W32(0x8008D4B0, puVar7);
                if (((uVar20 + 4 & 0xFFFF) != 0) && (0 < S16((uVar17 >> 1) + 0x1F800000)))
                {
                    iVar6 = (int)S16((uVar17 >> 1) + 0x1F800024);
                    if (0 < iVar6)
                    {
                        uVar9 = U32(0x001FE800 + uVar17);
                        uVar11 = U32(0x001FE804 + uVar17);
                        uVar16 = 0x2D000000;
                        iVar6 = iVar6 - iVar1;
                        iVar18 = iVar6 + 0x800;
                        if (iVar6 < 1)
                        {
                            if (-1 < iVar18)
                            {
                                uVar16 = (uint)(0x80 - (iVar18 >> 4));
                                uVar16 = uVar16 | 0x2C000000 | uVar16 * 0x100 | uVar16 * 0x10000;
                            }
                            uVar14 = U32(uVar17 + 0x1FE844);
                            uVar15 = U32(uVar17 + 0x1FE848);
                            if ((((uVar9 & 0xFFFF) < 0x140) || ((uVar11 & 0xFFFF) < 0x140)) ||
                                ((uVar14 & 0xFFFF) < 0x140))
                            {
                                W32(puVar7 + 2 * 4, uVar9);
                            }
                            else
                            {
                                W32(puVar7 + 2 * 4, uVar9);
                                if (0x13F < (uVar15 & 0xFFFF)) goto LAB_8001152c;
                            }
                            W32(puVar7 + 4 * 4, uVar11);
                            W32(puVar7 + 6 * 4, uVar14);
                            W32(puVar7 + 8 * 4, uVar15);
                            iVar6 = (int)(uVar20 * 4);
                            uVar20 = U32(0x800A876C + (uint)iVar6);
                            uVar2 = U32(0x800A8770 + (uint)iVar6);
                            W32(puVar7 + 3 * 4, U32(0x800A8768 + (uint)iVar6));
                            W32(puVar7 + 5 * 4, uVar20);
                            W16(puVar7 + 7 * 4, (ushort)(short)uVar2);
                            W16(puVar7 + 9 * 4, (ushort)(short)(uVar2 >> 0x10));
                            W32(puVar7 + 1 * 4, uVar16);
                            W32(puVar7, puVar23 | 0x9000000);
                            W32(0x8008D4B0, puVar7 + 10 * 4);
                            puVar23 = puVar7;
                        }
                    }
                }
            LAB_8001152c:
                uVar20 = uVar21 - 2;
                puVar7 = U32(0x8008D4B0);
                uVar16 = uVar17 + 4;
            } while (iVar19 != 0);
            iVar8 = iVar8 + -1;
            uVar20 = uVar21 + 0x1E;
            uVar22 = uVar22 - 0x80;
            uVar16 = uVar17 + 8;
            if (iVar8 == 0)
            {
                W32(piVar24, puVar23);
                W32(0x8008D4BC, 0x2D000000);
                return;
            }
        } while (true);
    }
}
