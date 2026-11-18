// PS1 0x80055770  FUN_80055770
// Traduzido de: referencia/GAME/80055770_FUN_80055770.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80055770)]
    public static void FUN_80055770(int param_1)
    {
        short sVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        uint uVar5;
        uint puVar6;   // uint*

        puVar6 = Enderecos.g_chars + (uint)((param_1 * 0x3D) * 4);
        uVar5 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4));
        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
        {
            iVar2 = (int)(U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4)));
            if (((uint)iVar2 - 0xEAu) < 2u)
            {
                iVar4 = (int)(U32(0x800B43D0 + (uint)((param_1 * 0x3D) * 4)));
                iVar2 = (int)(U32(0x800B43CC + (uint)((param_1 * 0x3D) * 4)));
                iVar3 = (int)((short)(U16(0x800B4360 + (uint)((param_1 * 0x7A) * 2))));
                W32(0x800B43C0 + (uint)(param_1 * 0xF4), 0xFFFFFFFFu);
                iVar2 = (int)(((uint)(U8((uint)(((iVar4 * 8) + iVar2) + 2)))) * (uint)(iVar3 - ((short)(U16(0x800B435A + (uint)((param_1 * 0x7A) * 2))))));
                if (iVar3 == 0)
                {
                    trap(0x1C00u);
                }
                if ((iVar3 == -1) && ((uint)iVar2 == 0x80000000u))
                {
                    trap(0x1800u);
                }
                W32(0x800B43C8 + (uint)((param_1 * 0x3D) * 4), (S32(0x80093DD0) + (iVar2 / iVar3)) + 1);
                FUN_8004c4d8((int)puVar6, (int)uVar5, 0xEC);
            }
            else if (iVar2 == 0xEC)
            {
                FUN_8004c4d8((int)puVar6, (int)uVar5, 0xED);
            }
            else
            {
                if (iVar2 != 0xED)
                {
                    if (iVar2 != 0xEE)
                    {
                        if (iVar2 != 0xEF)
                        {
                            return;
                        }
                        FUN_80053558(param_1);
                        return;
                    }
                    if (((int)(U32(0x800B43C8 + (uint)((param_1 * 0x3D) * 4)))) <= S32(0x80093DD0))
                    {
                        FUN_8004c4d8((int)puVar6, (int)uVar5, 0xEF);
                        sVar1 = (short)(U16(0x800B435A + (uint)((param_1 * 0x7A) * 2)));
                        W16(0x800B435A + (uint)((param_1 * 0x7A) * 2), sVar1 + 0x20);
                        if (((short)(sVar1 + 0x20)) <= ((short)(U16(0x800B4360 + (uint)((param_1 * 0x7A) * 2)))))
                        {
                            return;
                        }
                        W16(0x800B435A + (uint)((param_1 * 0x7A) * 2), U16(0x800B4360 + (uint)((param_1 * 0x7A) * 2)));
                        return;
                    }
                }
                FUN_8004c4d8((int)puVar6, (int)uVar5, 0xEE);
            }
        }
        return;
    }
}
