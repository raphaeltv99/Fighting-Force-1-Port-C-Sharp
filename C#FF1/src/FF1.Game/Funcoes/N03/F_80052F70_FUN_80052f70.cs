// PS1 0x80052F70  FUN_80052f70
// Traduzido de: referencia/GAME/80052F70_FUN_80052f70.c
// Se a animacao corrente (0x800B4324) e 0xAB e o byte 0x4390 e -1, toca a animacao guardada
// no dword 0x800B43E0 do personagem.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80052F70)]
    public static void FUN_80052f70(int param_1)
    {
        if (S32(0x800B4324u + (uint)(param_1 * 0x3D * 4)) == 0xAB &&
            S8(0x800B4390u + (uint)(param_1 * 0xF4)) == -1)
        {
            FUN_8004c4d8((int)(0x800B4318u + (uint)(param_1 * 0x3D * 4)),
                         (int)U32(0x800B3BE8u + (uint)(S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) * 4)),
                         (int)U32(0x800B43E0u + (uint)(param_1 * 0xF4)));
        }
        return;
    }
}
