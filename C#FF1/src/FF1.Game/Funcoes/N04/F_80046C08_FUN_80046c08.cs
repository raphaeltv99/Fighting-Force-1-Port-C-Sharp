// PS1 0x80046C08  FUN_80046c08
// Traduzido de: referencia/GAME/80046C08_FUN_80046c08.c
// Rascunho revisado conforme docs/05_TRADUTOR.md.
// Indices int* do C: param_1[1]=4, [2]=8, [3]=0xC, [4]=0x10, [6]=0x18, [8]=0x20;
// os campos 0x1A, 0x1E e 0x22 sao ushort.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80046C08)]
    public static void FUN_80046c08(int param_1)   // param_1: int*
    {
        ushort uVar1;
        int iVar2;
        int iVar3;
        int iVar4;

        if (S16((uint)(param_1 + 0x18)) < 1)
        {
            if (S16((uint)(param_1 + 0x1A)) != 0)
            {
                iVar2 = S32((uint)param_1);
                iVar4 = 0x37;
                if (iVar2 == 0x1D9)
                {
                    iVar4 = 0x1DF;
                }
                else if ((iVar2 == 0x1DA) || (iVar2 == 0x1DB))
                {
                    iVar4 = 0x1E1;
                }
                if (iVar4 != 0x37)
                {
                    FUN_800167c4(iVar4, S32((uint)(param_1 + 4)), 0, S32((uint)(param_1 + 0xC)), (ushort)S16((uint)(param_1 + 0x10)));
                }
                W32((uint)param_1, 0x37u);
            }
        }
        else
        {
            uVar1 = U16((uint)(param_1 + 0x10));
            if (((U16((uint)(param_1 + 0x22)) & 1) != 0) &&
                (FUN_80019718(S32((uint)(param_1 + 4)), S32((uint)(param_1 + 0xC))) == 0))
            {
                W16((uint)(param_1 + 0x22), S16((uint)(param_1 + 0x22)) + -1);
            }
            iVar4 = (int)S16(0x800802D0 + (uint)(uVar1 >> 5) * 2) * (int)S16((uint)(param_1 + 0x18)) * 2 + S32((uint)(param_1 + 4));
            iVar2 = S32((uint)(param_1 + 0xC)) + (int)S16(0x800806D0 + (uint)(uVar1 >> 5) * 2) * (int)S16((uint)(param_1 + 0x18)) * -2;
            if ((S16((uint)(param_1 + 0x22)) != 0) || (FUN_80019718(iVar4, iVar2) == 0))
            {
                W32((uint)(param_1 + 4), (uint)iVar4);
                W32((uint)(param_1 + 0xC), (uint)iVar2);
            }
            W32((uint)(param_1 + 8), S16((uint)(param_1 + 0x20)) * 0x10000 + S32((uint)(param_1 + 8)));
            W16((uint)(param_1 + 0x20), S16((uint)(param_1 + 0x20)) + 1);
            if (0 < S32((uint)(param_1 + 8)))
            {
                if (S16((uint)(param_1 + 0x1E)) == 0)
                {
                    // MIPS 0x80046D28: srav a1 = 0xff >> (short +0x1E)
                    FUN_80056670(0xDE, 0xFF >> (S16((uint)(param_1 + 0x1E)) & 0x1F), 0x1800);
                }
                W16((uint)(param_1 + 0x1E), S16((uint)(param_1 + 0x1E)) + 1);
                W32((uint)(param_1 + 8), 0u);
                W16((uint)(param_1 + 0x20), (ushort)(-(S16((uint)(param_1 + 0x20)) >> 1)));
                W16((uint)(param_1 + 0x18), (ushort)(S16((uint)(param_1 + 0x18)) >> 2));
            }
        }
        return;
    }
}
