// PS1 0x8003B83C  FUN_8003b83c
// Traduzido de: referencia/GAME/8003B83C_FUN_8003b83c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003B83C)]
    public static void FUN_8003b83c(int param_1)
    {
        if ((S32(Enderecos.g_level) == 4) && (S32(0x80093DD0) < 0x294))
        {
            if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
            {
                FUN_8004c4d8((int)(Enderecos.g_chars + (uint)(param_1 * 0xF4)), (int)(U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4))), (int)(U32(0x800B43E0 + (uint)(param_1 * 0xF4))));
            }
        }
        else
        {
            FUN_80052944(param_1);
        }
        return;
    }
}
