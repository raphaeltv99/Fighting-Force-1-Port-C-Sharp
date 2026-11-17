// PS1 0x80033374  FUN_80033374
// Traduzido de: referencia/GAME/80033374_FUN_80033374.c
// Se 0x800B436C (contador do personagem) for 0: tipo 2 toca 0x5B, guarda retorno+1 em
// 0x800B43A0 e toca 0x5C; os demais tocam 0x38. Com o bit 0x800 de 0x800B4334, para o som
// guardado em 0x800B43A0-1 por FUN_800567f8, zera o valor e toca 0x5C. Por fim cria o efeito
// 0x367 por FUN_80031b20 com posicao base 0x800B4340/0x800B4348 perturbada por rand()&0x1F-0x10.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80033374)]
    public static void FUN_80033374(int param_1)
    {
        if (S16(0x800B436Cu + (uint)(param_1 * 0x7A * 2)) == 0)
        {
            uint uVar5;
            if (S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) == 2)
            {
                short sVar1 = (short)FUN_80056670(0x5B, 0x50, 0x1800);
                W16(0x800B43A0u + (uint)(param_1 * 0x7A * 2), unchecked((ushort)(sVar1 + 1)));
                uVar5 = 0x5C;
            }
            else
            {
                uVar5 = 0x38;
            }
            FUN_80056670((int)uVar5, 0xFF, 0x1800);
        }
        if ((S32(0x800B4334u + (uint)(param_1 * 0x3D * 4)) & 0x800) != 0)
        {
            FUN_800567f8(unchecked((uint)(S16(0x800B43A0u + (uint)(param_1 * 0x7A * 2)) - 1)));
            W16(0x800B43A0u + (uint)(param_1 * 0x7A * 2), 0);
            FUN_80056670(0x5C, 0xFF, 0x1800);
        }
        uint uVar2 = (uint)rand();
        int iVar3 = S32(0x800B4340u + (uint)(param_1 * 0x3D * 4));
        uint uVar4 = (uint)rand();
        FUN_80031b20(0x367,
                     unchecked((int)(((uVar2 & 0x1F) - 0x10u) * 0x10000u + (uint)iVar3)),
                     0,
                     unchecked((int)(((uVar4 & 0x1F) - 0x10u) * 0x10000u +
                                     (uint)S32(0x800B4348u + (uint)(param_1 * 0x3D * 4)))),
                     0, 0, 0);
        return;
    }
}
