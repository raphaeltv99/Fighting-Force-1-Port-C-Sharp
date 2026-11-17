// PS1 0x8002DA3C  FUN_8002da3c
// Trazido de: referencia/GAME/8002DA3C_FUN_8002da3c.c
// param_1 aponta para um bloco de 0x38 bytes. Campos em meia-palavra: +0x12/+0x14 (angulos),
// +0x1a/+0x16 (velocidade angular), +0x20 (contador), +0x1e (id), +0x10 e +0x34 (giro do modelo).
// Os indices de palavra do C ficam como "N * 4": param_1[4] = +0x10, param_1[5] = +0x14,
// param_1[8] = +0x20, param_1[0xd] = +0x34 (lh/lhu/sh confirmam em 8002DAB8..8002DB88).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002DA3C)]
    public static void FUN_8002da3c(int param_1)
    {
        uint uVar1;
        int iVar2;

        iVar2 = (int)S16((uint)(param_1 + 0x1A)) +
                ((-(int)S16((uint)(param_1 + 0x1A)) - (int)S16((uint)(param_1 + 0x12))) >> 3);
        W16((uint)(param_1 + 0x1A), (short)iVar2);
        iVar2 = (int)U16((uint)(param_1 + 0x12)) + ((iVar2 * 0x10000) >> 0x12);
        W16((uint)(param_1 + 0x12), (short)iVar2);
        if (0x400 < (iVar2 * 0x10000) >> 0x10)
        {
            W16((uint)(param_1 + 0x12), 0x400);
        }
        if (S16((uint)(param_1 + 0x12)) < -0x400)
        {
            W16((uint)(param_1 + 0x12), 0xFC00);
        }
        iVar2 = (int)S16((uint)(param_1 + 0x16)) +
                ((-(int)S16((uint)(param_1 + 0x16)) - (int)S16((uint)(param_1 + 5 * 4))) >> 3);
        W16((uint)(param_1 + 0x16), (short)iVar2);
        iVar2 = (int)U16((uint)(param_1 + 5 * 4)) + ((iVar2 * 0x10000) >> 0x12);
        W16((uint)(param_1 + 5 * 4), (short)iVar2);
        if (0x600 < (iVar2 * 0x10000) >> 0x10)
        {
            W16((uint)(param_1 + 5 * 4), 0x600);
        }
        if (S16((uint)(param_1 + 5 * 4)) < -0x600)
        {
            W16((uint)(param_1 + 5 * 4), 64000);
        }
        if (0 < S16((uint)(param_1 + 8 * 4)))
        {
            uVar1 = (uint)((int)S16((uint)(param_1 + 8 * 4)) - 1);
            W16((uint)(param_1 + 8 * 4), (short)uVar1);
            if ((uVar1 & 0xFFFF) == 0)
            {
                FUN_800567f8((uint)((int)S16((uint)(param_1 + 0x1E)) + -1));
                W16((uint)(param_1 + 0x1E), 0);
            }
        }
        if (S32((uint)param_1) == 0x2D0)
        {
            W16((uint)(param_1 + 4 * 4), (short)((int)S16((uint)(param_1 + 4 * 4)) + 0x100));
            W16((uint)(param_1 + 0xD * 4), (short)((int)S16((uint)(param_1 + 0xD * 4)) + 0x100));
        }
        return;
    }
}
