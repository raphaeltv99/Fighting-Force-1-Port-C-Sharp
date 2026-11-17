// PS1 0x8006BF14  FUN_8006bf14
// Traduzido de: referencia/GAME/8006BF14_FUN_8006bf14.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O laco anda 1 byte na string e 2 bytes no destino; o argumento de FUN_8006bdf4 sai de
// "lbu a0,0(s0)" (8006BF30/8006BF4C), por isso (byte)cVar2 (o C mostra char com sinal).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006BF14)]
    public static void FUN_8006bf14(uint param_1, uint param_2)
    {
        sbyte cVar1;
        sbyte cVar2;
        ushort uVar3;

        cVar2 = S8(param_2);
        cVar1 = S8(param_2);
        while (cVar1 != 0)
        {
            param_2 = param_2 + 1;
            uVar3 = (ushort)FUN_8006bdf4((byte)cVar2);
            W16(param_1, uVar3);
            cVar2 = S8(param_2);
            param_1 = param_1 + 2;
            cVar1 = S8(param_2);
        }
        W16(param_1, 0);
        return;
    }
}
