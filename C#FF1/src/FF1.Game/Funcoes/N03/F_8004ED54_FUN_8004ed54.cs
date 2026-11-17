// PS1 0x8004ED54  FUN_8004ed54
// Traduzido de: referencia/GAME/8004ED54_FUN_8004ed54.c
// Se o personagem param_1 nao tem acao pendente (0x431C == -1), toca a animacao 0x113.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004ED54)]
    public static void FUN_8004ed54(int param_1)
    {
        if (S32(0x800B431Cu + (uint)(param_1 * 0x3D * 4)) == -1)
        {
            FUN_8004c4d8((int)(0x800B4318u + (uint)(param_1 * 0x3D * 4)),
                         (int)U32(0x800B3BE8u + (uint)(S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) * 4)), 0x113);
        }
        return;
    }
}
