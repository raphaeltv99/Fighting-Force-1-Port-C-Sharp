// PS1 0x8004BF3C  FUN_8004bf3c
// Traduzido de: referencia/GAME/8004BF3C_FUN_8004bf3c.c
// Se o personagem param_1 nao tem acao pendente (0x431C == -1), toca a animacao 0x45.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004BF3C)]
    public static void FUN_8004bf3c(int param_1)
    {
        if (S32(0x800B431Cu + (uint)(param_1 * 0x3D * 4)) == -1)
        {
            FUN_8004c4d8((int)(0x800B4318u + (uint)(param_1 * 0x3D * 4)),
                         (int)U32(0x800B3BE8u + (uint)(S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) * 4)), 0x45);
        }
        return;
    }
}
