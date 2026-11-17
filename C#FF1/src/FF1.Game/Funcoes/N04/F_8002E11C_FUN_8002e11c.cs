// PS1 0x8002E11C  FUN_8002e11c
// Traduzido de: referencia/GAME/8002E11C_FUN_8002e11c.c
// Projetil que voa na direcao das tabelas 0x800802D0/0x800806D0 com a forca em +0x18 (decrementa ate 0),
// desce em +0x20 (0x10 por quadro nos estados 0x200/0x201, senao 5) e, ao bater (altura +0x8 > 0), zera
// a altura, inverte a velocidade vertical e toca o som 0x1D com volume 0xFF - contador>>10. Estado 0x201
// toca ainda rand()%3+0x77 e liga o contador -1 em +0x16; o estouro (< -0x3C) marca estado -1.
// Offsets de palavra do C em "N * 4": [1]=+4, [2]=+8, [3]=+0xC, [4]=+0x10, [6]=+0x18, [8]=+0x20.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002E11C)]
    public static void FUN_8002e11c(int param_1)
    {
        int idx = (int)(U16((uint)(param_1 + 0x10)) >> 5) * 2;
        int forca = S16((uint)(param_1 + 0x18));
        W32((uint)(param_1 + 4), unchecked((uint)(
            ((forca * (int)S16(0x800802D0u + (uint)idx)) >> 1) + S32((uint)(param_1 + 4)))));
        W32((uint)(param_1 + 0xC), unchecked(U32((uint)(param_1 + 0xC)) -
            (uint)((forca * (int)S16(0x800806D0u + (uint)idx)) >> 1)));
        ushort uVar1 = unchecked((ushort)(forca - 1));
        W16((uint)(param_1 + 0x18), uVar1);
        if ((int)((uint)uVar1 << 0x10) < 0)
        {
            W16((uint)(param_1 + 0x18), 0);
        }
        short sVar2;
        if (unchecked((uint)(S32((uint)param_1) - 0x200)) < 2u)
        {
            sVar2 = unchecked((short)(S16((uint)(param_1 + 0x20)) + -0x10));
        }
        else
        {
            sVar2 = unchecked((short)(S16((uint)(param_1 + 0x20)) + -5));
        }
        W16((uint)(param_1 + 0x20), sVar2);
        int iVar3 = unchecked(S32((uint)(param_1 + 8)) + (int)sVar2 * -0x8000);
        W32((uint)(param_1 + 8), (uint)iVar3);
        if (0 < iVar3)
        {
            W32((uint)(param_1 + 8), 0);
            iVar3 = -S16((uint)(param_1 + 0x20)) >> 1;
            W16((uint)(param_1 + 0x20), (short)iVar3);
            if (0x10 < iVar3)
            {
                uVar1 = unchecked((ushort)(S16((uint)(param_1 + 0x1E)) + 1));
                W16((uint)(param_1 + 0x1E), uVar1);
                iVar3 = 0xFF - ((int)((uint)uVar1 << 0x10) >> 10);
                if (iVar3 < 0)
                {
                    iVar3 = 0;
                }
                int iVar5 = S32((uint)param_1);
                if (iVar5 == 0x241)
                {
                    FUN_80056670(0x1D, iVar3, 0x1C00);
                }
                if (iVar5 == 0x202)
                {
                    FUN_80056670(0x1D, iVar3, 0x1800);
                }
                if (iVar5 == 0x242)
                {
                    FUN_80056670(0x1D, iVar3, 0x1600);
                }
                if (unchecked((uint)(iVar5 - 0x200)) < 2u)
                {
                    int iVar4 = (int)rand();
                    FUN_80056670(iVar4 % 3 + 0x77, iVar3, 0x1800);
                    if (iVar5 == 0x201)
                    {
                        if (S16((uint)(param_1 + 0x16)) == 0)
                        {
                            W16((uint)(param_1 + 0x16), 0xFFFF);
                        }
                    }
                }
            }
        }
        // code_r0x8002e338
        int iv = S16((uint)(param_1 + 0x16));
        if (iv < 0)
        {
            W16((uint)(param_1 + 0x16), unchecked((short)(iv + -1)));
            if ((iv + -1) * 0x10000 >> 0x10 < -0x3C)
            {
                W32((uint)param_1, uint.MaxValue);
            }
        }
    }
}
