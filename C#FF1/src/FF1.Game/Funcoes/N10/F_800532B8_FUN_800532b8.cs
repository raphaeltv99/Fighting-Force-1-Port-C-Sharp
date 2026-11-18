// PS1 0x800532B8  FUN_800532b8
// Traduzido de: referencia/GAME/800532B8_FUN_800532b8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800532B8)]
    public static void FUN_800532b8(int param_1)
    {
        using var quadro = new Quadro(56);
        short sVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        uint puVar5;   // uint*
        uint uVar6;

        iVar2 = param_1 * 0xF4;
        puVar5 = Enderecos.g_chars + (uint)(param_1 * 0x3D * 4);
        uVar6 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4));
        FUN_8004c9b0((int)puVar5);
        sVar1 = (short)(FUN_800483bc(param_1, (int)(U32(0x800B4340 + (uint)(((S32(0x800B43C0 + (uint)iVar2)) * 0x3D) * 4))), (int)(U32(0x800B4348 + (uint)(((S32(0x800B43C0 + (uint)iVar2)) * 0x3D) * 4)))));
        if (((ushort)((uint)sVar1 + 0x1000u)) < 0x2001)
        {
            iVar4 = (int)(S8((uint)(((unchecked((int)0x800B4394u)) + iVar2) + 2)));
            if (((iVar4 != -1) && (((int)(U32(0x800B43C8 + (uint)((param_1 * 0x3D) * 4)))) <= S32(0x80093DD0))) && (((ushort)((uint)sVar1 + 0x7FFu)) < 0xFFF))
            {
                iVar3 = (int)(U32(Enderecos.g_weapons + (uint)((iVar4 * 9) * 4)));
                if (((uint)iVar3 - 0x1F3u) < 5u)
                {
                    if (0 < ((short)(U16(0x8009A3DE + (uint)((iVar4 * 0x12) * 2)))))
                    {
                        W16(0x8009A3DE + (uint)((iVar4 * 0x12) * 2), (U16(0x8009A3DE + (uint)((iVar4 * 0x12) * 2))) + -1);
                        FUN_8004c4d8((int)puVar5, (int)uVar6, 0x10E);
                        return;
                    }
                    goto LAB_80053518;
                }
                if (((iVar3 == 0x1FA) || (iVar3 == 0x1FD)) || (((uint)iVar3 - 0x1FBu) < 2u))
                {
                    if (((short)(U16(0x8009A3DE + (uint)((iVar4 * 0x12) * 2)))) < 1)
                    {
                        goto LAB_80053518;
                    }
                    W16(0x8009A3DE + (uint)((iVar4 * 0x12) * 2), (U16(0x8009A3DE + (uint)((iVar4 * 0x12) * 2))) + -1);
                    FUN_8004c4d8((int)puVar5, (int)uVar6, 0xC3);
                    FUN_800301cc(param_1);
                    goto LAB_80053500;
                }
            }
            iVar2 = (int)(S8((uint)(((unchecked((int)0x800B4394u)) + iVar2) + 1)));
            if (((iVar2 != -1) && (((int)(U32(0x800B43C8 + (uint)((param_1 * 0x3D) * 4)))) <= S32(0x80093DD0))) && ((((ushort)((uint)sVar1 + 0x7FFu)) < 0xFFF) && ((U32(Enderecos.g_weapons + (uint)((iVar2 * 9) * 4))) == 0x203u)))
            {
                if (0 < ((short)(U16(0x8009A3DE + (uint)((iVar2 * 0x12) * 2)))))
                {
                    W16(0x8009A3DE + (uint)((iVar2 * 0x12) * 2), (U16(0x8009A3DE + (uint)((iVar2 * 0x12) * 2))) + -1);
                    FUN_800237cc((int)puVar5, uVar6, 0xC1);
                    FUN_80030310(param_1);
                    goto LAB_80053500;
                }
                goto LAB_80053518;
            }
        }
        else
        {
            W32(0x800B43C8 + (uint)((param_1 * 0x3D) * 4), S32(0x80093DD0) + 5);
        }
        FUN_80048530(param_1);
        return;
    LAB_80053500:
        W32(0x800B43C8 + (uint)((param_1 * 0x3D) * 4), S32(0x80093DD0) + 0x96);
        return;
    LAB_80053518:
        FUN_8004c4d8((int)puVar5, (int)uVar6, 0x9F);
        return;
    }
}
