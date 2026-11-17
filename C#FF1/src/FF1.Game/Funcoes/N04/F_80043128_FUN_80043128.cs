// PS1 0x80043128  FUN_80043128
// Traduzido de: referencia/GAME/80043128_FUN_80043128.c
// Rascunho revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80043128)]
    public static void FUN_80043128(int param_1)   // param_1: undefined4*
    {
        using var quadro = new Quadro(32);   // local_10 em sp+0x10, local_c em sp+0x14
        short sVar1;

        if (S16((uint)(param_1 + 0x1A)) == 0)
        {
            if (FUN_80047434(0x6000000))
            {
                return;
            }
            W16((uint)(param_1 + 0x1A), (ushort)1);
            W16((uint)(param_1 + 0x18), (ushort)0);
            // MIPS 0x80043174: sw em 0x800944C8 (o .c ve undefined2 por sobreposicao)
            W32(0x800944C8, (uint)FUN_80056670(0x92, 0, 0x1200));
        }
        // C: *(short *)(param_1 + 6) = indice 6 de undefined4*, offset 0x18
        sVar1 = S16((uint)(param_1 + 0x18));
        W16((uint)(param_1 + 0x18), sVar1 + 1);
        if (0x30 < (short)(sVar1 + 1))
        {
            W16((uint)(param_1 + 0x18), (ushort)0x30);
        }
        W32((uint)(param_1 + 4), S16((uint)(param_1 + 0x18)) * 0x10000 + S32((uint)(param_1 + 4)));
        FUN_80046884(param_1 + 4, quadro.Endereco + 0x10, quadro.Endereco + 0x14);
        W32(quadro.Endereco + 0x10, (uint)FUN_80042820(S32(quadro.Endereco + 0x10), 0x18));
        FUN_800568c8(U32(0x800944C8), S32(quadro.Endereco + 0x10), S32(quadro.Endereco + 0x14));
        if (0x15000000 < S32((uint)(param_1 + 4)))
        {
            W32((uint)param_1, 0x37u);
            FUN_800567f8(U32(0x800944C8));
        }
        return;
    }
}
