// PS1 0x800567F8  FUN_800567f8
// Traduzido de: referencia/GAME/800567F8_FUN_800567f8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// 1 << (param_1 & 0x1f): assembly 80056824-80056828 usa sllv (que mascara o deslocamento em 5 bits).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800567F8)]
    public static void FUN_800567f8(uint param_1)
    {
        using var quadro = new Quadro(24);   // moldura original (addiu sp,sp,-24)

        W8(0x80094708u + param_1, 0);
        FUN_80056f08(param_1, 0);
        SpuSetKey(0, 1u << (int)(param_1 & 0x1F));
        return;
    }
}
