// PS1 0x800338E0  FUN_800338e0
// Traduzido de: referencia/GAME/800338E0_FUN_800338e0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800338E0)]
    public static void FUN_800338e0(int param_1)
    {
        using var quadro = new Quadro(12); // local_30, local_2c e local_28 são contíguos no MIPS.
        uint local_30;
        int iVar1;
        uint local_2c;
        uint local_28;

        if ((U16(0x800B436C + (uint)((param_1 * 0x7A) * 2))) == 0)
        {
            FUN_80031c50(0x25Eu, U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)), 0u, U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4)));
            if ((U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) == 0xBBu)
            {
                FUN_8001b9f4(param_1, 1, quadro.Endereco);
                local_30 = U32(quadro.Endereco);
                local_2c = U32(quadro.Endereco + 4);
                local_28 = U32(quadro.Endereco + 8);
                FUN_80056670(0x23, 0xFF, 0x1800);
                char_hit_sfx(param_1);
                W32(0x800941A8, 0x10u);
                W32(0x80094190, 4u);
                iVar1 = 0;
                do
                {
                    FUN_8003124c(param_1, local_30, local_2c, local_28, (short)((int)((short)(U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2))))));
                    iVar1 = iVar1 + 1;
                } while (iVar1 < 0xC);
                iVar1 = 0;
                do
                {
                    FUN_80031164(param_1, local_30, local_2c, local_28, (short)((int)((short)(U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2))))));
                    iVar1 = iVar1 + 1;
                } while (iVar1 < 0xC);
            }
            char_fall_sfx(param_1);
            FUN_8001f41c((uint)((int)((sbyte)(U8(0x800B4399 + (uint)(param_1 * 0xF4))))), (uint)param_1, (int)(U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))));
            if (1 < param_1)
            {
                FUN_8001b850((int)((sbyte)(U8(0x800B4399 + (uint)(param_1 * 0xF4)))), param_1);
            }
        }
        else
        {
            FUN_800317d0(param_1);
        }
        return;
    }
}
