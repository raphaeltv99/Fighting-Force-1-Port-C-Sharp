// PS1 0x8004E3D8  FUN_8004e3d8
// Traduzido de: referencia/GAME/8004E3D8_FUN_8004e3d8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004E3D8)]
    public static void FUN_8004e3d8(int param_1)
    {
        short sVar1;

        if (0 < ((short)(U16(0x800B4368 + (uint)((param_1 * 0x7A) * 2)))))
        {
            if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
            {
                // O MIPS calcula s0 = g_chars + param_1 * 0xF4.
                FUN_8004c4d8((int)(Enderecos.g_chars + (uint)(param_1 * 0x3D * 4)), (int)(U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4))), (int)(U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))));
            }
            sVar1 = (short)(U16(0x800B4368 + (uint)((param_1 * 0x7A) * 2)));
            W16(0x800B4368 + (uint)((param_1 * 0x7A) * 2), sVar1 + -1);
            if (sVar1 != 1)
            {
                return;
            }
        }
        FUN_8004f000(param_1);
        return;
    }
}
