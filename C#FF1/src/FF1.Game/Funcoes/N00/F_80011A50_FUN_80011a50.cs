// PS1 0x80011A50  FUN_80011a50
// Traduzido de: referencia/GAME/80011A50_FUN_80011a50.c
// O assembly lê os valores de 4 e 2 bytes desta função byte a byte (lbu): os endereços podem ser ímpares.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80011A50)]
    public static void FUN_80011a50(int param_1, uint param_2, int param_3)   // param_2: undefined4*
    {
        sbyte cVar1;
        int iVar2;
        uint puVar3;    // ushort*
        ushort uVar4;
        int iVar5;
        uint uVar6;
        short sVar7;
        int iVar8;
        uint puVar9;    // ushort*
        uint puVar10;   // ushort*
        uint piVar11;   // int*
        uint puVar12;   // undefined4*
        uint pcVar13;   // char*

        piVar11 = U32(param_2);
        iVar8 = S32(param_2 + 1 * 4);
        if (piVar11 == 0)
        {
            return;
        }
        iVar2 = S32((uint)(param_1 + 0x14)) * 3;
        iVar5 = iVar8 + 1;
        if (S32(piVar11) == iVar5)
        {
            iVar5 = -1;
        }
        W32(param_2 + 1 * 4, iVar5);
        uVar6 = U32(piVar11 + (uint)((iVar8 + 1) * 4));                  // piVar11[iVar8 + 1]
        W32(param_2 + 7 * 4, uVar6 >> 0x10);
        puVar12 = (uint)((int)piVar11 + (int)(uVar6 & 0xFFFF) + 4);
        W32(param_2 + 4 * 4, U32(puVar12));
        W32(param_2 + 5 * 4, U32(puVar12 + 1 * 4));
        W32(param_2 + 6 * 4, U32(puVar12 + 2 * 4));
        pcVar13 = puVar12 + 0xD;                                         // (char *)((int)puVar12 + 0xd)
        puVar9 = pcVar13 + U8(puVar12 + 3 * 4);                          // *(byte *)(puVar12 + 3)
        puVar3 = (uint)(param_3 + 0xD8);
        if (iVar8 != 0)
        {
            do
            {
                iVar8 = 8;
                uVar6 = (uint)S8(pcVar13);                               // (uint)*pcVar13 (char)
                pcVar13 = pcVar13 + 1;
                puVar10 = puVar9;
                do
                {
                    puVar9 = puVar10;
                    if ((uVar6 & 1) != 0)
                    {
                        iVar8 = iVar8 + -1;
                        uVar6 = uVar6 >> 1;
                        if (iVar8 == 0)
                        {
                            iVar8 = 8;
                            uVar6 = (uint)S8(pcVar13);
                            pcVar13 = pcVar13 + 1;
                        }
                        sVar7 = (short)S8(puVar10);                      // (short)(char)*puVar10
                        puVar9 = puVar10 + 1;                            // (int)puVar10 + 1: 1 byte
                        if ((uVar6 & 1) != 0)
                        {
                            cVar1 = S8(puVar9);
                            puVar9 = puVar10 + 1 * 2;                    // puVar10 + 1 (ushort*)
                            sVar7 = (short)CONCAT11((uint)cVar1, U8(puVar10));
                        }
                        W16(puVar3, U16(puVar3) + sVar7 * 2 & 0xFFE);
                    }
                    iVar2 = iVar2 + -1;
                    puVar3 = puVar3 + 1 * 2;
                    if (iVar2 == 0)
                    {
                        return;
                    }
                    iVar8 = iVar8 + -1;
                    uVar6 = uVar6 >> 1;
                    puVar10 = puVar9;
                } while (iVar8 != 0);
            } while (true);
        }
        do
        {
            iVar8 = 8;
            uVar6 = (uint)S8(pcVar13);
            pcVar13 = pcVar13 + 1;
            do
            {
                uVar4 = 0;
                if ((uVar6 & 1) != 0)
                {
                    uVar4 = U16(puVar9);
                    puVar9 = puVar9 + 1 * 2;
                }
                iVar2 = iVar2 + -1;
                W16(puVar3, uVar4);
                puVar3 = puVar3 + 1 * 2;
                if (iVar2 == 0)
                {
                    return;
                }
                iVar8 = iVar8 + -1;
                uVar6 = uVar6 >> 1;
            } while (iVar8 != 0);
        } while (true);
    }
}
