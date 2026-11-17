// PS1 0x80043520  FUN_80043520
// Traduzido de: referencia/GAME/80043520_FUN_80043520.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80043520)]
    public static void FUN_80043520(int param_1)
    {
        using var quadro = new Quadro(56);   // moldura original (addiu sp,sp,-56); local_28 em sp+0x10, local_24 em sp+0x14

        W32((uint)(param_1 + 8), S16(0x800802D0u + ((uint)U16((uint)(param_1 + 0x12)) >> 5) * 2u) * 0x100 + S32((uint)(param_1 + 8)));
        W32((uint)(param_1 + 0xC), S32((uint)(param_1 + 0xC)) +
            S16(0x800802D0u + (uint)((((int)((uint)U16((uint)(param_1 + 0x12)) << 0x10) >> 0x15) + 0x200) & 0x7FF) * 2u) * -0x100);
        W32((uint)(param_1 + 4), S16(0x800802D0u + ((uint)U16((uint)(param_1 + 0x12)) >> 5) * 2u) * 0x40 + S32((uint)(param_1 + 4)));
        W16((uint)(param_1 + 0x12), (short)(S16((uint)(param_1 + 0x12)) + -0x80));
        W16((uint)(param_1 + 0x14), 0x800);
        FUN_80046884(param_1 + 4, quadro.Endereco + 0x10, quadro.Endereco + 0x14);
        FUN_800568c8(U32(0x80092738), S32(quadro.Endereco + 0x10), S32(quadro.Endereco + 0x14));
        FUN_80046884(param_1 + 4, quadro.Endereco + 0x10, quadro.Endereco + 0x14);
        W32(quadro.Endereco + 0x10, (S32(quadro.Endereco + 0x10) + -0x80) * 2);
        if (S32(quadro.Endereco + 0x10) < 0)
        {
            W32(quadro.Endereco + 0x10, 0u);
        }
        FUN_800568c8(U32(0x80092744), S32(quadro.Endereco + 0x10), S32(quadro.Endereco + 0x14));
        return;
    }
}
