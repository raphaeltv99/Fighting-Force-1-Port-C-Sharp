// PS1 0x80060374  FUN_80060374
// Traduzido de: referencia/GAME/80060374_FUN_80060374.c
// Devolve FUN_800611f8(a0) + 8 (addiu v0,v0,8 em 0x80060388). O C declara a função sem
// parâmetros e o MIPS não toca em a0 antes do jal 0x800611f8 (8006037C, só um nop no delay slot),
// então o id recebido pela callee é o a0 vivo do chamador (Cpu.R[A0]), não zero.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80060374)]
    public static int FUN_80060374()
    {
        return FUN_800611f8(Cpu.R[Cpu.A0]) + 8;
    }
}
