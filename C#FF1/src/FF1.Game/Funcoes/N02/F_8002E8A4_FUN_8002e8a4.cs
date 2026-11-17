// PS1 0x8002E8A4  FUN_8002e8a4
// Traduzido de: referencia/GAME/8002E8A4_FUN_8002e8a4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002E8A4)]
    public static void FUN_8002e8a4(uint param_1)   // param_1: int*
    {
        // conferir-ignora: 1 2 3 (param_1[k] em int* = +0x4/+0x8/+0xC)
        using var quadro = new Quadro(72);   // moldura original (addiu sp,sp,-72); sp+0x10..0x18 são argumentos de pilha do callee
        uint uVar1;
        uint uVar2;
        int iVar3;
        int iVar4;
        int iVar5;

        if ((U32(0x80093DD0) & 3) == 0)
        {
            iVar5 = -0x70;
            if ((S32(param_1) == 0x329) || (S32(param_1) == 0x32B))
            {
                iVar5 = -0xE0;
            }
            iVar4 = S32((uint)(param_1 + 4));
            iVar3 = S32(param_1);
            if (iVar3 == 0x325)
            {
                iVar4 = iVar4 + 0x300000;
                iVar3 = S32(param_1);
            }
            if (iVar3 == 0x327)
            {
                iVar4 = iVar4 + -0x300000;
            }
            uVar1 = rand();
            uVar2 = rand();
            FUN_80031b20(0x367,
                iVar4 + (int)((uVar1 & 0x1F) - 0x10u) * 0x10000,
                iVar5 << 0x10,
                (int)((uVar2 & 0x1F) - 0x10u) * 0x10000 + S32((uint)(param_1 + 0xC)),
                0, 0, 0);
        }
        uVar1 = (uint)((int)S16(0x800802D0 + (uint)((U16((uint)(param_1 + 0x16)) & 7) * 0x100) * 2)
            * (int)S16((uint)(param_1 + 0x16)) >> 9);
        W16((uint)(param_1 + 0x12), (short)uVar1);
        W32((uint)(param_1 + 8),
            S16(0x800802D0 + (uint)(((uVar1 >> 4) & 0x7FE) * 2)) * -0x100);
        if (0 < S16((uint)(param_1 + 0x16)))
        {
            W16((uint)(param_1 + 0x16), S16((uint)(param_1 + 0x16)) + -1);
        }
        return;
    }
}
