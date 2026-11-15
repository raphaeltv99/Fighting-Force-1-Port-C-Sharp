// PS1 0x800235C4  FUN_800235c4
// Traduzido de: referencia/GAME/800235C4_FUN_800235c4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800235C4)]
    public static void FUN_800235c4(int param_1, int param_2)
    {
        short sVar1;
        short sVar2;
        int iVar3;
        int iVar4;

        iVar4 = ((int)(S16((uint)(param_2 + 0x2A)))) - ((int)(S16((uint)(param_1 + 0x2A))));
        iVar3 = ((int)(S16((uint)(param_2 + 0x32)))) - ((int)(S16((uint)(param_1 + 0x32))));
        sVar1 = (short)(U16(0x800802D0 + (uint)((S16((uint)(param_1 + 0x38))) * 2)));
        sVar2 = (short)(U16(0x800806D0 + (uint)((S16((uint)(param_1 + 0x38))) * 2)));
        W16((uint)(param_1 + 0x5A), (short)(((iVar4 * sVar2) + (iVar3 * sVar1)) >> 0xF));
        W16((uint)(param_1 + 0x5C), (short)(((iVar3 * sVar2) - (iVar4 * sVar1)) >> 0xF));
        return;
    }
}
