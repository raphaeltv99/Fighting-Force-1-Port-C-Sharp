// PS1 0x8004CFE4  FUN_8004cfe4
// Traduzido de: referencia/GAME/8004CFE4_FUN_8004cfe4.c
// &DAT_800b43bc/&DAT_800b43c0/&DAT_800b43f0/&DAT_800b43f4 + iVar3: globais sem tipo, então o
// deslocamento é em bytes (iVar3 = param_1 * 0xF4).
// (&DAT_800b4340)/(&DAT_800b4348)[idx * 0x3d] são os words 0x800B4340/0x800B4348 + idx * 0xF4.
// (&DAT_8009a3cc)/(&DAT_8009a3d4)[idx * 9] são os words 0x8009A3CC/0x8009A3D4 + idx * 0x24.
// Acesso parcial do Ghidra: &DAT_800b4340/&DAT_800b4348 + iVar3 + 2 são os shorts 0x800B4342/0x800B434A.
// LAB_8004d068: quando o alvo é -1 o C recarrega 0x800B43BC (vale 1) e cai no teste "!= 4"; a
// flag "lab" mantém a mesma ordem e a mesma releitura.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004CFE4)]
    public static int FUN_8004cfe4(int param_1)
    {
        ushort uVar1;
        short sVar2;
        int iVar3;
        uint uVar4;
        int iVar5;
        uint uVar6;
        int iVar7;

        iVar3 = param_1 * 0xf4;
        iVar5 = S32(0x800B43BC + (uint)iVar3);
        bool lab = iVar5 != 1;
        if (!lab)
        {
            iVar5 = S32(0x800B43C0 + (uint)iVar3);
            if (iVar5 == -1)
            {
                iVar5 = S32(0x800B43BC + (uint)iVar3);
                lab = true;
            }
        }
        if (lab)
        {
            if (iVar5 != 4)
            {
                return -1;
            }
            iVar5 = S32(0x800B43C0 + (uint)iVar3);
            if (iVar5 == -1)
            {
                return -1;
            }
            iVar7 = S32(0x8009A3CC + (uint)(iVar5 * 9 * 4));
            iVar5 = S32(0x8009A3D4 + (uint)(iVar5 * 9 * 4));
        }
        else
        {
            iVar7 = S32(0x800B4340 + (uint)(iVar5 * 0x3d * 4));
            iVar5 = S32(0x800B4348 + (uint)(iVar5 * 0x3d * 4));
        }
        iVar5 = FUN_8001614c(S16(0x800B4342 + (uint)iVar3), S16(0x800B434A + (uint)iVar3),
                             iVar7 >> 0x10, iVar5 >> 0x10);
        uVar1 = U16(0x800B4350 + (uint)((param_1 * 0x7a) * 2));
        iVar7 = (iVar5 + (int)uVar1 * -0x20) * 0x10000;
        iVar5 = iVar7 >> 0x10;
        sVar2 = (short)(uVar1 - 0x20);
        if (-0x401 < iVar5)
        {
            if (iVar5 < 0x401)
            {
                sVar2 = (short)(uVar1 + (short)(iVar7 >> 0x15));
            }
            else
            {
                sVar2 = (short)(uVar1 + 0x20);
            }
        }
        W16(0x800B4350 + (uint)((param_1 * 0x7a) * 2), sVar2);
        iVar5 = S32(0x800941A0) + -0x180;
        W16(0x800B4350 + (uint)((param_1 * 0x7a) * 2),
            U16(0x800B4350 + (uint)((param_1 * 0x7a) * 2)) & 0x7FF);
        if (0x180 < iVar5)
        {
            iVar5 = 0x180;
        }
        iVar5 = S32(0x800B43F4 + (uint)iVar3) +
                ((iVar5 * 4 - S32(0x800B43F4 + (uint)iVar3)) >> 3);
        W32(0x800B43F4 + (uint)iVar3, (uint)iVar5);
        uVar6 = (uint)(iVar5 >> 5) & 0x7FFu;
        W32(0x800B43F0 + (uint)iVar3, uVar6);
        iVar5 = (int)((uint)U16(0x800802D0 + uVar6 * 2) << 0x10) >> 0x16;
        W32(0x800B43F0 + (uint)iVar3, (uint)iVar5);
        if (iVar5 < 0x31)
        {
            uVar4 = 0xFFFFFFD0u;
            if (-0x31 < iVar5)
            {
                goto LAB_8004d18c;
            }
        }
        else
        {
            uVar4 = 0x30;
        }
        W32(0x800B43F0 + (uint)iVar3, uVar4);
    LAB_8004d18c:
        sVar2 = S16(0x800B4350 + (uint)((param_1 * 0x7a) * 2));
        W32(0x800B4340 + (uint)((param_1 * 0x3d) * 4),
            S32(0x800B4340 + (uint)((param_1 * 0x3d) * 4)) +
            S32(0x800B43F0 + (uint)iVar3) *
            S16(0x800802D0 + (uint)((short)U16(0x800B4350 + (uint)((param_1 * 0x7a) * 2)) * 2)));
        iVar5 = S32(0x800941A0);
        W32(0x800B4348 + (uint)((param_1 * 0x3d) * 4),
            S32(0x800B4348 + (uint)((param_1 * 0x3d) * 4)) -
            S32(0x800B43F0 + (uint)iVar3) * S16(0x800806D0 + (uint)(sVar2 * 2)));
        return iVar5;
    }
}
