// PS1 0x800638B8  FUN_800638b8
// Traduzido de: referencia/GAME/800638B8_FUN_800638b8.c
// Variante de FUN_80063870: FUN_80067670(0,param_1) e o a0 de FUN_800569bc vem do terceiro byte
// de 0x80093D6C (0x80093D6E, lbu). FUN_800569bc lê o argumento de Cpu.R[A0] (ver o .cs dela).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800638B8)]
    public static void FUN_800638b8(int param_1)
    {
        FUN_80067640(0);
        FUN_80067670(0, param_1);
        Cpu.R[Cpu.A0] = U8(0x80093D6E);
        FUN_800569bc();
        return;
    }
}
