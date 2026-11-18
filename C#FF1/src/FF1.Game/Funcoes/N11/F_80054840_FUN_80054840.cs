// PS1 0x80054840  FUN_80054840
// Traduzido de: referencia/GAME/80054840_FUN_80054840.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80054840)]
    public static void FUN_80054840(int param_1)
    {
        uint uVar1;
        uint uVar2;

        uVar2 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4));
        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
        {
            if ((S8(0x800B4392 + (uint)(param_1 * 0xF4))) == -1)
            {
                FUN_800532b8(param_1);
            }
            else
            {
                uVar1 = rand();
                if ((uVar1 & 1u) == 0u)
                {
                    FUN_8004c4d8((int)(Enderecos.g_chars + (uint)(param_1 * 0x3D * 4)), (int)uVar2, 0xD);
                }
                else
                {
                    FUN_8004c4d8((int)(Enderecos.g_chars + (uint)(param_1 * 0x3D * 4)), (int)uVar2, 0xC);
                }
            }
        }
        return;
    }
}
