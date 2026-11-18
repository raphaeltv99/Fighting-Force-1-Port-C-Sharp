// PS1 0x8004E484  FUN_8004e484
// Traduzido de: referencia/GAME/8004E484_FUN_8004e484.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004E484)]
    public static void FUN_8004e484(int param_1)
    {
        int iVar1;
        uint puVar2;   // uint*
        uint uVar3;

        // O MIPS calcula s0 = g_chars + param_1 * 0xF4.
        puVar2 = Enderecos.g_chars + (uint)(param_1 * 0x3D * 4);
        uVar3 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4));
        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) != 0xFFFFFFFFu)
        {
            return;
        }
        iVar1 = FUN_8004c9b0((int)puVar2);
        if (iVar1 == 0x39)
        {
            W32(0x800B431C + (uint)((param_1 * 0x3D) * 4), 0xFFFFFFFFu);
        }
        else
        {
            if (iVar1 == 0x3C)
            {
                FUN_8004c4d8((int)puVar2, (int)uVar3, 0x3A);
                return;
            }
            if (iVar1 != 0x3B)
            {
                if (iVar1 != 0x3A)
                {
                    return;
                }
                FUN_8004f000(param_1);
                return;
            }
        }
        FUN_8004c4d8((int)puVar2, (int)uVar3, 0x3C);
        return;
    }
}
