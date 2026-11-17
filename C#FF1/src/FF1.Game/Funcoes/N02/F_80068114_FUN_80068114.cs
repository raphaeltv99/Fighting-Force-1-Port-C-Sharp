// PS1 0x80068114  FUN_80068114
// Traduzido de: referencia/GAME/80068114_FUN_80068114.c
// Estado de "borda" dos botoes: le o pad (pad_ids + param_1*4) e guarda em 0x80092798 o que acabou
// de ser pressionado ((atual ^ anterior) & atual); 0x80092790 recebe o estado atual.
// Globais: 0x80092790, 0x80092798 e 0x80094288 (pad_ids).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80068114)]
    public static uint FUN_80068114(int param_1)
    {
        uint uVar1;

        uVar1 = (uint)FUN_8005f5ac(S32(Enderecos.pad_ids + (uint)(param_1 * 4)));
        W32(0x80092798u + (uint)(param_1 * 4), (uVar1 ^ U32(0x80092790u + (uint)(param_1 * 4))) & uVar1);
        W32(0x80092790u + (uint)(param_1 * 4), uVar1);
        return U32(0x80092798u + (uint)(param_1 * 4));
    }
}
