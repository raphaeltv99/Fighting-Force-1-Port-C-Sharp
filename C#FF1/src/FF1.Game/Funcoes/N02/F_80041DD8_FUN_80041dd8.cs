// PS1 0x80041DD8  FUN_80041dd8
// Traduzido de: referencia/GAME/80041DD8_FUN_80041dd8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80041DD8)]
    public static void FUN_80041dd8(int param_1)
    {
        using var quadro = new Quadro(40);   // moldura original (addiu sp,sp,-40); sp+0x10..0x18 são argumentos de pilha do callee
        uint uVar1;

        FUN_800412a8(0x36A, U32((uint)(param_1 + 4)), U32((uint)(param_1 + 8)) + 0xFFB00000u,
            U32((uint)(param_1 + 0xC)), S16((uint)(param_1 + 0x10)), 0x2000, 0x20);
        uVar1 = (U16((uint)(param_1 + 0x16)) + 8u) & 0x7FFu;
        W16((uint)(param_1 + 0x16), (short)uVar1);
        W16((uint)(param_1 + 0x10), (short)(((int)S16(0x800802D0 + (uint)((int)uVar1 * 2)) >> 2) + 0x400));
        return;
    }
}
