// PS1 0x80064380  FUN_80064380
// Traduzido de: referencia/GAME/80064380_FUN_80064380.c
// Fundo rotacionado com escala 0x8000000 (lui 0x800; o negativo vem de 0xF8000000 = -0x8000000)
// e brilho das tabelas 0x80093B10/0x80093B50 indexadas por ((S16(0x8008D490) + 0x800) >> 12) & 0xF;
// mesmo esquema de FUN_80063eec, mas usando FUN_800112a4. Depois monta um POLY_F4 de 0x18 bytes
// no cursor 0x8008D4B0 (SetPolyF4 0x8006E798 e SetSemiTrans 0x8006E6F8 com 0, nesta ordem no MIPS),
// com altura vinda de 0x8008D4D0 lida por lhu (U16, por isso (short)U16) e +0x1A no segundo par.
// conferir-ignora: acesso (falso positivo: o C le DAT_8008d4d0 2x pelo tipo undefined4 com cast para short; o MIPS faz um unico lhu em 8006457C e reaproveita nos dois sh)
// Globais: 0x8008D490, 0x8008D492, 0x8008D4A4, 0x8008D4A8, 0x8008D4AC, 0x8008D4B0, 0x8008D4B4,
// 0x8008D4D0, 0x80093B10 e 0x80093B50.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80064380)]
    public static void FUN_80064380()
    {
        short sVar1;
        int iVar2;
        uint uVar3;
        int iVar4;
        int iVar5;
        uint uVar6;

        uVar3 = U32(0x8008D4A4) & 0xFFFFFFu;
        uVar6 = U32(0x8008D4AC) & 0xFFFFFFu;
        iVar5 = (int)(~U32(0x8008D4A4)) >> 0x18;
        iVar4 = (int)(~U32(0x8008D4AC)) >> 0x18;
        if (S16(0x8008D492) < 0x2000)
        {
            iVar2 = (int)(((uint)(S16(0x8008D490) + 0x800) >> 0xC) & 0xFu) * 4;
            uVar3 = uVar3 + (uint)(S32(0x80093B10u + (uint)iVar2) * 0x800000);
            uVar6 = uVar6 + (uint)(S32(0x80093B50u + (uint)iVar2) * 0x800000);
            iVar5 = iVar5 + (S32(0x80093B10u + (uint)iVar2) >> 1);
            iVar4 = iVar4 + (S32(0x80093B50u + (uint)iVar2) >> 1);
        }
        FUN_80011c60();
        FUN_80010040();
        FUN_800100c4((int)(0x8000000u - uVar3), -S32(0x8008D4A8), (int)(0x8000000u - uVar6));
        FUN_800112a4(0u, iVar5, iVar4);
        FUN_80010028();
        FUN_80010040();
        FUN_800100c4((-0x8000000 - (int)uVar3), -S32(0x8008D4A8), (int)(0x8000000u - uVar6));
        FUN_800112a4(0u, iVar5 + 0x10, iVar4);
        FUN_80010028();
        FUN_80010040();
        FUN_800100c4((int)(0x8000000u - uVar3), -S32(0x8008D4A8), (-0x8000000 - (int)uVar6));
        FUN_800112a4(0u, iVar5, iVar4 + 0x10);
        FUN_80010028();
        FUN_80010040();
        FUN_800100c4((-0x8000000 - (int)uVar3), -S32(0x8008D4A8), (-0x8000000 - (int)uVar6));
        FUN_800112a4(0u, iVar5 + 0x10, iVar4 + 0x10);
        FUN_80010028();
        iVar4 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x18);
        SetPolyF4((uint)iVar4);
        SetSemiTrans((uint)iVar4, 0);
        W8((uint)(iVar4 + 4), 0);
        W8((uint)(iVar4 + 5), 0);
        W8((uint)(iVar4 + 6), 0);
        W16((uint)(iVar4 + 8), (ushort)0);
        sVar1 = (short)U16(0x8008D4D0);
        W16((uint)(iVar4 + 0xA), sVar1);
        W16((uint)(iVar4 + 0xC), (ushort)0x140);
        W16((uint)(iVar4 + 0xE), sVar1);
        W16((uint)(iVar4 + 0x10), (ushort)0);
        sVar1 = (short)(sVar1 + 0x1A);
        W16((uint)(iVar4 + 0x12), sVar1);
        W16((uint)(iVar4 + 0x14), (ushort)0x140);
        W16((uint)(iVar4 + 0x16), sVar1);
        FUN_80011e40(U32(0x8008D4B4), (uint)iVar4);
        return;
    }
}
