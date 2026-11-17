// PS1 0x80056F94  FUN_80056f94
// Traduzido de: referencia/GAME/80056F94_FUN_80056f94.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Acesso parcial do Ghidra: DAT_80093d6c._2_1_ e o byte 0x80093D6E (lbu 0x2 de 0x80093D6C).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80056F94)]
    public static void FUN_80056f94(uint param_1, uint param_2, int param_3)
    {
        int iVar1;
        uint piVar2;   // int*
        int iVar3;
        uint uVar4;

        uVar4 = U8(0x80093D6E);
        param_3 = (int)((uint)param_3 * uVar4);
        piVar2 = (uint)FUN_80056640();
        iVar3 = param_3 >> 8;
        iVar1 = (int)((uint)iVar3 * uVar4);
        W32(piVar2 + 1 * 4, 3u);
        W16(piVar2 + 2 * 4, (short)(iVar3 << 6));
        W32(piVar2, 1 << (int)(param_1 & 0x1Fu));
        W16((uint)(((int)piVar2) + 0xA), (short)((iVar1 >> 8) << 6));
        SpuSetVoiceAttr(piVar2);
        W8(0x800946C0 + param_1, (sbyte)(param_3 >> 9));
        W8(0x80094720 + param_1, (sbyte)(iVar1 >> 9));
        return;
    }
}
