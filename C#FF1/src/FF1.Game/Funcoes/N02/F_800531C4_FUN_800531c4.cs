// PS1 0x800531C4  FUN_800531c4
// Traduzido de: referencia/GAME/800531C4_FUN_800531c4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// &DAT_800B43xx + iVar1: assembly 800531D0-800531F0 monta 0x800B4318 + param_1 * 0xF4;
// os dois campos do C ficam em +0xA4 (0x800B43BC) e +0xA8 (0x800B43C0), escritos com sw.
// O C perdeu o argumento de FUN_800489f4 (assembly 800531F8: a0 = param_1) e o 2o de
// FUN_80048844 (a1 = retorno de FUN_8004899c, carregado em 0x80053208).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800531C4)]
    public static void FUN_800531c4(int param_1)
    {
        using var quadro = new Quadro(32);   // moldura original (addiu sp,sp,-32)
        int iVar1;
        int iVar2;

        iVar1 = param_1 * 0xF4;
        FUN_800489f4(param_1);
        iVar2 = FUN_8004899c(param_1);
        if (iVar2 == -1)
        {
            W32(0x800B43C0u + (uint)iVar1, 0xFFFFFFFFu);
        }
        else if (iVar2 < 2)
        {
            W32(0x800B43C0u + (uint)iVar1, (uint)iVar2);
            iVar2 = FUN_80048844(param_1, iVar2);
            if (iVar2 == -1)
            {
                W32(0x800B43BCu + (uint)iVar1, 1u);
            }
            else
            {
                W32(0x800B43BCu + (uint)iVar1, 2u);
            }
        }
        else
        {
            W32(0x800B43C0u + (uint)iVar1, (uint)(iVar2 + -2));
            W32(0x800B43BCu + (uint)iVar1, 4u);
        }
        return;
    }
}
