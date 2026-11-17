// PS1 0x80056F08  FUN_80056f08
// Traduzido de: referencia/GAME/80056F08_FUN_80056f08.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Acesso parcial do Ghidra: DAT_80093d6c._2_1_ é o byte 0x80093D6E (lbu 0x2 de 0x80093D6C).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80056F08)]
    public static void FUN_80056f08(uint param_1, int param_2)
    {
        uint piVar1;   // int*
        ushort uVar2;
        byte uVar3;
        uint uVar4;

        uVar4 = U8(0x80093D6E);
        piVar1 = (uint)FUN_80056640();
        W32(piVar1 + 1 * 4, 3u);
        W32(piVar1, 1 << (int)(param_1 & 0x1Fu));
        uVar2 = (ushort)((((int)((uint)param_2 * uVar4)) >> 8) << 6);
        W16(piVar1 + 2 * 4, uVar2);
        W16((uint)(((int)piVar1) + 0xA), uVar2);
        SpuSetVoiceAttr(piVar1);
        uVar3 = (byte)(((int)((uint)param_2 * uVar4)) >> 9);
        W8(0x800946C0 + param_1, uVar3);
        W8(0x80094720 + param_1, uVar3);
        return;
    }
}
