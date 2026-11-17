// PS1 0x80033488  FUN_80033488
// Traduzido de: referencia/GAME/80033488_FUN_80033488.c
// Queda/derrubada do personagem param_1: se +0x54 == 0, efeito FUN_80031c50(0x25E, x, 0, z),
// char_fall_sfx, FUN_8001f41c((signed char)+0x81, param_1, +0xC) e FUN_8001b850 quando
// param_1 > 1; caso contrario delega para FUN_800317d0(param_1).
// Globais com os nomes do C: DAT_800b436c (0x800B436C, +0x54 de g_chars), DAT_800b4340
//   (0x800B4340, +0x28), DAT_800b4348 (0x800B4348, +0x30), DAT_800b4324 (0x800B4324, +0xC)
//   e DAT_800b4399 (0x800B4399, +0x81).
// Constantes: 0x7a, 0x3d, 0xf4, 0x54, 0x25e, 0x28, 0x30, 0xc, 0x81, 2.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80033488)]
    public static void FUN_80033488(int param_1)
    {
        uint s1 = Enderecos.g_chars + (uint)(param_1 * 0xF4);
        if (S16(s1 + 0x54u) == 0)
        {
            FUN_80031c50(0x25Eu, U32(s1 + 0x28u), 0u, U32(s1 + 0x30u));
            char_fall_sfx(param_1);
            FUN_8001f41c((uint)S8(s1 + 0x81u), (uint)param_1, S32(s1 + 0xCu));
            if (param_1 > 1)
            {
                FUN_8001b850(S8(s1 + 0x81u), param_1);
            }
        }
        else
        {
            FUN_800317d0(param_1);
        }
    }
}
