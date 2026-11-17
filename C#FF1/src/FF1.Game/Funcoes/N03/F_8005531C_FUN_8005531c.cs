// PS1 0x8005531C  FUN_8005531c
// Traduzido de: referencia/GAME/8005531C_FUN_8005531c.c
// Sem acao pendente: toca 0xF3 + (rand() & 3).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005531C)]
    public static void FUN_8005531c(int param_1)
    {
        uint uVar1;
        uint uVar2 = U32(0x800B3BE8u + (uint)(S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) * 4));
        if (S32(0x800B431Cu + (uint)(param_1 * 0x3D * 4)) == -1)
        {
            uVar1 = (uint)rand();
            FUN_8004c4d8((int)(0x800B4318u + (uint)(param_1 * 0x3D * 4)), (int)uVar2,
                         (int)((uVar1 & 3) + 0xF3));
        }
        return;
    }
}
