// PS1 0x800455E4  FUN_800455e4
// Traduzido de: referencia/GAME/800455E4_FUN_800455e4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800455E4)]
    public static void FUN_800455e4(int param_1)
    {
        int iVar1;

        iVar1 = param_1 * 0xF4;
        if ((U16(0x800B436C + (uint)((param_1 * 0x7A) * 2))) == 0)
        {
            FUN_8001f41c((uint)((int)((sbyte)(U8(0x800B4399 + (uint)iVar1)))), (uint)param_1, (int)(U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))));
            if (1 < param_1)
            {
                FUN_8001b850((int)((sbyte)(U8(0x800B4399 + (uint)iVar1))), param_1);
            }
        }
        else
        {
            FUN_800317d0(param_1);
        }
        if (((U32(0x800B4334 + (uint)((param_1 * 0x3D) * 4))) & 0x800u) != 0u)
        {
            FUN_80031c50(0x25Eu, U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)), 0u, U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4)));
            char_fall_sfx(param_1);
            FUN_8001f41c((uint)((int)((sbyte)(U8(0x800B4399 + (uint)iVar1)))), (uint)param_1, (int)(U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))));
            if (1 < param_1)
            {
                FUN_8001b850((int)((sbyte)(U8(0x800B4399 + (uint)iVar1))), param_1);
            }
        }
        return;
    }
}
