// PS1 0x8003F81C  FUN_8003f81c
// Traduzido de: referencia/GAME/8003F81C_FUN_8003f81c.c
// Revisado conforme docs/05_TRADUTOR.md.
// Acesso parcial do Ghidra (DAT_80091a3c._2_2_ e DAT_80091a40._2_2_) virou leitura
// de S16 nos endereços reais 0x80091A3E e 0x80091A42, conforme `lh a2, 0x45b2(gp)`
// e `lh a3, 0x45b6(gp)` antes do jal FUN_8001614c.
// O rótulo LAB_8003f8ec (0x8003F8EC) só salta para fora dos blocos, permitido no C#.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003F81C)]
    public static void FUN_8003f81c(int param_1)
    {
        short sVar1;
        ushort uVar2;
        short sVar3;
        int iVar4;
        int iVar5;

        if (S32(0x80091A18) != 0)
        {
            if (((S32(0x80091A18) & 1) == 0) && ((S32(0x80091A18) & 6) != 6))
            {
                if ((S32(0x80091A18) & 2) == 0)
                {
                    if ((S32(0x80091A18) & 4) == 0)
                    {
                        goto LAB_8003f8ec;
                    }
                    iVar5 = S32((uint)(param_1 + 0xC));
                    W32(0x80091A3C, S32((uint)(param_1 + 4)) + S32(0x80091A2C));
                    iVar4 = S32(0x80091A30);
                }
                else
                {
                    iVar5 = S32((uint)(param_1 + 0xC));
                    W32(0x80091A3C, S32((uint)(param_1 + 4)) + S32(0x80091A34));
                    iVar4 = S32(0x80091A38);
                }
                W32(0x80091A40, iVar5 + iVar4);
            }
            else if ((S16((uint)(param_1 + 0x1E)) == 1) && ((U16((uint)(param_1 + 0x16)) & 1) != 0))
            {
                W16((uint)(param_1 + 0x18), (ushort)0);
            }
            else
            {
                uVar2 = (ushort)(U16((uint)(param_1 + 0x1E)) ^ 1);
                W16((uint)(param_1 + 0x1E), uVar2);
                if (uVar2 == 1)
                {
                    W16((uint)(param_1 + 0x16), (ushort)0x23);
                }
            }
        }
    LAB_8003f8ec:
        iVar4 = FUN_8001614c((int)S16((uint)(param_1 + 6)), (int)S16((uint)(param_1 + 0xE)), (int)S16(0x80091A3E), (int)S16(0x80091A42));
        iVar4 = iVar4 - (int)U16((uint)(param_1 + 0x10));
        W16(0x80091A44, (short)iVar4);
        iVar4 = (iVar4 * 0x10000) >> 0x10;
        if (iVar4 < 0)
        {
            iVar4 = -iVar4;
        }
        if (((0x400 < iVar4) && (S32(0x800941A0) < 0x12C)) && (S16((uint)(param_1 + 0x1E)) == 0))
        {
            W16((uint)(param_1 + 0x16), (ushort)0x19);
            W16((uint)(param_1 + 0x1E), (ushort)1);
            W16((uint)(param_1 + 0x18), (ushort)0x1E);
        }
        if (S32(0x80091A18) == 0)
        {
            sVar1 = S16((uint)(param_1 + 0x10));
            sVar3 = (short)(S16(0x80091A44) >> 6);
        }
        else
        {
            sVar1 = S16((uint)(param_1 + 0x10));
            sVar3 = (short)(S16(0x80091A44) >> 4);
        }
        W16((uint)(param_1 + 0x10), sVar1 + sVar3);
        return;
    }
}
