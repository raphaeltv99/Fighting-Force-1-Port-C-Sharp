// PS1 0x800336CC  FUN_800336cc
// Traduzido de: referencia/GAME/800336CC_FUN_800336cc.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800336CC)]
    public static void FUN_800336cc(int param_1)
    {
        FUN_80031c50(0x25Eu, U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)), 0u, U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4)));
        char_fall_sfx(param_1);
        FUN_8001f41c((uint)((int)((sbyte)(U8(0x800B4399 + (uint)(param_1 * 0xF4))))), (uint)param_1, (int)(U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))));
        if (1 < param_1)
        {
            FUN_8001b850((int)((sbyte)(U8(0x800B4399 + (uint)(param_1 * 0xF4)))), param_1);
        }
        return;
    }
}
