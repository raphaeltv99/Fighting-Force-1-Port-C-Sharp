// PS1 0x80012A00  FUN_80012a00
// Traduzido de: referencia/GAME/80012A00_FUN_80012a00.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80012A00)]
    public static void FUN_80012a00(int param_1, int param_2, short param_3, short param_4)
    {
        short sVar1;
        int iVar2;
        short sVar3;
        uint uVar4;
        uint uVar5;

        param_2 = param_2 * 0xC;
        iVar2 = S32(0x800A8768 + (uint)param_2);
        uVar4 = U32(0x800A876C + (uint)param_2);
        uVar5 = U32(0x800A8770 + (uint)param_2);
        W32((uint)(param_1 + 0xC), iVar2);
        W32((uint)(param_1 + 0x18), uVar4);
        W16((uint)(param_1 + 0x24), (short)uVar5);
        W16((uint)(param_1 + 0x30), (short)(uVar5 >> 0x10));
        iVar2 = (int)((uVar5 >> 0x10) - (uint)iVar2);
        sVar1 = (short)(param_3 + (((ushort)iVar2) & 0xFF));
        sVar3 = (short)(param_4 + (((ushort)(((uint)iVar2) >> 8)) & 0xFF));
        W16((uint)(param_1 + 8), param_3);
        W16((uint)(param_1 + 0xA), param_4);
        W16((uint)(param_1 + 0x14), sVar1);
        W16((uint)(param_1 + 0x16), param_4);
        W16((uint)(param_1 + 0x20), param_3);
        W16((uint)(param_1 + 0x22), sVar3);
        W16((uint)(param_1 + 0x2C), sVar1);
        W16((uint)(param_1 + 0x2E), sVar3);
        return;
    }
}
