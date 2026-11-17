// PS1 0x8004FA10  FUN_8004fa10
// Traduzido de: referencia/GAME/8004FA10_FUN_8004fa10.c
// local_30[8] é um array na pilha cujo endereço é passado a FUN_8004f980: virou Quadro(32) na
// pilha emulada (local_30 + i*4).
// As duas divisões levam os trap() do compilador da PS1 (divisor 0 e INT_MIN / -1); os testes
// ficaram na mesma posição do C (depois da divisão).
// (&DAT_800b4340)/(&DAT_800b4348)[idx * 0x3d] são os words 0x800B4340/0x800B4348 + idx * 0xF4.
// (uVar5 + 0x200 & 0x7ff): o & tem precedência menor que +, então é (uVar5 + 0x200) & 0x7ff.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004FA10)]
    public static void FUN_8004fa10()
    {
        using var quadro = new Quadro(32);   // local_30[8]
        int iVar1;
        int iVar2;
        int iVar3;
        uint piVar4;
        uint uVar5;
        int iVar6;

        iVar2 = S32(0x8009271C);
        iVar1 = S32(0x80092714);
        iVar6 = 0;
        W32(quadro.Endereco + 0x8, 0);
        W32(quadro.Endereco, 0);
        if (0 < S32(0x80092784))
        {
            piVar4 = 0x8009277Cu;
            do
            {
                W32(quadro.Endereco, S32(quadro.Endereco) + S32(0x800B4340 + (uint)(S32(piVar4) * 0x3d * 4)));
                iVar3 = S32(piVar4);
                iVar6 = iVar6 + 1;
                piVar4 = piVar4 + 4;
                W32(quadro.Endereco + 0x8, S32(quadro.Endereco + 0x8) + S32(0x800B4348 + (uint)(iVar3 * 0x3d * 4)));
            } while (iVar6 < S32(0x80092784));
        }
        iVar6 = S32(quadro.Endereco) / S32(0x80092784);
        if (S32(0x80092784) == 0)
        {
            trap(0x1C00u);
        }
        if ((S32(0x80092784) == -1) && (S32(quadro.Endereco) == -0x80000000))
        {
            trap(0x1800u);
        }
        iVar3 = S32(quadro.Endereco + 0x8) / S32(0x80092784);
        if (S32(0x80092784) == 0)
        {
            trap(0x1C00u);
        }
        if ((S32(0x80092784) == -1) && (S32(quadro.Endereco + 0x8) == -0x80000000))
        {
            trap(0x1800u);
        }
        W32(quadro.Endereco, (uint)iVar6);
        W32(quadro.Endereco + 0x8, (uint)iVar3);
        iVar6 = FUN_8001614c(iVar6 >> 0x10, iVar3 >> 0x10,
                             S32(0x80092714) >> 0x10, S32(0x8009271C) >> 0x10);
        W32(quadro.Endereco + 0x4, 0xFEF00000u);
        iVar6 = (iVar6 + -0x8000) * 0x10000;
        uVar5 = (uint)(iVar6 >> 0x15);
        W32(quadro.Endereco, (uint)(iVar1 + S16(0x800802D0 + (uVar5 & 0x7FFu) * 2) * 0x800));
        W32(quadro.Endereco + 0x8, (uint)(iVar2 + S16(0x800802D0 + ((uVar5 + 0x200u) & 0x7FFu) * 2) * -0x800));
        FUN_8004f980(quadro.Endereco, (short)(iVar6 >> 0x10), 0);
        return;
    }
}
