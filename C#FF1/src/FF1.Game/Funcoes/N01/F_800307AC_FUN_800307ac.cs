// PS1 0x800307AC  FUN_800307ac
// Traduzido de: referencia/GAME/800307AC_FUN_800307ac.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800307AC)]
    public static void FUN_800307ac(uint param_1, int param_2)   // param_1: short*
    {
        int iVar1;
        sbyte cVar2;
        int iVar3;

        param_2 = param_2 * 0xF4;
        iVar3 = (int)S16(param_1);
        iVar1 = FUN_800163f4((int)(S16((uint)(((unchecked((int)0x800B4340u)) + param_2) + 2))), (int)(S16((uint)(((unchecked((int)0x800B4348u)) + param_2) + 2))), (int)S16(param_1 + 2 * 2), (int)S16(param_1 + 3 * 2));
        iVar1 = (iVar3 - iVar1) * 0x50;
        if (iVar3 == 0)
        {
            trap(0x1C00u);
        }
        if ((iVar3 == -1) && ((uint)iVar1 == 0x80000000u))
        {
            trap(0x1800u);
        }
        cVar2 = (sbyte)(((sbyte)(iVar1 / iVar3)) + -0x30);
        W8(0x800B43B5 + (uint)param_2, cVar2);
        W8(0x800B43B6 + (uint)param_2, cVar2);
        W8(0x800B43B7 + (uint)param_2, cVar2);
        W8(0x800B43B4 + (uint)param_2, (U8(0x800B43B4 + (uint)param_2)) | 1);
        return;
    }
}
