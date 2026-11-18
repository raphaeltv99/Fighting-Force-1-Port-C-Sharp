// PS1 0x80053034  FUN_80053034
// Traduzido de: referencia/GAME/80053034_FUN_80053034.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80053034)]
    public static void FUN_80053034(int param_1)
    {
        short sVar1;
        int iVar2;
        uint uVar3;

        uVar3 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4));
        if ((U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) == 0x11Fu)
        {
            iVar2 = (int)((U32(0x800B4344 + (uint)((param_1 * 0x3D) * 4))) + (uint)(S32(0x80093DAC) * 0x10000));
            W32(0x800B4344 + (uint)((param_1 * 0x3D) * 4), iVar2);
            if (-1 < iVar2)
            {
                W16(0x800B4368 + (uint)((param_1 * 0x7A) * 2), (ushort)0x1C);
                W32(0x800B4344 + (uint)((param_1 * 0x3D) * 4), 0u);
                // O MIPS calcula s0 = g_chars + param_1 * 0xF4.
                FUN_8004c4d8((int)(Enderecos.g_chars + (uint)(param_1 * 0x3D * 4)), (int)uVar3, 0x120);
                return;
            }
            W16(0x800B4368 + (uint)((param_1 * 0x7A) * 2), (ushort)2);
        }
        else if ((U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) == 0x120u)
        {
            sVar1 = (short)(U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2)));
            W32(0x800B4340 + (uint)((param_1 * 0x3D) * 4), (U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4))) + (uint)(((short)(U16(0x800802D0 + (uint)(((short)(U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2)))) * 2)))) * 0x20));
            W32(0x800B4348 + (uint)((param_1 * 0x3D) * 4), (U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4))) + (uint)(((short)(U16(0x800806D0 + (uint)(sVar1 * 2)))) * -0x20));
        }
        if ((U16(0x800B4368 + (uint)((param_1 * 0x7A) * 2))) != 0)
        {
            if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
            {
                iVar2 = (int)(U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4)));
                if (iVar2 == 0x11A)
                {
                    iVar2 = 0x11B;
                }
                else if (iVar2 == 0x11B)
                {
                    iVar2 = 0x11C;
                }
                else if (iVar2 == 0x11C)
                {
                    iVar2 = S32(0x800B43E0 + (uint)(param_1 * 0xF4));
                }
                FUN_8004c4d8((int)(Enderecos.g_chars + (uint)(param_1 * 0x3D * 4)), (int)uVar3, iVar2);
            }
            sVar1 = (short)(U16(0x800B4368 + (uint)((param_1 * 0x7A) * 2)));
            W16(0x800B4368 + (uint)((param_1 * 0x7A) * 2), sVar1 + -1);
            if (sVar1 != 1)
            {
                return;
            }
        }
        FUN_80053278(param_1);
        return;
    }
}
