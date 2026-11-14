// PS1 0x8001100C  FUN_8001100c
// Traduzido de: referencia/GAME/8001100C_FUN_8001100c.c
// Assembly escrito à mão: o aviso "instruction overlaps" (0x800111F4) é um desvio para o delay slot
// do beq em 0x800111F0. O "sw t1, 0x8(t0)" executa nos dois caminhos, por isso o C escreve puVar6[2]
// nos dois ramos do if. 0x001FE800 é RAM (endereço físico, sem o 0x80000000).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001100C)]
    public static void FUN_8001100c(uint param_1, int param_2, int param_3)
    {
        uint uVar1;
        uint uVar2;
        uint uVar3;
        uint puVar4;    // undefined4*
        int iVar5;
        uint puVar6;    // uint*
        int iVar7;
        uint puVar8;    // undefined4*
        uint puVar9;    // undefined2*
        uint puVar10;   // undefined2*
        uint uVar11;
        uint uVar12;
        uint uVar13;
        uint uVar14;
        int iVar15;
        int iVar16;
        uint uVar17;
        uint uVar18;
        uint uVar19;
        uint puVar20;   // uint*
        uint piVar21;   // int*

        uVar17 = (uint)(param_2 << 1);
        uVar19 = (uint)(param_3 << 7);
        setCopControlWord(2, 0, U32(U32(0x8008D494)));
        setCopControlWord(2, 0x800, U32(U32(0x8008D494) + 1 * 4));
        setCopControlWord(2, 0x1000, U32(U32(0x8008D494) + 2 * 4));
        setCopControlWord(2, 0x1800, U32(U32(0x8008D494) + 3 * 4));
        setCopControlWord(2, 0x2000, U32(U32(0x8008D494) + 4 * 4));
        setCopControlWord(2, 0x2800, S32(U32(0x8008D494) + 5 * 4) >> 0x10);
        setCopControlWord(2, 0x3000, S32(U32(0x8008D494) + 6 * 4) >> 0x10);
        setCopControlWord(2, 0x3800, S32(U32(0x8008D494) + 7 * 4) >> 0x10);
        puVar4 = 0x001FE800;   // &DAT_001fe800
        puVar9 = 0x1F800000;   // &DAT_1f800000
        iVar16 = 0x11;
        iVar7 = -0x800;
        do
        {
            iVar15 = 6;
            iVar5 = 0xF800;
            setCopReg(2, 0x800, iVar7);
            setCopReg(2, 0x1800, iVar7);
            setCopReg(2, 0x2800, iVar7);
            do
            {
                puVar10 = puVar9;
                puVar8 = puVar4;
                setCopReg(2, 0, iVar5);
                setCopReg(2, 0x1000, iVar5 + 0x100);
                setCopReg(2, 0x2000, iVar5 + 0x200);
                iVar5 = iVar5 + 0x300;
                copFunction(2, 0x280030);
                iVar15 = iVar15 + -1;
                uVar1 = getCopReg(2, 0xC);
                W32(puVar8, uVar1);
                uVar1 = getCopReg(2, 0xD);
                W32(puVar8 + 1 * 4, uVar1);
                uVar1 = getCopReg(2, 0xE);
                W32(puVar8 + 2 * 4, uVar1);
                uVar1 = getCopReg(2, 0x8800);
                uVar2 = getCopReg(2, 0x9000);
                uVar3 = getCopReg(2, 0x9800);
                W16(puVar10, (ushort)(short)uVar1);
                W16(puVar10 + 1 * 2, (ushort)(short)uVar2);
                W16(puVar10 + 2 * 2, (ushort)(short)uVar3);
                puVar4 = puVar8 + 3 * 4;
                puVar9 = puVar10 + 3 * 2;
            } while (iVar15 != 0);
            iVar16 = iVar16 + -1;
            puVar4 = puVar8 + 2 * 4;
            puVar9 = puVar10 + 2 * 2;
            iVar7 = iVar7 + 0x100;
        } while (iVar16 != 0);
        piVar21 = U32(0x8008D4B4) + 4;   // (int *)(DAT_8008d4b4 + 4): DAT_8008d4b4 é undefined4, soma em bytes
        puVar20 = U32(piVar21);
        iVar7 = 0x10;
        uVar13 = 0;
        do
        {
            iVar16 = 0x10;
            puVar6 = U32(0x8008D4B0);
            do
            {
                uVar14 = uVar13;
                uVar18 = uVar17 & 0x7E;
                uVar19 = uVar19 & 0x1F80;
                iVar5 = (int)S16(0x8009F870 + uVar18 + uVar19);
                iVar16 = iVar16 + -1;
                W32(0x8008D4B0, puVar6);
                if ((((uint)(iVar5 + 4) & 0xFFFF) != 0) && (0 < S16((uVar14 >> 1) + 0x1F800000)) &&
                    (0 < S16((uVar14 >> 1) + 0x1F800024)))
                {
                    uVar17 = U32(0x001FE800 + uVar14);
                    uVar13 = U32(0x001FE804 + uVar14);
                    uVar11 = U32(uVar14 + 0x1FE844);
                    uVar12 = U32(uVar14 + 0x1FE848);
                    if ((((uVar17 & 0xFFFF) < 0x140) || ((uVar13 & 0xFFFF) < 0x140)) ||
                        ((uVar11 & 0xFFFF) < 0x140))
                    {
                        W32(puVar6 + 2 * 4, uVar17);
                    }
                    else
                    {
                        W32(puVar6 + 2 * 4, uVar17);
                        if (0x13F < (uVar12 & 0xFFFF)) goto LAB_80011248;
                    }
                    W32(puVar6 + 4 * 4, uVar13);
                    W32(puVar6 + 6 * 4, uVar11);
                    W32(puVar6 + 8 * 4, uVar12);
                    iVar5 = iVar5 * 4;
                    uVar17 = U32(0x800A876C + (uint)iVar5);
                    uVar1 = U32(0x800A8770 + (uint)iVar5);
                    W32(puVar6 + 3 * 4, U32(0x800A8768 + (uint)iVar5));
                    W32(puVar6 + 5 * 4, uVar17);
                    W16(puVar6 + 7 * 4, (ushort)(short)uVar1);
                    W16(puVar6 + 9 * 4, (ushort)(short)(uVar1 >> 0x10));
                    W32(puVar6 + 1 * 4, U32(0x8008D4BC));
                    W32(puVar6, puVar20 | 0x9000000);
                    W32(0x8008D4B0, puVar6 + 10 * 4);
                    puVar20 = puVar6;
                }
            LAB_80011248:
                uVar17 = uVar18 - 2;
                puVar6 = U32(0x8008D4B0);
                uVar13 = uVar14 + 4;
            } while (iVar16 != 0);
            iVar7 = iVar7 + -1;
            uVar17 = uVar18 + 0x1E;
            uVar19 = uVar19 - 0x80;
            uVar13 = uVar14 + 8;
            if (iVar7 == 0)
            {
                W32(piVar21, puVar20);
                W32(0x8008D4BC, 0x2D000000);
                return;
            }
        } while (true);
    }
}
