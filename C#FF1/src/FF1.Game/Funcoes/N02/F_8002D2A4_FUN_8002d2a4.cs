// PS1 0x8002D2A4  FUN_8002d2a4
// Traduzido de: referencia/GAME/8002D2A4_FUN_8002d2a4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002D2A4)]
    public static void FUN_8002d2a4(int param_1)   // param_1: int*
    {
        using var quadro = new Quadro(72);   // auStack_38 em sp+0x10, local_34 em sp+0x14 (a3 = sp+16)
        // conferir-ignora: 3 5 6 7 8 (param_1[3]/[5]/[6]/[7]/[8] = +0xC/+0x14/+0x18/+0x1C/+0x20)
        ushort uVar1;
        uint uVar2;
        int iVar3;
        int iVar4;
        int iVar5;

        if (S16((uint)(param_1 + 0x1A)) == 0)
        {
            W16((uint)(param_1 + 0x1A), 1);
            uVar1 = (ushort)rand();
            W16((uint)(param_1 + 0x16), (uVar1 & 0xFFF) + 0x87);
            uVar1 = (ushort)rand();
            W16((uint)(param_1 + 0x1C), (uVar1 & 0xFFF) + 0x87);
            W16((uint)(param_1 + 0x10), (short)S32((uint)(param_1 + 0x10)) + -0x800);
            uVar1 = (ushort)rand();
            W16((uint)(param_1 + 0x10), (short)S32((uint)(param_1 + 0x10)) + (uVar1 & 0xFFF));
            uVar1 = (ushort)rand();
            W16((uint)(param_1 + 0x20), (uVar1 & 0xF) + 0x20);
            uVar1 = (ushort)rand();
            W16((uint)(param_1 + 0x18), (uVar1 & 0x3F) + 0x40);
        }
        uVar2 = (uint)((((int)(U16((uint)(param_1 + 0x10)) << 0x10) >> 0x15) + 0x200) & 0x7FF);
        if (S32((uint)(param_1 + 4)) < 0)
        {
            uVar2 = uVar2 ^ 0x400;
        }
        W32((uint)(param_1 + 4), (((int)S16((uint)(param_1 + 0x18)) * (int)S16(0x800802D0 + uVar2 * 2)) >> 1) + S32((uint)(param_1 + 4)));
        W32((uint)(param_1 + 0xC), S32((uint)(param_1 + 0xC)) - (((int)S16((uint)(param_1 + 0x18)) * (int)S16(0x800806D0 + uVar2 * 2)) >> 1));
        uVar1 = (ushort)(S16((uint)(param_1 + 0x18)) - 2);
        W16((uint)(param_1 + 0x18), uVar1);
        if (unchecked((int)((uint)uVar1 << 0x10)) < 0)
        {
            W16((uint)(param_1 + 0x18), 0);
        }
        W32((uint)(param_1 + 8), S32((uint)(param_1 + 8)) + S16((uint)(param_1 + 0x20)) * -0x8000);
        W16((uint)(param_1 + 0x20), S16((uint)(param_1 + 0x20)) + -8);
        FUN_80010040();
        FUN_80011d20();
        FUN_800101cc(0x8000);
        FUN_8001033c((int)S16((uint)(param_1 + 0x10)));
        FUN_800101cc((int)S16((uint)(param_1 + 0x12)));
        FUN_800104a0((int)S16((uint)(param_1 + 0x14)));
        iVar5 = 0x600000;
        if (S32((uint)param_1) < 0x15E)
        {
            iVar4 = 0x5C0000;
        }
        else
        {
            iVar5 = 0x800000;
            iVar4 = 0x500000;
        }
        FUN_800614f4(0u, (uint)(-iVar4), (uint)iVar5, quadro.Endereco + 0x10);
        iVar3 = 0;
        if (0 < S32(quadro.Endereco + 0x14))
        {
            iVar3 = S32(quadro.Endereco + 0x14);
        }
        FUN_800614f4(0u, (uint)iVar4, (uint)iVar5, quadro.Endereco + 0x10);
        if (iVar3 < S32(quadro.Endereco + 0x14))
        {
            iVar3 = S32(quadro.Endereco + 0x14);
        }
        FUN_800614f4(0u, (uint)(-iVar4), (uint)(-iVar5), quadro.Endereco + 0x10);
        if (iVar3 < S32(quadro.Endereco + 0x14))
        {
            iVar3 = S32(quadro.Endereco + 0x14);
        }
        FUN_800614f4(0u, (uint)iVar4, (uint)(-iVar5), quadro.Endereco + 0x10);
        if (iVar3 < S32(quadro.Endereco + 0x14))
        {
            iVar3 = S32(quadro.Endereco + 0x14);
        }
        FUN_80010028();
        if (-iVar3 <= S32((uint)(param_1 + 8)))
        {
            W32((uint)(param_1 + 8), (uint)(-iVar3));
            W16((uint)(param_1 + 0x20), 0);
            W16((uint)(param_1 + 0x16), 0);
            W16((uint)(param_1 + 0x1C), 0);
            W16((uint)(param_1 + 0x14), U16((uint)(param_1 + 0x14)) + (((short)(0x4000 - U16((uint)(param_1 + 0x14)))) >> 1));
            W16((uint)(param_1 + 0x12), S16((uint)(param_1 + 0x12)) + ((-((int)S16((uint)(param_1 + 0x12))) >> 1)));
            W16((uint)(param_1 + 0x20), (-((int)S16((uint)(param_1 + 0x20))) >> 1));
        }
        W16((uint)(param_1 + 0x14), S16((uint)(param_1 + 0x14)) + S16((uint)(param_1 + 0x16)));
        W16((uint)(param_1 + 0x12), S16((uint)(param_1 + 0x12)) + S16((uint)(param_1 + 0x1C)));
        return;
    }
}
