// PS1 0x800416E0  FUN_800416e0
// Traduzido de: referencia/GAME/800416E0_FUN_800416e0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800416E0)]
    public static void FUN_800416e0(uint param_1)   // param_1: undefined4*
    {
        // conferir-ignora: 1 2 3 4 5 (param_1[k] em undefined4* = +0x4/+0x8/+0xC/+0x10/+0x14)
        using var quadro = new Quadro(40);   // moldura original (addiu sp,sp,-40); sp+0x10..0x18 são argumentos de pilha do callee
        short sVar1;
        uint uVar2;

        sVar1 = (short)(S16((uint)(param_1 + 0x16)) + 1);
        W16((uint)(param_1 + 0x16), sVar1);
        if (7 < sVar1)
        {
            W32(param_1, 0xFFFFFFFFu);
        }
        W32((uint)(param_1 + 4), S16((uint)(param_1 + 0x10)) * 0x8000 + S32((uint)(param_1 + 4)));
        W32((uint)(param_1 + 8), S16((uint)(param_1 + 0x12)) * 0x8000 + S32((uint)(param_1 + 8)));
        W32((uint)(param_1 + 0xC), S16((uint)(param_1 + 0x14)) * 0x8000 + S32((uint)(param_1 + 0xC)));
        if (0 < S32((uint)(param_1 + 8)))
        {
            uVar2 = rand();
            FUN_80031b20(0x367,
                (int)((uVar2 & 0x7F) - 0x40u) * 0x10000 + S32((uint)(param_1 + 4)),
                ((int)uVar2 >> 0xC & 3) * -0x10000,
                ((((int)uVar2 >> 6) & 0x7F) - 0x40) * 0x10000 + S32((uint)(param_1 + 0xC)),
                0, 0, 0);
            W32((uint)(param_1 + 8), 0u);
        }
        return;
    }
}
