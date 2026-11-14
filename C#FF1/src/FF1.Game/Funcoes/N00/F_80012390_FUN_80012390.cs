// PS1 0x80012390  FUN_80012390
// Traduzido de: referencia/GAME/80012390_FUN_80012390.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80012390)]
    public static void FUN_80012390(uint param_1, int param_2)   // param_1: ushort*
    {
        ushort uVar1;
        ushort uVar2;
        uint puVar3;   // uint*
        uint uVar4;
        uint uVar5;
        int iVar6;
        uint uVar7;

        // DAT_8008d4b0 é uint* (4 bytes): conferido no assembly (sw 0xc = [3], sw 0x4 = [1], sh 0x8 = [2]).
        uVar1 = U16(param_1);
        uVar2 = U16(param_1 + 2 * 2);
        param_2 = param_2 * 0xC;
        uVar7 = U32(0x800A876C + (uint)param_2);
        uVar5 = (U32(0x800A8768 + (uint)param_2)) & 1u;
        uVar4 = (U32(0x800A8768 + (uint)param_2)) - uVar5;
        iVar6 = (int)(((U32(0x800A8770 + (uint)param_2)) >> 0x10) - uVar4);
        W32(U32(0x8008D4B0) + 3 * 4, uVar4);
        W32(U32(0x8008D4B0) + 1 * 4, (uVar5 << 0x19) | 0x65000000u);
        W16(U32(0x8008D4B0) + 2 * 4, uVar1);
        W16((uint)(((int)U32(0x8008D4B0)) + 0xA), uVar2);
        W16(U32(0x8008D4B0) + 4 * 4, (((ushort)iVar6) & 0xFF) + 1);
        W16((uint)(((int)U32(0x8008D4B0)) + 0x12), (((ushort)(((uint)iVar6) >> 8)) & 0xFF) + 1);
        puVar3 = (uint)(S16(U32(0x8008D4D8) + (uint)((S32(param_1 + 4 * 2) >> 2) * 2))) + U32(0x8008D4B4);
        W32(U32(0x8008D4B0), U32(puVar3) | 0x4000000u);
        W32(puVar3, U32(0x8008D4B0) & 0xFFFFFFu);
        W32(U32(0x8008D4B0) + 6 * 4, (uVar7 >> 0x10) + 0xE1000400u);
        W32(U32(0x8008D4B0) + 7 * 4, 0u);
        W32(U32(0x8008D4B0) + 5 * 4, U32(puVar3) | 0x2000000u);
        W32(puVar3, (U32(0x8008D4B0) + 5 * 4) & 0xFFFFFFu);
        W32(0x8008D4B0, U32(0x8008D4B0) + 8 * 4);
        return;
    }
}
