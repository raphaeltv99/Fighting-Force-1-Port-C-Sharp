// PS1 0x80023DC0  FUN_80023dc0
// Traduzido de: referencia/GAME/80023DC0_FUN_80023dc0.c
// Tenta uma pegada entre o personagem S32(0x80094010) e param_1: sai cedo se o relogio 0x8009483C
// esta fora da janela, se o atacante ja esta em 0x32, com 0x800B4370 ocupado, sem vida
// (0x800B435A), com 0x800B4390 ocupado ou com a acao fora da lista (tabela 0x800B43E0, faixa
// 0x39..0x40 e 0x52/0x67/0x6C/0x71/0xEC). Grava os campos 0x800B4390..0x800B4393 e toca o som
// conforme o tipo (0x2F/0x43/0x53/0x67), depois anima os dois personagens (0xA6/0xAB).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80023DC0)]
    public static void FUN_80023dc0(int param_1)
    {
        int iVar2 = S32(0x80094010u);
        int iVar5 = S16(0x800B434Cu + (uint)param_1 * 0x7A * 2);
        uint uVar7 = U32(0x800B3BE8u + (uint)iVar5 * 4);
        if (0x4000 < unchecked((ushort)(U16(0x8009483Cu) + 0x2000u)))
        {
            return;
        }
        int iVar3 = S32(0x80094010u) * 0xF4;
        int iVar1 = S32(0x80094010u) * 0x3D;
        if (S16(0x800B434Cu + (uint)iVar2 * 0x7A * 2) == 0x32)
        {
            return;
        }
        if (S16(0x800B4370u + (uint)iVar2 * 0x7A * 2) != -1)
        {
            return;
        }
        int iVar4 = FUN_8004c9b0(unchecked((int)(Enderecos.g_chars + (uint)iVar1 * 4)));
        if (S16(0x800B435Au + (uint)iVar2 * 0x7A * 2) < 1)
        {
            return;
        }
        if (S8(0x800B4390u + (uint)iVar3) != -1)
        {
            return;
        }
        if (iVar4 != S32(0x800B43E0u + (uint)iVar3)
            && unchecked((uint)(iVar4 - 0x39)) > 7u
            && iVar4 != 0xEC
            && iVar4 != 0x52 && iVar4 != 0x67
            && iVar4 != 0x71 && iVar4 != 0x6C)
        {
            return;
        }
        FUN_80017e30(S32(0x80094010u));
        FUN_80017e30(param_1);
        W8(0x800B4391u + (uint)param_1 * 0xF4, 0);
        W8(0x800B4390u + (uint)iVar3, unchecked((byte)param_1));
        W8(0x800B4391u + (uint)iVar3, 0);
        W8(0x800B4392u + (uint)param_1 * 0xF4, unchecked((byte)S32(0x80094010u)));
        W8(0x800B4393u + (uint)iVar3, 0x32);
        uint uVar6;
        if (iVar5 == 0)
        {
            uVar6 = 0x2F;
        }
        else if (iVar5 == 1)
        {
            uVar6 = 0x43;
        }
        else if (iVar5 == 2)
        {
            uVar6 = 0x53;
        }
        else
        {
            if (iVar5 != 3)
            {
                // LAB_80023F78: tipo fora de 0..3 nao toca som
                FUN_800237cc(unchecked((int)(Enderecos.g_chars + (uint)param_1 * 0x3D * 4)), uVar7, 0xA6);
                FUN_800237cc(unchecked((int)(Enderecos.g_chars + (uint)iVar1 * 4)),
                             U32(0x800B3BE8u + (uint)S16(0x800B434Cu + (uint)iVar2 * 0x7A * 2) * 4), 0xAB);
                return;
            }
            uVar6 = 0x67;
        }
        FUN_80056670((int)uVar6, 0xFF, 0x1800);
        FUN_800237cc(unchecked((int)(Enderecos.g_chars + (uint)param_1 * 0x3D * 4)), uVar7, 0xA6);
        FUN_800237cc(unchecked((int)(Enderecos.g_chars + (uint)iVar1 * 4)),
                     U32(0x800B3BE8u + (uint)S16(0x800B434Cu + (uint)iVar2 * 0x7A * 2) * 4), 0xAB);
    }
}
