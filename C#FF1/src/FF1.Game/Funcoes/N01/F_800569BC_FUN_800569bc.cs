// PS1 0x800569BC  FUN_800569bc
// Traduzido de: referencia/GAME/800569BC_FUN_800569bc.c
// FUN_80067640() sem argumentos no C: a callee (Ghidra em referencia/GAME/80067640) lê a0 como
// param_1 e o assembly (800569C4) faz jal sem escrever a0, então o argumento é o a0 vivo — o mesmo
// valor que a execução em MIPS usaria. Por isso (byte)Cpu.R[Cpu.A0].
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800569BC)]
    public static void FUN_800569bc()
    {
        FUN_80067640((byte)Cpu.R[Cpu.A0]);
        return;
    }
}
