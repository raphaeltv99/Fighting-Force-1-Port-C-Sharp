// PS1 0x80057700  FUN_80057700
// Traduzido de: referencia/GAME/80057700_FUN_80057700.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80057700)]
    public static int FUN_80057700(int param_1)
    {
        uint uVar1;
        int iVar2;
        int iVar3;

        if (param_1 < 0)
        {
            param_1 = -param_1;
        }
        uVar1 = rand();
        iVar2 = (((int)uVar1) >> 1) + (((int)uVar1) >> 2);
        iVar3 = iVar2 / param_1;
        if (param_1 == 0)
        {
            trap(0x1C00u);
        }
        if ((param_1 == -1) && ((uint)iVar2 == 0x80000000u))
        {
            trap(0x1800u);
        }
        if ((uVar1 & 1u) != 0u)
        {
            iVar3 = -iVar3;
        }
        return iVar3;
    }
}
