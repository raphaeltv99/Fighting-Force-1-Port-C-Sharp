// PS1 0x80031710  FUN_80031710
// Traduzido de: referencia/GAME/80031710_FUN_80031710.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80031710)]
    public static void FUN_80031710(int param_1, int param_2, int param_3, short param_4)
    {
        ushort uVar1;
        uint piVar2;   // int*
        uint uVar3;

        piVar2 = FUN_80030f44();
        if (piVar2 != 0u)
        {
            uVar3 = rand();
            W32(piVar2, (uVar3 & 3u) + 0x48u);
            W32(piVar2 + 1 * 4, param_1);
            W32(piVar2 + 2 * 4, param_2);
            W32(piVar2 + 3 * 4, param_3);
            uVar1 = (ushort)rand();
            W16(piVar2 + 4 * 4, (param_4 + ((uVar1 & 0x1FF) - 0x100)) & 0x7FF);
            uVar1 = (ushort)rand();
            W16(piVar2 + 6 * 4, (uVar1 & 0x3F) + 0x40);
            uVar1 = (ushort)rand();
            W16(piVar2 + 8 * 4, 0x40 - (uVar1 & 0x3F));
            W16((uint)(((int)piVar2) + 0x1A), (ushort)0);
        }
        return;
    }
}
