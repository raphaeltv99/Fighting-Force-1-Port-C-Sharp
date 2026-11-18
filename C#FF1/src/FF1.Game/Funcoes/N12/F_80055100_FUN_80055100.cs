// PS1 0x80055100  FUN_80055100
// Traduzido de: referencia/GAME/80055100_FUN_80055100.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80055100)]
    public static void FUN_80055100(int param_1)
    {
        int iVar1;
        uint puVar2;   // uint*
        uint uVar3;

        puVar2 = Enderecos.g_chars + (uint)((param_1 * 0x3D) * 4);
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
                FUN_80053558(param_1);
                return;
            }
        }
        FUN_8004c4d8((int)puVar2, (int)uVar3, 0x3C);
        return;
    }
}
