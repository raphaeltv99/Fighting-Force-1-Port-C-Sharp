// PS1 0x800565A4  FUN_800565a4
// Traduzido de: referencia/GAME/800565A4_FUN_800565a4.c
// Enquanto 0x80094338 < 0x11 toca a animacao guardada em 0x800B43E0 e reinicia o contador de
// 0x800B4368 em 0x3C; depois disso, sem acao pendente, continua a animacao corrente.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800565A4)]
    public static void FUN_800565a4(int param_1)
    {
        if (S32(0x80094338u) < 0x11)
        {
            FUN_8004c4d8((int)(0x800B4318u + (uint)(param_1 * 0x3D * 4)),
                         (int)U32(0x800B3BE8u + (uint)(S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) * 4)),
                         (int)U32(0x800B43E0u + (uint)(param_1 * 0xF4)));
            W16(0x800B4368u + (uint)(param_1 * 0x7A * 2), 0x3C);
        }
        else if (S32(0x800B431Cu + (uint)(param_1 * 0x3D * 4)) == -1)
        {
            FUN_80019f00(0x800B4318u + (uint)(param_1 * 0x3D * 4),
                         (int)U32(0x800B3BE8u + (uint)(S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) * 4)),
                         S32(0x800B4324u + (uint)(param_1 * 0x3D * 4)));
        }
        return;
    }
}
