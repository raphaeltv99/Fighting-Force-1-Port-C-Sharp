// PS1 0x8004CD5C  FUN_8004cd5c
// Traduzido de: referencia/GAME/8004CD5C_FUN_8004cd5c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004CD5C)]
    public static void FUN_8004cd5c(int param_1)
    {
        int iVar1;
        uint uVar2;

        uVar2 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4));
        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
        {
            iVar1 = (int)((sbyte)(U8(0x800B4392 + (uint)(param_1 * 0xF4))));
            if (iVar1 == -1)
            {
                FUN_800532b8(param_1);
            }
            else
            {
                FUN_800237cc((int)(Enderecos.g_chars + (uint)((iVar1 * 0x3D) * 4)), U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar1 * 0x7A) * 2)))) * 4)), 0x4D);
                FUN_800237cc((int)(Enderecos.g_chars + (uint)((param_1 * 0x3D) * 4)), uVar2, 0xA9);
                FUN_800235c4((int)(Enderecos.g_chars + (uint)((param_1 * 0x3D) * 4)), (int)(Enderecos.g_chars + (uint)((iVar1 * 0x3D) * 4)));
            }
        }
        return;
    }
}
