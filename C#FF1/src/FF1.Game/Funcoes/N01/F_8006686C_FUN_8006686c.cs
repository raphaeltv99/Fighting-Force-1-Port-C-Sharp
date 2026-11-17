// PS1 0x8006686C  FUN_8006686c
// Traduzido de: referencia/GAME/8006686C_FUN_8006686c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// 0x8008D4A4 com lw + sra 8; 0x8008D490 com lh (sll 10, +0x200000); condicao
// com lw + blez (com sinal); campos Y com lhu (aritmetica em 16 bits);
// 0x8008D4C8 com lbu/lw (sra + andi 0xF8). Cursor OT: +0x18 (F4),
// +0x14 (Sprt) e +0xC (DrawMode).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006686C)]
    public static void FUN_8006686c()
    {
        int iVar1;
        ushort sVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        sbyte cVar6;
        int iVar7;

        iVar1 = S32(0x8008D4B0);
        iVar7 = S32(0x8008D4A4) >> 8;
        iVar3 = (int)S16(0x8008D490);
        if (0 < (S32(0x8008D4D0) + -0x100))
        {
            cVar6 = (sbyte)(((sbyte)U32(0x8008D4C8)) << 3);
            iVar5 = (int)(U32(0x8008D4C8) >> 2);
            iVar4 = (int)(U32(0x8008D4C8) >> 7);
            W32(0x8008D4B0, S32(0x8008D4B0) + 0x18);
            SetPolyF4((uint)iVar1);
            W8((uint)(iVar1 + 4), cVar6);
            W8((uint)(iVar1 + 5), ((byte)iVar5) & 0xF8);
            W8((uint)(iVar1 + 6), ((byte)iVar4) & 0xF8);
            W16((uint)(iVar1 + 8), (ushort)0);
            W16((uint)(iVar1 + 0xA), (ushort)0);
            W16((uint)(iVar1 + 0xC), (ushort)0x140);
            W16((uint)(iVar1 + 0xE), (ushort)0);
            W16((uint)(iVar1 + 0x10), (ushort)0);
            sVar2 = (ushort)(U16(0x8008D4D0) + 0xFF00);
            W16((uint)(iVar1 + 0x12), sVar2);
            W16((uint)(iVar1 + 0x14), (ushort)0x140);
            W16((uint)(iVar1 + 0x16), sVar2);
            FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar1);
        }
        iVar1 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
        SetSprt((uint)iVar1);
        W16((uint)(iVar1 + 0xE), (ushort)0x7C00);
        SetShadeTex((uint)iVar1, 1);
        W16((uint)(iVar1 + 8), -((short)(((uint)(iVar7 - ((iVar3 * 0x400) + 0x200000))) >> 0x10)));
        W16((uint)(iVar1 + 0xA), (ushort)(U16(0x8008D4D0) + 0xFF00));
        W8((uint)(iVar1 + 0xC), (byte)0);
        W8((uint)(iVar1 + 0xD), (byte)0);
        W16((uint)(iVar1 + 0x10), (ushort)0x100);
        W16((uint)(iVar1 + 0x12), (ushort)0x100);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar1);
        iVar1 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0xC);
        SetDrawMode((uint)iVar1, 1u, 0u, (ushort)0x8E, 0u);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar1);
        return;
    }
}
