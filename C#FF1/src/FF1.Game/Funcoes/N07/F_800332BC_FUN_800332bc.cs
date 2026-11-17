// PS1 0x800332BC  FUN_800332bc
// Traduzido de: referencia/GAME/800332BC_FUN_800332bc.c
// Queda do personagem param_1: efeito FUN_80031c50(0x25E, x, 0, z), duas passadas de
// FUN_8001f41c((signed char)+0x81, param_1, +0xC) com char_fall_sfx no meio e FUN_8001b850
// quando param_1 > 1.
// Globais com os nomes do C: DAT_800b4324 (0x800B4324, +0xC), DAT_800b4340 (0x800B4340, +0x28),
//   DAT_800b4348 (0x800B4348, +0x30) e DAT_800b4399 (0x800B4399, +0x81 de g_chars).
// Constantes: 0xf4, 0x3d, 0x25e, 0x28, 0x30, 0xc, 0x81, 2.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800332BC)]
    public static void FUN_800332bc(int param_1)
    {
        uint s0 = Enderecos.g_chars + (uint)(param_1 * 0xF4);
        FUN_80031c50(0x25Eu, U32(s0 + 0x28u), 0u, U32(s0 + 0x30u));
        FUN_8001f41c((uint)S8(s0 + 0x81u), (uint)param_1, S32(s0 + 0xCu));
        if (param_1 > 1)
        {
            FUN_8001b850(S8(s0 + 0x81u), param_1);
        }
        char_fall_sfx(param_1);
        FUN_8001f41c((uint)S8(s0 + 0x81u), (uint)param_1, S32(s0 + 0xCu));
        if (param_1 > 1)
        {
            FUN_8001b850(S8(s0 + 0x81u), param_1);
        }
    }
}
