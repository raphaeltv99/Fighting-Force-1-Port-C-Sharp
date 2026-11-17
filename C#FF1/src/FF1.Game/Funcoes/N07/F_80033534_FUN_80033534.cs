// PS1 0x80033534  FUN_80033534
// Traduzido de: referencia/GAME/80033534_FUN_80033534.c
// Queda/derrubada com efeito extra: guarda angulo +0x38, x +0x28, y +0x2C e z +0x30. Com
// +0x54 == 0: se ataque +0xC == 0xBD, 12 pares FUN_8003124c/FUN_80031164 (5o arg = S16 +0x38),
// 0x80094190 = 4, 0x800941A8 = 8 e som 0x4E; depois FUN_8001f41c((signed char)+0x81, ...) e
// FUN_8001b850 quando param_1 > 1. Com +0x54 != 0 delega para FUN_800317d0. Por fim, se os flags
// +0x1C tiverem o bit 0x800: FUN_80031c50(0x25E, x, 0, z), char_fall_sfx, FUN_8001f41c e
// FUN_8001b850 (param_1 > 1).
// Globais com os nomes do C: DAT_80094190 (0x80094190), DAT_800941a8 (0x800941A8), DAT_800b4324
//   (0x800B4324, +0xC), DAT_800b4334 (0x800B4334, +0x1C), DAT_800b4340 (0x800B4340, +0x28),
//   DAT_800b4344 (0x800B4344, +0x2C), DAT_800b4348 (0x800B4348, +0x30), DAT_800b4350
//   (0x800B4350, +0x38), DAT_800b436c (0x800B436C, +0x54) e DAT_800b4399 (0x800B4399, +0x81).
// Constantes: 0xf4, 0x7a, 0x3d, 0x38, 0x28, 0x2c, 0x30, 0x54, 0xc, 0xbd, 0xc, 4, 8, 0x4e,
//   0xff, 0x1600, 0x81, 2, 0x1c, 0x800, 0x25e.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80033534)]
    public static void FUN_80033534(int param_1)
    {
        uint s0 = Enderecos.g_chars + (uint)(param_1 * 0xF4);
        short sVar1 = S16(s0 + 0x38u);
        uint uVar6 = U32(s0 + 0x28u);
        uint uVar5 = U32(s0 + 0x2Cu);
        uint uVar4 = U32(s0 + 0x30u);
        if (S16(s0 + 0x54u) == 0)
        {
            if (S32(s0 + 0xCu) == 0xBD)
            {
                int iVar3 = 0;
                do
                {
                    FUN_8003124c(param_1, uVar6, uVar5, uVar4, sVar1);
                    FUN_80031164(param_1, uVar6, uVar5, uVar4, sVar1);
                    iVar3++;
                } while (iVar3 < 0xC);
                W32(0x80094190u, 4);
                W32(0x800941A8u, 8);
                FUN_80056670(0x4E, 0xFF, 0x1600);
            }
            FUN_8001f41c((uint)S8(s0 + 0x81u), (uint)param_1, S32(s0 + 0xCu));
            if (param_1 > 1)
            {
                FUN_8001b850(S8(s0 + 0x81u), param_1);
            }
        }
        else
        {
            FUN_800317d0(param_1);
        }
        if ((U32(s0 + 0x1Cu) & 0x800u) != 0)
        {
            FUN_80031c50(0x25Eu, U32(s0 + 0x28u), 0u, U32(s0 + 0x30u));
            char_fall_sfx(param_1);
            FUN_8001f41c((uint)S8(s0 + 0x81u), (uint)param_1, S32(s0 + 0xCu));
            if (param_1 > 1)
            {
                FUN_8001b850(S8(s0 + 0x81u), param_1);
            }
        }
    }
}
