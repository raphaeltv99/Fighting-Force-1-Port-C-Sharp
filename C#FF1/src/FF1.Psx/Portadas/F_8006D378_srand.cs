// PS1 0x8006D378  srand
// Traduzido de: referencia/GAME/8006D378_srand.c
namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x8006D378)]
    public static void srand(uint param_1)
    {
        W32(0x80094E88, param_1);
    }
}
