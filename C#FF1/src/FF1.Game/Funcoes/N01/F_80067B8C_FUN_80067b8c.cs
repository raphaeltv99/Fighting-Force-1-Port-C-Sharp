// PS1 0x80067B8C  FUN_80067b8c
// Traduzido de: referencia/GAME/80067B8C_FUN_80067b8c.c
// FUN_80010b18() sem argumentos no C: a callee le a0/a1/a2 (param_1..param_3) e o assembly (80067B94)
// faz jal sem escrever a0..a2, entao os argumentos sao os registradores vivos.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80067B8C)]
    public static void FUN_80067b8c()
    {
        FUN_80010b18(Cpu.R[Cpu.A0], Cpu.R[Cpu.A1], (int)Cpu.R[Cpu.A2]);
        return;
    }
}
