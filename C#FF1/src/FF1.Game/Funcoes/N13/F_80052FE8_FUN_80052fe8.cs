// PS1 0x80052FE8  FUN_80052fe8
// Traduzido de: referencia/GAME/80052FE8_FUN_80052fe8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80052FE8)]
    public static void FUN_80052fe8(int param_1)
    {
        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
        {
            // O C do Ghidra omite o argumento; o MIPS preserva a0 no jal 0x80053278.
            FUN_80053278(param_1);
        }
        return;
    }
}
