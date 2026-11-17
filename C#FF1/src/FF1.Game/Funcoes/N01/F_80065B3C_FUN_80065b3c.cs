// PS1 0x80065B3C  FUN_80065b3c
// Traduzido de: referencia/GAME/80065B3C_FUN_80065b3c.c
// Revisado conforme docs/05_TRADUTOR.md.
// Quadro(128): FUN_800120bc grava os quatro vetores projetados em sp+0x18, sp+0x28,
// sp+0x38 e sp+0x48 (x em +0, y em +4); o F4 le x com lhu e y (em +4) com lhu - 1.
// As leituras do quadro sao de pilha escrita por FUN_800120bc (modo sombra nao ve o callee).
// 0x8008D4AC, 0x8008D4A4, 0x8008D4A8, 0x8008D4B0, 0x8008D4D0, 0x80093B98 e 0x8008D4C8/CC
// lidos com lw; 0x8008D490 e 0x8008D492 com lh/lhu; 0x80093B9A (metade alta de 0x80093B98)
// com lh. Tabela 0x800802D0: entradas de 2 bytes lidas com lh, indice (0x8008D490 >> 5).
// FUN_80011d20 e um stub sem parametros no C# (a0 = 0 no assembly).
// Cursor OT: +0x18 (F4), +0x24 (G4), +0x18 (F4), +0x14 (Sprt) x3 e +0xC (DrawMode).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80065B3C)]
    public static void FUN_80065b3c()
    {
        using var quadro = new Quadro(128);
        ushort uVar1;
        int iVar2;
        int iVar3;
        uint uVar4;
        sbyte cVar5;
        byte bVar6;
        byte bVar7;
        short sVar8;
        ushort uVar9;
        int iVar10;

        if (S32(0x8008D4AC) < -0xC000000)
        {
            FUN_80011d20();
            FUN_800101cc((int)S16(0x8008D492));
            FUN_8001033c((int)S16(0x8008D490));
            FUN_80010040();
            FUN_800100c4(-0x2000000 - S32(0x8008D4A4), -S32(0x8008D4A8), 0x7000000 - S32(0x8008D4AC));
            FUN_800120bc(0u, 0, 0u, quadro.Endereco + 0x18);
            FUN_80010028();
            FUN_80010040();
            FUN_800100c4(0x2000000 - S32(0x8008D4A4), -S32(0x8008D4A8), 0x7000000 - S32(0x8008D4AC));
            FUN_800120bc(0u, 0, 0u, quadro.Endereco + 0x28);
            FUN_80010028();
            FUN_80010040();
            FUN_800100c4(-0x6000000 - S32(0x8008D4A4), -S32(0x8008D4A8), 0xFFF0000);
            FUN_800120bc(0u, 0, 0u, quadro.Endereco + 0x38);
            FUN_80010028();
            FUN_80010040();
            FUN_800100c4(0x6000000 - S32(0x8008D4A4), -S32(0x8008D4A8), 0xFFF0000);
            FUN_800120bc(0u, 0, 0u, quadro.Endereco + 0x48);
            FUN_80010028();
            iVar2 = S32(0x8008D4B0);
            W32(0x8008D4B0, S32(0x8008D4B0) + 0x18);
            SetPolyF4((uint)iVar2);
            W8((uint)(iVar2 + 4), (byte)0);
            W8((uint)(iVar2 + 5), (byte)0);
            W8((uint)(iVar2 + 6), (byte)0);
            W16((uint)(iVar2 + 8), U16(quadro.Endereco + 0x18));
            W16((uint)(iVar2 + 0xA), (ushort)(U16(quadro.Endereco + 0x1C) - 1));
            W16((uint)(iVar2 + 0xC), U16(quadro.Endereco + 0x28));
            W16((uint)(iVar2 + 0xE), (ushort)(U16(quadro.Endereco + 0x2C) - 1));
            W16((uint)(iVar2 + 0x10), U16(quadro.Endereco + 0x38));
            W16((uint)(iVar2 + 0x12), U16(quadro.Endereco + 0x3C));
            W16((uint)(iVar2 + 0x14), U16(quadro.Endereco + 0x48));
            W16((uint)(iVar2 + 0x16), U16(quadro.Endereco + 0x4C));
            FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        }
        iVar2 = S32(0x8008D4B0);
        W32(0x80093B98, S32(0x80093B98) + (S16(0x800802D0 + (uint)((U16(0x8008D490) >> 5) * 2)) * -8));
        iVar10 = S32(0x8008D4D0) + -0x54;
        sVar8 = (short)S32(0x8008D4D0);
        if (0 < iVar10)
        {
            cVar5 = (sbyte)(((sbyte)U32(0x8008D4C8)) << 3);
            bVar7 = (byte)(((byte)(U32(0x8008D4C8) >> 2)) & 0xF8);
            bVar6 = (byte)(((byte)(U32(0x8008D4C8) >> 7)) & 0xF8);
            W32(0x8008D4B0, S32(0x8008D4B0) + 0x24);
            SetPolyG4((uint)iVar2);
            W8((uint)(iVar2 + 4), (byte)0);
            W8((uint)(iVar2 + 5), (byte)0);
            W8((uint)(iVar2 + 6), (byte)0);
            W8((uint)(iVar2 + 0xC), (byte)0);
            W8((uint)(iVar2 + 0xD), (byte)0);
            W8((uint)(iVar2 + 0xE), (byte)0);
            W8((uint)(iVar2 + 0x14), cVar5);
            W8((uint)(iVar2 + 0x15), bVar7);
            W8((uint)(iVar2 + 0x16), bVar6);
            W8((uint)(iVar2 + 0x1C), cVar5);
            W8((uint)(iVar2 + 0x1D), bVar7);
            W8((uint)(iVar2 + 0x1E), bVar6);
            W16((uint)(iVar2 + 8), (ushort)0);
            W16((uint)(iVar2 + 0xA), sVar8 + -0xD4);
            W16((uint)(iVar2 + 0x10), (ushort)0x140);
            W16((uint)(iVar2 + 0x12), sVar8 + -0xD4);
            W16((uint)(iVar2 + 0x18), (ushort)0);
            uVar9 = (ushort)iVar10;
            W16((uint)(iVar2 + 0x1A), uVar9);
            W16((uint)(iVar2 + 0x20), (ushort)0x140);
            W16((uint)(iVar2 + 0x22), uVar9);
            FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        }
        iVar2 = S32(0x8008D4B0);
        cVar5 = (sbyte)(((sbyte)U32(0x8008D4CC)) << 3);
        iVar3 = (int)(U32(0x8008D4CC) >> 2);
        iVar10 = (int)(U32(0x8008D4CC) >> 7);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x18);
        SetPolyF4((uint)iVar2);
        W8((uint)(iVar2 + 4), cVar5);
        W8((uint)(iVar2 + 5), ((byte)iVar3) & 0xF8);
        W8((uint)(iVar2 + 6), ((byte)iVar10) & 0xF8);
        W16((uint)(iVar2 + 8), (ushort)0);
        W16((uint)(iVar2 + 0xA), sVar8 + 0x2C);
        W16((uint)(iVar2 + 0xC), (ushort)0x140);
        W16((uint)(iVar2 + 0xE), sVar8 + 0x2C);
        W16((uint)(iVar2 + 0x10), (ushort)0);
        W16((uint)(iVar2 + 0x12), (ushort)0xFF);
        W16((uint)(iVar2 + 0x14), (ushort)0x140);
        W16((uint)(iVar2 + 0x16), (ushort)0xFF);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        iVar2 = S32(0x8008D4B0);
        uVar4 = (uint)((((int)(((uint)U16(0x8008D490)) << 0x10)) >> 0x15) + (int)S16(0x80093B9A));
        uVar1 = (ushort)(((ushort)uVar4) & 0xFF);
        cVar5 = (sbyte)(((int)(uVar4 & 0x100u)) >> 1);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
        SetSprt((uint)iVar2);
        W16((uint)(iVar2 + 0xE), (ushort)0x7C00);
        SetShadeTex((uint)iVar2, 1);
        W16((uint)(iVar2 + 8), uVar1 - 0x100);
        sVar8 = (short)(sVar8 + -0x54);
        W16((uint)(iVar2 + 0xA), sVar8);
        W8((uint)(iVar2 + 0xC), (byte)0);
        W8((uint)(iVar2 + 0xD), cVar5);
        W16((uint)(iVar2 + 0x10), (ushort)0x100);
        W16((uint)(iVar2 + 0x12), (ushort)0x80);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        iVar2 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
        SetSprt((uint)iVar2);
        W16((uint)(iVar2 + 0xE), (ushort)0x7C00);
        SetShadeTex((uint)iVar2, 1);
        W16((uint)(iVar2 + 8), uVar1);
        W16((uint)(iVar2 + 0xA), sVar8);
        W8((uint)(iVar2 + 0xC), (byte)0);
        W8((uint)(iVar2 + 0xD), -0x80 - cVar5);
        W16((uint)(iVar2 + 0x10), (ushort)0x100);
        W16((uint)(iVar2 + 0x12), (ushort)0x80);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        iVar2 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
        SetSprt((uint)iVar2);
        W16((uint)(iVar2 + 0xE), (ushort)0x7C00);
        SetShadeTex((uint)iVar2, 1);
        W16((uint)(iVar2 + 8), uVar1 + 0x100);
        W16((uint)(iVar2 + 0xA), sVar8);
        W8((uint)(iVar2 + 0xC), (byte)0);
        W8((uint)(iVar2 + 0xD), cVar5);
        W16((uint)(iVar2 + 0x10), (ushort)0x100);
        W16((uint)(iVar2 + 0x12), (ushort)0x80);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        iVar2 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0xC);
        SetDrawMode((uint)iVar2, 1u, 0u, (ushort)0x8E, 0u);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar2);
        return;
    }
}
