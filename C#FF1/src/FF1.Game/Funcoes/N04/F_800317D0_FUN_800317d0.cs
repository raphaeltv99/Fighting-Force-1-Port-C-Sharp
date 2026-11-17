// PS1 0x800317D0  FUN_800317d0
// Traduzido de: referencia/GAME/800317D0_FUN_800317d0.c
// Aloca um objeto por FUN_80030f44; o primeiro word vira 1 quando o tipo do personagem
// (0x800B434C) e 0x35, senao 0. Inicializa por FUN_80017f88(obj, param_1, 1), copia o
// angulo 0x800B4350 & 0x7FF em +0x10, sorteia 0xC..0x1B em +0x20 e zera +0x18 e +0x1A.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800317D0)]
    public static void FUN_800317d0(int param_1)
    {
        uint puVar2 = FUN_80030f44();
        if (puVar2 != 0)
        {
            if (S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) == 0x35)
            {
                W32(puVar2, 1);
            }
            else
            {
                W32(puVar2, 0);
            }
            FUN_80017f88((int)puVar2, param_1, 1);
            // C: *(ushort *)(puVar2 + 4) = ... — índices de word 4/6/8 => +0x10/+0x18/+0x20
            W16(puVar2 + 0x10, (ushort)(U16(0x800B4350u + (uint)(param_1 * 0x7A * 2)) & 0x7FF));
            ushort uVar1 = (ushort)rand();
            W16(puVar2 + 0x20, (ushort)((uVar1 & 0xF) + 0xC));
            W16(puVar2 + 0x18, 0);
            W16(puVar2 + 0x1A, 0);
        }
        return;
    }
}
