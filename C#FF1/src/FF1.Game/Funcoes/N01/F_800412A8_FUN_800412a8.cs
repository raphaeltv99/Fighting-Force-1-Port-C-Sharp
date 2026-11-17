// PS1 0x800412A8  FUN_800412a8
// Traduzido de: referencia/GAME/800412A8_FUN_800412a8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800412A8)]
    public static void FUN_800412a8(uint param_1, uint param_2, uint param_3, uint param_4, int param_5, int param_6, int param_7)
    {
        uint puVar1;   // uint*
        uint uVar2;
        uint psVar3;   // short*
        int iVar4;

        puVar1 = FUN_80030f44();
        if (puVar1 != 0u)
        {
            memset(puVar1, 0, 0x24);
            W32(puVar1, param_1);
            W32(puVar1 + 1 * 4, param_2);
            W32(puVar1 + 2 * 4, param_3);
            W32(puVar1 + 3 * 4, param_4);
            uVar2 = rand();
            iVar4 = (int)((uint)(param_7 + -1) + (uVar2 & 3u));
            uVar2 = (uint)(((param_5 + (((int)uVar2) >> 6)) >> 5) & 0x7FF);
            W16(puVar1 + 4 * 4, (short)((iVar4 * ((int)S16(0x800802D0 + uVar2 * 2))) >> 0xF));
            W16(puVar1 + 5 * 4, (short)((iVar4 * (-((int)S16(0x800806D0 + uVar2 * 2)))) >> 0xF));
            psVar3 = 0x800802D0 + (uint)(((param_6 >> 5) & 0x7FF) * 2);
            W16((uint)(((int)puVar1) + 0x12), (short)((iVar4 * (-((int)S16(psVar3)))) >> 0xF));
            W16(puVar1 + 4 * 4, (short)((((int)S16(puVar1 + 4 * 4)) * ((int)S16(psVar3))) >> 0xF));
            W16(puVar1 + 5 * 4, (short)((((int)S16(puVar1 + 5 * 4)) * ((int)S16(psVar3))) >> 0xF));
        }
        return;
    }
}
