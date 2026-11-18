// PS1 0x80053E1C  FUN_80053e1c
// Traduzido de: referencia/GAME/80053E1C_FUN_80053e1c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80053E1C)]
    public static void FUN_80053e1c(int param_1)
    {
        int iVar1;
        int iVar2;
        uint uVar3;

        iVar2 = param_1 * 0xF4;
        uVar3 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4));
        if (((sbyte)(U8(0x800B4392 + (uint)iVar2))) != -1)
        {
            W8(0x800B4390 + (uint)(((sbyte)(U8(0x800B4392 + (uint)iVar2))) * 0xF4), (byte)0xFF);
            W8(0x800B4392 + (uint)iVar2, (byte)0xFF);
        }
        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
        {
            if (((short)(U16(0x800B435A + (uint)((param_1 * 0x7A) * 2)))) < 1)
            {
                W32(0x80093D24, S32(0x80093D24) + 1);
                FUN_80017e30(param_1);
                FUN_8004c4d8((int)(Enderecos.g_chars + (uint)((param_1 * 0x3D) * 4)), (int)uVar3, 0x93);
                W32(0x800B43C0 + (uint)iVar2, 0xFFFFFFFFu);
            }
            else if (((short)(U16(0x800B4362 + (uint)((param_1 * 0x7A) * 2)))) < 0x21)
            {
                FUN_80053558(param_1);
            }
            else
            {
                FUN_8004c4d8((int)(Enderecos.g_chars + (uint)((param_1 * 0x3D) * 4)), (int)uVar3, 0x67);
                iVar1 = S32(0x80093DD0);
                W32(0x800B43C0 + (uint)iVar2, 0xFFFFFFFFu);
                W32(0x800B43C8 + (uint)((param_1 * 0x3D) * 4), iVar1 + 0x1E);
            }
        }
        return;
    }
}
