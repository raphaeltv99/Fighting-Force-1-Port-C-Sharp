// PS1 0x8002E7F0  FUN_8002e7f0
// Traduzido de: referencia/GAME/8002E7F0_FUN_8002e7f0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002E7F0)]
    public static void FUN_8002e7f0(uint param_1)   // param_1: int*
    {
        uint uVar1;

        uVar1 = (uint)S32(0x80093DD0);
        W16(param_1 + 4 * 4, (U16(0x800802D0 + (uint)((S32(0x80093DD0) & 0x7FF) * 2))) << 1);
        W32(param_1 + 2 * 4, ((S16(0x800A7290 + (uint)(S32(param_1) * 2))) * 0x10000) + (((short)(U16(0x800802D0 + ((uVar1 & 0x7Fu) * 0x10u) * 2))) * 0x20));
        return;
    }
}
