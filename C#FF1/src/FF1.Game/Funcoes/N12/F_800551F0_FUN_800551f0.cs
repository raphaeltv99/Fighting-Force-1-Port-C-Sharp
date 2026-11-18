// PS1 0x800551F0  FUN_800551f0
// Traduzido de: referencia/GAME/800551F0_FUN_800551f0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800551F0)]
    public static void FUN_800551f0(int param_1)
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
        if (iVar1 != 0xD0)
        {
            if (iVar1 != 0xD2)
            {
                if (iVar1 != 0xD1)
                {
                    return;
                }
                FUN_80053558(param_1);
                return;
            }
            if ((((S32(0x800B43C0 + (uint)(param_1 * 0xF4))) == -1) || ((S32(0x800B43BC + (uint)(param_1 * 0xF4))) == 4)) || ((U32(0x800B4324 + (uint)(((S32(0x800B43C0 + (uint)(param_1 * 0xF4))) * 0x3D) * 4))) != 0x43u))
            {
                FUN_8004c4d8((int)puVar2, (int)uVar3, 0xD1);
                return;
            }
        }
        FUN_8004c4d8((int)puVar2, (int)uVar3, 0xD2);
        return;
    }
}
