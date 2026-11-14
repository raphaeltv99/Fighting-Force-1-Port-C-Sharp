// PS1 0x80012594  FUN_80012594
// Traduzido de: referencia/GAME/80012594_FUN_80012594.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80012594)]
    public static void FUN_80012594(uint param_1, int param_2)   // param_1: short*
    {
        short sVar1;
        short sVar2;
        uint puVar3;   // uint*
        short sVar4;
        uint uVar5;
        short sVar6;
        uint uVar7;
        uint uVar8;
        short sVar9;
        uint uVar10;
        uint uVar11;
        int iVar12;
        short sVar13;

        sVar4 = S16(param_1);
        sVar6 = S16(param_1 + 2 * 2);
        param_2 = param_2 * 0xC;
        uVar7 = U32(0x800A876C + (uint)param_2);
        uVar8 = U32(0x800A8770 + (uint)param_2);
        uVar10 = (U32(0x800A8768 + (uint)param_2)) & 1u;
        uVar5 = (U32(0x800A8768 + (uint)param_2)) - uVar10;
        uVar11 = (((uVar8 >> 0x10) - uVar5) & 0xFFFFu) + 0x101u;
        W32(U32(0x8008D4B0) + 3 * 4, uVar5);
        W32(U32(0x8008D4B0) + 5 * 4, uVar7);
        W16(U32(0x8008D4B0) + 7 * 4, (short)uVar8);
        W16(U32(0x8008D4B0) + 9 * 4, (short)(uVar8 >> 0x10));
        W32(U32(0x8008D4B0) + 1 * 4, (uVar10 << 0x19) | U32(0x8008D4BC));
        iVar12 = S32(param_1 + 4 * 2);
        uVar5 = uVar11 & 0xFFu;
        uVar11 = uVar11 >> 8;
        sVar13 = (short)(((int)(uVar5 * (uint)S32(param_1 + 6 * 2))) / iVar12);
        sVar9 = sVar13;
        if (uVar5 != uVar11)
        {
            sVar9 = (short)(((int)(uVar11 * (uint)S32(param_1 + 6 * 2))) / iVar12);
        }
        sVar1 = (short)(sVar4 - sVar13);
        sVar2 = (short)(sVar6 - sVar9);
        sVar4 = (short)((sVar4 + sVar13) + -1);
        sVar6 = (short)((sVar6 + sVar9) + -1);
        W16(U32(0x8008D4B0) + 2 * 4, sVar1);
        W16(U32(0x8008D4B0) + 6 * 4, sVar1);
        W16((uint)(((int)U32(0x8008D4B0)) + 0xA), sVar2);
        W16((uint)(((int)U32(0x8008D4B0)) + 0x12), sVar2);
        W16(U32(0x8008D4B0) + 4 * 4, sVar4);
        W16(U32(0x8008D4B0) + 8 * 4, sVar4);
        W16((uint)(((int)U32(0x8008D4B0)) + 0x1A), sVar6);
        W16((uint)(((int)U32(0x8008D4B0)) + 0x22), sVar6);
        puVar3 = U32(0x8008D4B4) + (uint)(S16(U32(0x8008D4D8) + (uint)((iVar12 >> 2) * 2)));
        W32(U32(0x8008D4B0), U32(puVar3) | 0x9000000u);
        W32(puVar3, U32(0x8008D4B0) & 0xFFFFFFu);
        W32(0x8008D4BC, 0x2D000000u);
        W32(0x8008D4B0, U32(0x8008D4B0) + 10 * 4);
        return;
    }
}
