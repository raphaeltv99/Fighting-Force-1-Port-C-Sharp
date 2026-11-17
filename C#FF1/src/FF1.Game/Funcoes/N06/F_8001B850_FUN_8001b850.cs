// PS1 0x8001B850  FUN_8001b850
// Traduzido de: referencia/GAME/8001B850_FUN_8001b850.c
// Arma a acao param_2 (arma/estado) no slot do personagem param_1 quando 2 <= param_2 ou
// 0x80093D5C == 2: se o short 0x42 do slot for <= 0 chama FUN_8001b8dc(param_1) e grava
// (char)param_2 em +0x74 e 0x3C em +0x76 (contador).
// Equivalencias com o C: (&DAT_800b435a)[param_1 * 0x7a] = short em 0x800B4318 + param_1*0xF4 + 0x42;
//   (&DAT_800b438c)[param_1 * 0xf4] = +0x74; (&DAT_800b438e)[param_1 * 0xf4] = +0x76.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001B850)]
    public static void FUN_8001b850(int param_1, int param_2)
    {
        if (1 < param_2 || S32(0x80093D5Cu) == 2)
        {
            uint slot = 0x800B4318u + (uint)param_1 * 0xF4u;
            if (S16(slot + 0x42u) < 1)
            {
                FUN_8001b8dc(param_1);
            }
            W8(slot + 0x74u, unchecked((byte)(sbyte)param_2));
            W8(slot + 0x76u, 0x3Cu);
        }
    }
}
