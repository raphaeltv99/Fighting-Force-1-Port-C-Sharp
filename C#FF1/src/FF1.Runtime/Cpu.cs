// Registradores do MIPS R3000. Usados pelo interpretador (fase 6) e pela pilha emulada (Quadro).
namespace FF1.Runtime;

public static class Cpu
{
    public const int ZERO = 0, AT = 1, V0 = 2, V1 = 3, A0 = 4, A1 = 5, A2 = 6, A3 = 7;
    public const int T0 = 8, T1 = 9, T2 = 10, T3 = 11, T4 = 12, T5 = 13, T6 = 14, T7 = 15;
    public const int S0 = 16, S1 = 17, S2 = 18, S3 = 19, S4 = 20, S5 = 21, S6 = 22, S7 = 23;
    public const int T8 = 24, T9 = 25, K0 = 26, K1 = 27, GP = 28, SP = 29, FP = 30, RA = 31;

    public const uint TopoDaPilha = 0x801FFFF0;
    public const uint GpDoGame = 0x8008D48C;

    public static readonly uint[] R = new uint[32];
    public static uint Hi, Lo;
    public static uint Pc;

    public static void Reiniciar()
    {
        Array.Clear(R);
        Hi = 0; Lo = 0; Pc = 0;
        R[SP] = TopoDaPilha;
        R[GP] = GpDoGame;
    }
}
