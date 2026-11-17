// PS1 0x8002F700  FUN_8002f700
// Traduzido de: referencia/GAME/8002F700_FUN_8002f700.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002F700)]
    public static void FUN_8002f700(uint param_1)   // param_1: undefined4*
    {
        // conferir-ignora: 1 2 3 4 5 6 8 (param_1[k] em undefined4* = +0x4/+0x8/+0xC/+0x10/+0x14/+0x18/+0x20)
        using var quadro = new Quadro(32);   // moldura original (addiu sp,sp,-32)
        short sVar1;
        int uVar2;
        int iVar3;
        uint uVar4;
        uint uVar5;
        uint uVar6;

        W32((uint)(param_1 + 4), S32((uint)(param_1 + 4)) - (((int)S16((uint)(param_1 + 0x18)) * (int)S16(0x800802D0 + (uint)(S16((uint)(param_1 + 0x10)) * 2))) >> 1));
        W32((uint)(param_1 + 0xC), (((int)S16((uint)(param_1 + 0x18)) * (int)S16(0x800806D0 + (uint)(S16((uint)(param_1 + 0x10)) * 2))) >> 1) + S32((uint)(param_1 + 0xC)));
        W16((uint)(param_1 + 0x12), S16((uint)(param_1 + 0x12)) + 0x1180);
        W16((uint)(param_1 + 0x14), S16((uint)(param_1 + 0x14)) + 0x1C80);
        sVar1 = S16((uint)(param_1 + 0x20));
        W16((uint)(param_1 + 0x20), (short)(sVar1 - 3));
        iVar3 = S32((uint)(param_1 + 8)) - (((int)((uint)(ushort)(sVar1 - 3) << 0x10)) >> 2);
        W32((uint)(param_1 + 8), iVar3);
        if (iVar3 < 1)
        {
            uVar2 = S16((uint)(param_1 + 0x1A)) + 1;
            W16((uint)(param_1 + 0x1A), uVar2);
            uVar4 = 0x25Du;
            if ((uVar2 & 1) != 0)
            {
                return;
            }
            uVar5 = U32((uint)(param_1 + 4));
            uVar6 = U32((uint)(param_1 + 8));
        }
        else
        {
            W32(param_1, 0xFFFFFFFFu);
            uVar4 = 0x37Eu;
            uVar5 = U32((uint)(param_1 + 4));
            uVar6 = 0;
        }
        FUN_80031c50(uVar4, uVar5, uVar6, U32((uint)(param_1 + 0xC)));
        return;
    }
}
