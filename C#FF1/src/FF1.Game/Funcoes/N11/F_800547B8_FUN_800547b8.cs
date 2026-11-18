// PS1 0x800547B8  FUN_800547b8
// Traduzido de: referencia/GAME/800547B8_FUN_800547b8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800547B8)]
    public static void FUN_800547b8(int param_1)
    {
        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
        {
            if ((S8(0x800B4392 + (uint)(param_1 * 0xF4))) == -1)
            {
                FUN_800532b8(param_1);
            }
            else
            {
                FUN_8004c4d8((int)(Enderecos.g_chars + (uint)(param_1 * 0x3D * 4)), (int)(U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4))), 0xB);
            }
        }
        return;
    }
}
