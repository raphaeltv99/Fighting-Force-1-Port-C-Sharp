// PS1 0x8005392C  FUN_8005392c
// Traduzido de: referencia/GAME/8005392C_FUN_8005392c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005392C)]
    public static void FUN_8005392c(int param_1)
    {
        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
        {
            FUN_8004c4d8((int)(Enderecos.g_chars + (uint)(param_1 * 0x3D * 4)), (int)(U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4))), 0xC0);
            FUN_80030440(param_1);
            W32(0x800B43C8 + (uint)((param_1 * 0x3D) * 4), S32(0x80093DD0) + 0x78);
        }
        return;
    }
}
