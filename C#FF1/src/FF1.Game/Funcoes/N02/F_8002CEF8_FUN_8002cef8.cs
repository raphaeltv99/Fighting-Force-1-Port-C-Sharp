// PS1 0x8002CEF8  FUN_8002cef8
// Traduzido de: referencia/GAME/8002CEF8_FUN_8002cef8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002CEF8)]
    public static void FUN_8002cef8(int param_1)   // param_1: undefined4*
    {
        using var quadro = new Quadro(80);   // auStack_40 em sp+0x10, local_3c em sp+0x14 (a3 = sp+16)
        // conferir-ignora: 3 6 7 (param_1[3], param_1[6], param_1[7] = +0xC, +0x18, +0x1C)
        short sVar1;
        ushort uVar2;
        int iVar3;

        if (S16((uint)(param_1 + 0x1A)) == 0)
        {
            W16((uint)(param_1 + 0x1A), 1);
            uVar2 = (ushort)rand();
            W16((uint)(param_1 + 0x1E), (uVar2 & 0xFFF) + 0x87);
            uVar2 = (ushort)rand();
            W16((uint)(param_1 + 0x1C), (uVar2 & 0xFFF) + 0x87);
            W16((uint)(param_1 + 0x10), S16((uint)(param_1 + 0x10)) + -0x800);
            uVar2 = (ushort)rand();
            W16((uint)(param_1 + 0x10), S16((uint)(param_1 + 0x10)) + (uVar2 & 0xFFF));
            uVar2 = (ushort)rand();
            W16((uint)(param_1 + 0x20), (uVar2 & 0xF) + 0x20);
            uVar2 = (ushort)rand();
            W16((uint)(param_1 + 0x18), (uVar2 & 0x3F) + 0x40);
        }
        W32((uint)(param_1 + 4), (((int)S16((uint)(param_1 + 0x18)) * (int)S16(0x800802D0 + (uint)(U16((uint)(param_1 + 0x10)) >> 5) * 2)) >> 1) + S32((uint)(param_1 + 4)));
        W32((uint)(param_1 + 0xC), S32((uint)(param_1 + 0xC)) - (((int)S16((uint)(param_1 + 0x18)) * (int)S16(0x800806D0 + (uint)(U16((uint)(param_1 + 0x10)) >> 5) * 2)) >> 1));
        sVar1 = S16((uint)(param_1 + 0x18));
        W16((uint)(param_1 + 0x18), sVar1 - 2);
        if ((unchecked((sVar1 - 2) << 0x10)) < 0)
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
        FUN_800614f4(0x600000u, 0xFFA40000u, 0u, quadro.Endereco + 0x10);
        iVar3 = 0;
        if (0 < S32(quadro.Endereco + 0x14))
        {
            iVar3 = S32(quadro.Endereco + 0x14);
        }
        FUN_800614f4(0x600000u, 0x5C0000u, 0u, quadro.Endereco + 0x10);
        if (iVar3 < S32(quadro.Endereco + 0x14))
        {
            iVar3 = S32(quadro.Endereco + 0x14);
        }
        FUN_800614f4(0xFFA00000u, 0xFFA40000u, 0u, quadro.Endereco + 0x10);
        if (iVar3 < S32(quadro.Endereco + 0x14))
        {
            iVar3 = S32(quadro.Endereco + 0x14);
        }
        FUN_800614f4(0xFFA00000u, 0x5C0000u, 0u, quadro.Endereco + 0x10);
        if (iVar3 < S32(quadro.Endereco + 0x14))
        {
            iVar3 = S32(quadro.Endereco + 0x14);
        }
        FUN_80010028();
        if (-iVar3 <= S32((uint)(param_1 + 8)))
        {
            W32((uint)(param_1 + 8), (uint)(-iVar3));
            if (S16((uint)(param_1 + 0x1C)) != 0)
            {
                W16((uint)(param_1 + 0x16), 0xFFFF);
            }
            W16((uint)(param_1 + 0x20), 0);
            W16((uint)(param_1 + 0x1E), 0);
            W16((uint)(param_1 + 0x1C), 0);
            W16((uint)(param_1 + 0x12), S16((uint)(param_1 + 0x12)) + (((short)(0x4000 - S16((uint)(param_1 + 0x12)))) >> 1));
            W16((uint)(param_1 + 0x14), S16((uint)(param_1 + 0x14)) + ((-((int)S16((uint)(param_1 + 0x14))) >> 1)));
            W16((uint)(param_1 + 0x20), (-((int)S16((uint)(param_1 + 0x20))) >> 1));
        }
        W16((uint)(param_1 + 0x14), S16((uint)(param_1 + 0x14)) + S16((uint)(param_1 + 0x1E)));
        W16((uint)(param_1 + 0x12), S16((uint)(param_1 + 0x12)) + S16((uint)(param_1 + 0x1C)));
        if (S16((uint)(param_1 + 0x16)) < 0)
        {
            iVar3 = S16((uint)(param_1 + 0x16)) - 1;
            W16((uint)(param_1 + 0x16), iVar3);
            if ((iVar3 * 0x10000 >> 0x10) < -0x3C)
            {
                W32((uint)param_1, 0xFFFFFFFFu);
            }
        }
        return;
    }
}
