// PS1 0x80031CD8  FUN_80031cd8
// Trazido de: referencia/GAME/80031CD8_FUN_80031cd8.c
// Aloca um bloco com FUN_80030f44 (retorna 0 se nao houver vaga), guarda os 4 argumentos nas
// primeiras palavras e sorteia aleatorios (rand) para +0x10, +0x12, +0x14, +0x18 e +0x20.
// Os indices de palavra do C ficam como "N * 4" (sh 0x10/0x12/0x14/0x18/0x20 no assembly).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80031CD8)]
    public static void FUN_80031cd8(uint param_1, uint param_2, uint param_3, uint param_4)
    {
        ushort uVar1;
        short sVar2;
        uint puVar3;

        puVar3 = FUN_80030f44();
        if (puVar3 != 0)
        {
            uVar1 = (ushort)rand();
            W32(puVar3, param_1);
            W32(puVar3 + 1 * 4, param_2);
            W32(puVar3 + 2 * 4, param_3);
            W32(puVar3 + 3 * 4, param_4);
            W16(puVar3 + 4 * 4, (short)(uVar1 & 0x7FF));
            sVar2 = (short)rand();
            W16(puVar3 + 0x12, (short)(sVar2 << 1));
            sVar2 = (short)rand();
            W16(puVar3 + 5 * 4, (short)(sVar2 << 1));
            uVar1 = (ushort)rand();
            W16(puVar3 + 6 * 4, (short)((uVar1 & 0x3F) + 0x50));
            uVar1 = (ushort)rand();
            W16(puVar3 + 8 * 4, (short)((uVar1 & 0x3F) + 0x50));
            FUN_8002f828(puVar3);
            W16(puVar3 + 0x1A, 0);
            FUN_8002f828(puVar3);
            W16(puVar3 + 0x1A, 0);
        }
        return;
    }
}
