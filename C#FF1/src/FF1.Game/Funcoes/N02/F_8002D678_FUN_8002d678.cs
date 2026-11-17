// PS1 0x8002D678  FUN_8002d678
// Traduzido de: referencia/GAME/8002D678_FUN_8002d678.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002D678)]
    public static void FUN_8002d678(uint param_1)   // param_1: int*
    {
        // conferir-ignora: 1 2 3 5 (param_1[k] em int* = +0x4/+0x8/+0xC/+0x14)
        using var quadro = new Quadro(64);   // moldura original (addiu sp,sp,-64); sp+0x10..0x18 são argumentos de pilha do callee
        short sVar4;
        uint uVar1;
        int iVar2;
        uint uVar3;
        int iVar5;

        sVar4 = (short)((int)S16(0x800802D0 + (uint)((U16((uint)(param_1 + 0x16)) & 7) * 0x100) * 2)
            * (int)S16((uint)(param_1 + 0x16)) >> 9);
        if (S32(param_1) == 0x314)
        {
            W16((uint)(param_1 + 0x14), sVar4);
        }
        else
        {
            W16((uint)(param_1 + 0x12), sVar4);
        }
        W32((uint)(param_1 + 8),
            S16(0x800802D0 + (uint)(((U16((uint)(param_1 + 0x12)) >> 4) & 0x7FE) * 2)) * -0x100);
        if (0 < S16((uint)(param_1 + 0x16)))
        {
            W16((uint)(param_1 + 0x16), S16((uint)(param_1 + 0x16)) + -1);
        }
        if (0 < S16((uint)(param_1 + 0x1A)))
        {
            W16((uint)(param_1 + 0x1A), S16((uint)(param_1 + 0x1A)) + -1);
            iVar5 = 0x367;
            if (S32(param_1) == 0x1AC)
            {
                iVar5 = 0x368;
            }
            if ((U16((uint)(param_1 + 0x1A)) & 1) == 0)
            {
                uVar1 = rand();
                iVar2 = S32((uint)(param_1 + 4));
                uVar3 = rand();
                FUN_80031b20(iVar5,
                    (int)((uVar1 & 0x3F) - 0x20u) * 0x10000 + iVar2,
                    -0x400000,
                    (int)((uVar3 & 0x3F) - 0x20u) * 0x10000 + S32((uint)(param_1 + 0xC)),
                    0, 0, 0);
            }
        }
        return;
    }
}
