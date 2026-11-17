// PS1 0x80047174  FUN_80047174
// Traduzido de: referencia/GAME/80047174_FUN_80047174.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Acessos parciais do Ghidra (DAT_800b4340/48 com +2) viraram S16 em 0x800B4342/0x800B434A (= base
// 0x800B4318 + 0x2A/0x32 no assembly, 800471AC/B0); a escala 0xF4 (244) foi conferida em 80047188-98.
// A divisão/subtrapação seguem o padrão de trap já usado em 8001614C.
// DAT_800b4348 só aparece como base do ponteiro ((&DAT_800b4348)[idx] = endereço 0x800B434A + 2*idx);
// no C# o acesso já está no endereço efetivo 0x800B434A, então a base nominal não aparece.
// conferir-ignora: 0x800B4348
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80047174)]
    public static void FUN_80047174(uint param_1, int param_2)   // param_1: short*
    {
        int iVar1;
        int iVar2;

        param_2 = param_2 * 0xF4;
        iVar2 = (int)S16(param_1);
        iVar1 = FUN_800163f4((int)(S16(0x800B4342u + (uint)param_2)), (int)(S16(0x800B434Au + (uint)param_2)), (int)S16(param_1 + 2 * 2), (int)S16(param_1 + 3 * 2));
        iVar1 = (iVar2 - iVar1) * ((int)S16(0x8007F354));
        if (iVar2 == 0)
        {
            trap(0x1C00u);
        }
        if ((iVar2 == -1) && ((uint)iVar1 == 0x80000000u))
        {
            trap(0x1800u);
        }
        W8(0x800B43B5u + (uint)param_2, 0xC0);
        W8(0x800B43B6u + (uint)param_2, (sbyte)((((iVar1 / iVar2) * 0xC0) >> 7) + -0x40));
        W8(0x800B43B7u + (uint)param_2, 0xC0);
        W8(0x800B43B4u + (uint)param_2, U8(0x800B43B4u + (uint)param_2) | 1);
        return;
    }
}
