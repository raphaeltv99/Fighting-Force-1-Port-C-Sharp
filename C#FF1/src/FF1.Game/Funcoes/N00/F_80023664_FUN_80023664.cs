// PS1 0x80023664  FUN_80023664
// Traduzido de: referencia/GAME/80023664_FUN_80023664.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80023664)]
    public static void FUN_80023664(int param_1, int param_2)
    {
        short sVar1;
        short sVar2;
        short sVar3;
        short sVar4;
        uint uVar5;

        sVar1 = S16((uint)(param_1 + 0x5A));
        sVar2 = S16((uint)(param_1 + 0x5C));
        uVar5 = (uint)((-((int)(S16((uint)(param_1 + 0x38))))) & 0x7FF);
        sVar3 = (short)U16(0x800802D0 + uVar5 * 2);
        sVar4 = (short)U16(0x800806D0 + uVar5 * 2);
        W32((uint)(param_2 + 0x28), (((((int)sVar1) * ((int)sVar4)) + (((int)sVar2) * ((int)sVar3))) * 2) + (S32((uint)(param_1 + 0x28))));
        W32((uint)(param_2 + 0x30), (((((int)sVar2) * ((int)sVar4)) - (((int)sVar1) * ((int)sVar3))) * 2) + (S32((uint)(param_1 + 0x30))));
        W16((uint)(param_2 + 0x38), (U16((uint)(param_1 + 0x38))) ^ 0x400);
        return;
    }
}
