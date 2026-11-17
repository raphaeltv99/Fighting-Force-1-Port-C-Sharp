// PS1 0x8002F950  FUN_8002f950
// Traduzido de: referencia/GAME/8002F950_FUN_8002f950.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002F950)]
    public static void FUN_8002f950(uint param_1)   // param_1: undefined4*
    {
        // conferir-ignora: 1 2 3 4 5 6 8 (param_1[k] em undefined4* = +0x4/+0x8/+0xC/+0x10/+0x14/+0x18/+0x20)
        using var quadro = new Quadro(48);   // moldura original (addiu sp,sp,-48); sp+0x10..0x18 são argumentos de pilha do callee
        short sVar1;
        int uVar2;
        int iVar3;

        W32((uint)(param_1 + 4), S32((uint)(param_1 + 4)) - (((int)S16((uint)(param_1 + 0x18)) * (int)S16(0x800802D0 + (uint)(S16((uint)(param_1 + 0x10)) * 2))) >> 3));
        W32((uint)(param_1 + 0xC), (((int)S16((uint)(param_1 + 0x18)) * (int)S16(0x800806D0 + (uint)(S16((uint)(param_1 + 0x10)) * 2))) >> 3) + S32((uint)(param_1 + 0xC)));
        W16((uint)(param_1 + 0x12), S16((uint)(param_1 + 0x12)) + 0x1180);
        W16((uint)(param_1 + 0x14), S16((uint)(param_1 + 0x14)) + 0x1C80);
        sVar1 = S16((uint)(param_1 + 0x20));
        W16((uint)(param_1 + 0x20), (short)(sVar1 - 6));
        iVar3 = S32((uint)(param_1 + 8)) - (((int)((uint)(ushort)(sVar1 - 6) << 0x10)) >> 3);
        W32((uint)(param_1 + 8), iVar3);
        if (iVar3 < 1)
        {
            uVar2 = S16((uint)(param_1 + 0x1A)) + 1;
            W16((uint)(param_1 + 0x1A), uVar2);
            if ((uVar2 & 1) == 0)
            {
                FUN_80031b20(0x366, S32((uint)(param_1 + 4)), S32((uint)(param_1 + 8)), S32((uint)(param_1 + 0xC)),
                    0, 0, 0);
            }
        }
        else
        {
            W32(param_1, 0xFFFFFFFFu);
            FUN_80031c50(0x37F, U32((uint)(param_1 + 4)), 0, U32((uint)(param_1 + 0xC)));
        }
        return;
    }
}
