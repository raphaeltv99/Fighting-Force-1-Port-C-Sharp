// PS1 0x80053A70  FUN_80053a70
// Traduzido de: referencia/GAME/80053A70_FUN_80053a70.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80053A70)]
    public static void FUN_80053a70(int param_1)
    {
        uint uVar1;
        int iVar2;
        uint uVar3;

        uVar3 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4));
        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
        {
            iVar2 = (int)(S8((uint)(((unchecked((int)0x800B4394u)) + (param_1 * 0xF4)) + 2)));
            if ((iVar2 == -1) || (4u < ((U32(Enderecos.g_weapons + (uint)((iVar2 * 9) * 4))) - 0x1F3u)))
            {
                FUN_80053558(param_1);
            }
            else
            {
                uVar1 = rand();
                FUN_8004c4d8((int)(Enderecos.g_chars + (uint)((param_1 * 0x3D) * 4)), (int)uVar3, (int)((uVar1 & 1u) + 0xF7u));
            }
        }
        return;
    }
}
