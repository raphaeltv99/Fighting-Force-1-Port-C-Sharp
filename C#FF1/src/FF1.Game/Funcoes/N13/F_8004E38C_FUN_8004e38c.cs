// PS1 0x8004E38C  FUN_8004e38c
// Traduzido de: referencia/GAME/8004E38C_FUN_8004e38c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004E38C)]
    public static void FUN_8004e38c(int param_1)
    {
        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
        {
            // O C do Ghidra omite o argumento; o MIPS preserva a0 no jal 0x8004F000.
            FUN_8004f000(param_1);
        }
        return;
    }
}
