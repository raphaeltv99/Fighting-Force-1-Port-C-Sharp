// PS1 0x800124A0  FUN_800124a0
// Traduzido de: referencia/GAME/800124A0_FUN_800124a0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800124A0)]
    public static void FUN_800124a0(uint param_1, int param_2)   // param_1: short*
    {
        short sVar1;
        short sVar2;
        uint puVar3;   // uint*
        short sVar4;
        uint uVar5;
        short sVar6;
        uint uVar7;
        uint uVar8;
        uint uVar9;
        int iVar10;

        sVar1 = S16(param_1);
        sVar2 = S16(param_1 + 2 * 2);
        param_2 = param_2 * 0xC;
        uVar7 = U32(0x800A876C + (uint)param_2);
        uVar8 = U32(0x800A8770 + (uint)param_2);
        uVar9 = (U32(0x800A8768 + (uint)param_2)) & 1u;
        uVar5 = (U32(0x800A8768 + (uint)param_2)) - uVar9;
        iVar10 = (int)((uVar8 >> 0x10) - uVar5);
        W32(U32(0x8008D4B0) + 3 * 4, uVar5);
        W32(U32(0x8008D4B0) + 5 * 4, uVar7);
        W16(U32(0x8008D4B0) + 7 * 4, (short)uVar8);
        W16(U32(0x8008D4B0) + 9 * 4, (short)(uVar8 >> 0x10));
        W32(U32(0x8008D4B0) + 1 * 4, (uVar9 << 0x19) | 0x2D000000u);
        sVar4 = (short)((((ushort)iVar10) & 0xFF) + sVar1);
        sVar6 = (short)((((ushort)(((uint)iVar10) >> 8)) & 0xFF) + sVar2);
        W16(U32(0x8008D4B0) + 2 * 4, sVar1);
        W16(U32(0x8008D4B0) + 6 * 4, sVar1);
        W16((uint)(((int)U32(0x8008D4B0)) + 0xA), sVar2);
        W16((uint)(((int)U32(0x8008D4B0)) + 0x12), sVar2);
        W16(U32(0x8008D4B0) + 4 * 4, sVar4);
        W16(U32(0x8008D4B0) + 8 * 4, sVar4);
        W16((uint)(((int)U32(0x8008D4B0)) + 0x1A), sVar6);
        W16((uint)(((int)U32(0x8008D4B0)) + 0x22), sVar6);
        puVar3 = (uint)(S16(U32(0x8008D4D8) + (uint)((S32(param_1 + 4 * 2) >> 2) * 2))) + U32(0x8008D4B4);
        W32(U32(0x8008D4B0), U32(puVar3) | 0x9000000u);
        W32(puVar3, U32(0x8008D4B0) & 0xFFFFFFu);
        W32(0x8008D4B0, U32(0x8008D4B0) + 10 * 4);
        return;
    }
}
