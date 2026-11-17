// PS1 0x80030AD4  FUN_80030ad4
// Traduzido de: referencia/GAME/80030AD4_FUN_80030ad4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80030AD4)]
    public static void FUN_80030ad4(uint param_1, int param_2)   // param_1: short*
    {
        sbyte cVar1;
        int iVar2;
        int iVar3;

        param_2 = param_2 * 0xF4;
        iVar3 = (int)S16(param_1);
        iVar2 = FUN_800163f4((int)(S16((uint)(((unchecked((int)0x800B4340u)) + param_2) + 2))), (int)(S16((uint)(((unchecked((int)0x800B4348u)) + param_2) + 2))), (int)S16(param_1 + 2 * 2), (int)S16(param_1 + 3 * 2));
        iVar2 = (iVar3 - iVar2) * 0x80;
        if (iVar3 == 0)
        {
            trap(0x1C00u);
        }
        if ((iVar3 == -1) && ((uint)iVar2 == 0x80000000u))
        {
            trap(0x1800u);
        }
        cVar1 = (sbyte)(-((sbyte)(iVar2 / iVar3)));
        W8(0x800B43B7 + (uint)param_2, cVar1);
        W8(0x800B43B6 + (uint)param_2, cVar1);
        W8(0x800B43B5 + (uint)param_2, cVar1);
        W8(0x800B43B4 + (uint)param_2, (U8(0x800B43B4 + (uint)param_2)) | 1);
        return;
    }
}
