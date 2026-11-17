// PS1 0x800568C8  FUN_800568c8
// Traduzido de: referencia/GAME/800568C8_FUN_800568c8.c
// Acesso parcial do Ghidra: DAT_80093d6c._2_1_ é o byte 0x80093D6E (lbu 0x2 de 0x80093D6C).
// (&DAT_800802d0)[param_3 * 4] e (&DAT_800806d0)[param_3 * 4]: shorts na tabela de 0x800802D0 /
// 0x800806D0, índice param_3 * 4 (8 bytes por passo).
// (&DAT_800946c0)[param_1]/ (&DAT_80094720)[param_1]: bytes indexados por param_1.
// *(short *)(piVar3 + 2) é o short em piVar3 + 8; *((int)piVar3 + 10) é o short em piVar3 + 0xA.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800568C8)]
    public static void FUN_800568c8(uint param_1, int param_2, int param_3)
    {
        int iVar1;
        int iVar2;
        uint piVar3;
        uint uVar4;

        uVar4 = U8(0x80093D6E);
        piVar3 = (uint)FUN_80056640();
        iVar1 = (int)((uint)(S16(0x800802D0 + (uint)(param_3 * 4) * 2) * param_2 >> 0xF) * uVar4);
        iVar2 = (int)((uint)(S16(0x800806D0 + (uint)(param_3 * 4) * 2) * param_2 >> 0xF) * uVar4);
        W8(0x800946C0 + param_1, (byte)((uint)iVar1 >> 8));
        W8(0x80094720 + param_1, (byte)((uint)iVar2 >> 8));
        W32(piVar3 + 1 * 4, 3);
        W32(piVar3, (uint)(1 << (int)(param_1 & 0x1Fu)));
        W16(piVar3 + 2 * 4, (short)((iVar1 >> 8) << 6));
        W16(piVar3 + 10, (short)((iVar2 >> 8) << 6));
        SpuSetVoiceAttr(piVar3);
        return;
    }
}
