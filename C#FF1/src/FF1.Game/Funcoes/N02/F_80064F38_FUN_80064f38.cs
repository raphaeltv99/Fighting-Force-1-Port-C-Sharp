// PS1 0x80064F38  FUN_80064f38
// Traduzido de: referencia/GAME/80064F38_FUN_80064f38.c
// Faixas/overlay do HUD por fase: g_level - 8U < 2 (sltiu) e g_level == 10 pintam faixas via
// FUN_80064d34; g_level == 4 usa altura 0x40 e cor 0x1066 em 0x8008D4C8 (senao 0xA0).
// O teste 0 < DAT_8008d4d0 - iVar9 le 32 bits (lw + subu + blez), mas as coordenadas vem de lhu
// (S16/U16 com cast para short nos sh); 0x8008D4C8 e lbu (canal R) e 32 bits (sra 2/7 + and -8)
// nos dois canais seguintes, por isso U8 no primeiro e S32 nos demais.
// Depois monta POLY_G4 (0x24) + 3 SPRT (0x14) + DR_MODE (0xC) no cursor 0x8008D4B0, todos com
// FUN_80011e40(0x8008D4B4, prim); SetShadeTex(a0,1) e SetDrawMode(a0,1,0,0x8E,0).
// conferir-ignora: acesso (falso positivo: o C le DAT_8008d4d0 2x nas linhas 57/58 por causa do tipo undefined4; o MIPS faz um unico lhu em 80065068 e reaproveita nos dois sh)
// Globais: 0x8008D490, 0x8008D4B0, 0x8008D4B4, 0x8008D4C8, 0x8008D4D0 e 0x80093D58 (g_level).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80064F38)]
    public static void FUN_80064f38()
    {
        short sVar1;
        int iVar2;
        short sVar3;
        short sVar4;
        byte bVar5;
        ushort uVar6;
        byte bVar7;
        byte cVar8;
        int iVar9;

        if (U32(Enderecos.g_level) - 8u < 2u)
        {
            FUN_80064d34(unchecked((int)0xF0000000), 0);
            FUN_80064d34(0, 0x10000000);
        }
        if (S32(Enderecos.g_level) == 10)
        {
            FUN_80064d34(unchecked((int)0xFB000000), 0x5000000);
        }
        iVar2 = S32(0x8008D4B0);
        iVar9 = 0xA0;
        if (S32(Enderecos.g_level) == 4)
        {
            iVar9 = 0x40;
            W32(0x8008D4C8, 0x1066u);
        }
        sVar1 = (short)iVar9;
        if (0 < S32(0x8008D4D0) - iVar9)
        {
            cVar8 = (byte)(U8(0x8008D4C8) << 3);
            bVar7 = (byte)((S32(0x8008D4C8) >> 2) & 0xF8);
            bVar5 = (byte)((S32(0x8008D4C8) >> 7) & 0xF8);
            W32(0x8008D4B0, S32(0x8008D4B0) + 0x24);
            SetPolyG4((uint)iVar2);
            W8((uint)(iVar2 + 4), 0);
            W8((uint)(iVar2 + 5), 0);
            W8((uint)(iVar2 + 6), 0);
            W8((uint)(iVar2 + 0xC), 0);
            W8((uint)(iVar2 + 0xD), 0);
            W8((uint)(iVar2 + 0xE), 0);
            W8((uint)(iVar2 + 0x14), cVar8);
            W8((uint)(iVar2 + 0x15), bVar7);
            W8((uint)(iVar2 + 0x16), bVar5);
            W8((uint)(iVar2 + 0x1C), cVar8);
            W8((uint)(iVar2 + 0x1D), bVar7);
            W8((uint)(iVar2 + 0x1E), bVar5);
            W16((uint)(iVar2 + 8), (ushort)0);
            sVar3 = (short)U16(0x8008D4D0);
            sVar4 = (short)(sVar3 + -0x100);
            W16((uint)(iVar2 + 0xA), sVar4);
            W16((uint)(iVar2 + 0x10), (ushort)0x140);
            W16((uint)(iVar2 + 0x12), sVar4);
            W16((uint)(iVar2 + 0x18), (ushort)0);
            sVar3 = (short)((sVar3 - sVar1) + 1);
            W16((uint)(iVar2 + 0x1A), sVar3);
            W16((uint)(iVar2 + 0x20), (ushort)0x140);
            W16((uint)(iVar2 + 0x22), sVar3);
            FUN_80011e40(U32(0x8008D4B4), (uint)iVar2);
        }
        iVar2 = S32(0x8008D4B0);
        uVar6 = (ushort)((U16(0x8008D490) >> 5) & 0xFF);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
        SetSprt((uint)iVar2);
        W16((uint)(iVar2 + 0xE), (ushort)0x7C00);
        SetShadeTex((uint)iVar2, 1);
        W16((uint)(iVar2 + 8), (ushort)(uVar6 - 0x100));
        W16((uint)(iVar2 + 0xA), (short)((short)U16(0x8008D4D0) - sVar1));
        W8((uint)(iVar2 + 0xC), 0);
        W8((uint)(iVar2 + 0xD), 0);
        W16((uint)(iVar2 + 0x10), (ushort)0x100);
        W16((uint)(iVar2 + 0x12), (ushort)0x100);
        FUN_80011e40(U32(0x8008D4B4), (uint)iVar2);
        iVar2 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
        SetSprt((uint)iVar2);
        W16((uint)(iVar2 + 0xE), (ushort)0x7C00);
        SetShadeTex((uint)iVar2, 1);
        W16((uint)(iVar2 + 8), uVar6);
        W16((uint)(iVar2 + 0xA), (short)((short)U16(0x8008D4D0) - sVar1));
        W8((uint)(iVar2 + 0xC), 0);
        W8((uint)(iVar2 + 0xD), 0);
        W16((uint)(iVar2 + 0x10), (ushort)0x100);
        W16((uint)(iVar2 + 0x12), (ushort)0x100);
        FUN_80011e40(U32(0x8008D4B4), (uint)iVar2);
        iVar2 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
        SetSprt((uint)iVar2);
        W16((uint)(iVar2 + 0xE), (ushort)0x7C00);
        SetShadeTex((uint)iVar2, 1);
        W16((uint)(iVar2 + 8), (ushort)(uVar6 + 0x100));
        W16((uint)(iVar2 + 0xA), (short)((short)U16(0x8008D4D0) - sVar1));
        W8((uint)(iVar2 + 0xC), 0);
        W8((uint)(iVar2 + 0xD), 0);
        W16((uint)(iVar2 + 0x10), (ushort)0x100);
        W16((uint)(iVar2 + 0x12), (ushort)0x100);
        FUN_80011e40(U32(0x8008D4B4), (uint)iVar2);
        iVar2 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0xC);
        SetDrawMode((uint)iVar2, 1u, 0u, (ushort)0x8E, 0u);
        FUN_80011e40(U32(0x8008D4B4), (uint)iVar2);
        return;
    }
}
