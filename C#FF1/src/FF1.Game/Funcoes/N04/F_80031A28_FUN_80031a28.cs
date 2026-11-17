// PS1 0x80031A28  FUN_80031a28
// Traduzido de: referencia/GAME/80031A28_FUN_80031a28.c
// Aloca um objeto por FUN_80030fac e grava param_2 no primeiro word. Tipo 2 (0x800B434C)
// usa a animacao 3 com desvio -0x240; os demais, animacao 2 com +0x240. Desce o word +0x8
// em 0x100000 e sorteia o angulo +0x10 (base 0x800B4350 - rand&0x7F + desvio, *0x20), +0x20
// (rand&7 + 0x20) e +0x18 (rand&7 + 0x40); zera +0x1A.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80031A28)]
    public static void FUN_80031a28(int param_1, uint param_2)
    {
        uint puVar2 = (uint)FUN_80030fac();
        short sVar3;
        W32(puVar2, param_2);
        if (S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) == 2)
        {
            FUN_80017f88((int)puVar2, param_1, 3);
            sVar3 = -0x240;
        }
        else
        {
            FUN_80017f88((int)puVar2, param_1, 2);
            sVar3 = 0x240;
        }
        // C: puVar2[2] += -0x100000 (índice de word 2 => +0x8)
        W32(puVar2 + 0x8, unchecked((uint)(S32(puVar2 + 0x8) - 0x100000)));
        ushort uVar1 = (ushort)rand();
        // C: *(ushort *)(puVar2 + 4) — índices de word 4/6/8 => +0x10/+0x18/+0x20
        W16(puVar2 + 0x10, unchecked((ushort)(((int)U16(0x800B4350u + (uint)(param_1 * 0x7A * 2))
                                               - (int)(uVar1 & 0x7F) + sVar3) * 0x20)));
        uVar1 = (ushort)rand();
        W16(puVar2 + 0x20, (ushort)((uVar1 & 7) + 0x20));
        uVar1 = (ushort)rand();
        W16(puVar2 + 0x18, (ushort)((uVar1 & 7) + 0x40));
        W16(puVar2 + 0x1A, 0);
        return;
    }
}
