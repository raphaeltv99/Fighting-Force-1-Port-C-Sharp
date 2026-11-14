// PS1 0x800128F4  FUN_800128f4
// Traduzido de: referencia/GAME/800128F4_FUN_800128f4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800128F4)]
    public static void FUN_800128f4(uint param_1, int param_2)   // param_1: short*
    {
        short sVar1;
        uint puVar2;   // uint*
        short sVar3;
        uint uVar4;
        short sVar5;
        uint uVar6;
        uint uVar7;
        uint uVar8;
        int iVar9;

        sVar3 = S16(param_1);
        sVar5 = S16(param_1 + 2 * 2);
        param_2 = param_2 * 0xC;
        uVar6 = U32(0x800A876C + (uint)param_2);
        uVar7 = U32(0x800A8770 + (uint)param_2);
        uVar8 = (U32(0x800A8768 + (uint)param_2)) & 1u;
        uVar4 = (U32(0x800A8768 + (uint)param_2)) - uVar8;
        sVar1 = (short)(uVar7 >> 0x10);
        W32(U32(0x8008D4B0) + 3 * 4, uVar4);
        W32(U32(0x8008D4B0) + 5 * 4, uVar6);
        W16(U32(0x8008D4B0) + 7 * 4, (short)uVar7);
        W16(U32(0x8008D4B0) + 9 * 4, sVar1);
        W32(U32(0x8008D4B0) + 1 * 4, (uVar8 << 0x19) | U32(0x8008D4BC));
        iVar9 = S32(param_1 + 4 * 2);
        uVar7 = U32(param_1 + 6 * 2);
        W16(U32(0x8008D4B0) + 2 * 4, sVar3);
        W16(U32(0x8008D4B0) + 6 * 4, sVar3);
        W16((uint)(((int)U32(0x8008D4B0)) + 0xA), sVar5);
        W16((uint)(((int)U32(0x8008D4B0)) + 0x12), sVar5);
        sVar3 = (short)((((uint)(sVar1 - ((short)uVar4)) & 0xFFu) + (uint)sVar3) + 1u);
        sVar5 = (short)(((short)uVar7) + sVar5);
        W16(U32(0x8008D4B0) + 4 * 4, sVar3);
        W16(U32(0x8008D4B0) + 8 * 4, sVar3);
        W16((uint)(((int)U32(0x8008D4B0)) + 0x1A), sVar5);
        W16((uint)(((int)U32(0x8008D4B0)) + 0x22), sVar5);
        puVar2 = U32(0x8008D4B4) + (uint)(S16(U32(0x8008D4D8) + (uint)((iVar9 >> 2) * 2)));
        W32(U32(0x8008D4B0), U32(puVar2) | 0x9000000u);
        W32(puVar2, U32(0x8008D4B0) & 0xFFFFFFu);
        W32(0x8008D4BC, 0x2D000000u);
        W32(0x8008D4B0, U32(0x8008D4B0) + 10 * 4);
        return;
    }
}
