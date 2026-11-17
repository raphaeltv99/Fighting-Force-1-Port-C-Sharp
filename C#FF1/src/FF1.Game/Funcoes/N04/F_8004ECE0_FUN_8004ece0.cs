// PS1 0x8004ECE0  FUN_8004ece0
// Traduzido de: referencia/GAME/8004ECE0_FUN_8004ece0.c
// Se o tratador (0x800B431C) do personagem param_1 ainda nao foi definido (-1), arma o
// personagem com a animacao 0x112 do conjunto 0x800B3BE8 e toca o som 0xBB.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004ECE0)]
    public static void FUN_8004ece0(int param_1)
    {
        if (U32(0x800B431Cu + (uint)(param_1 * 0x3D * 4)) == 0xFFFFFFFFu)
        {
            FUN_8004c4d8((int)(0x800B4318u + (uint)(param_1 * 0x3D * 4)),
                         (int)U32(0x800B3BE8u + (uint)(S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) * 4)),
                         0x112);
            FUN_80056670(0xBB, 0xFF, 0x1000);
        }
        return;
    }
}
