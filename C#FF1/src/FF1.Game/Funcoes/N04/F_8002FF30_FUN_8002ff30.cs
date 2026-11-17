// PS1 0x8002FF30  FUN_8002ff30
// Traduzido de: referencia/GAME/8002FF30_FUN_8002ff30.c
// Voo do projetil: testa colisao (FUN_800199ac) em quatro passos de +0x18*tabela/2; ao acertar toca 0x13,
// desenha 0x37E e chama FUN_8001f004(iVar4,param_1), encerrando (estado -1). Sem alvo, desce +0x8 em
// (ushort)(+0x8 - 2)>>1, gira +0x12 por +0x1A/2 e encerra se +0x8 passar de zero.
// Offsets de palavra do C: [1]=+4, [2]=+8, [3]=+0xC, [4]=+0x10 (ushort), [6]=+0x18, [8]=+0x20.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002FF30)]
    public static void FUN_8002ff30(int param_1)
    {
        short sVar3 = S16((uint)(param_1 + 0x18));
        uint idx = unchecked((uint)((U16((uint)(param_1 + 0x10)) >> 5) * 2));
        short sVar1 = S16(0x800802D0u + idx);
        short sVar2 = S16(0x800806D0u + idx);
        int iVar6 = S32((uint)(param_1 + 4));
        int iVar5 = S32((uint)(param_1 + 0xC));
        int iVar7 = 0;
        do
        {
            int iVar4 = FUN_800199ac(iVar6, iVar5);
            if (-1 < iVar4)
            {
                FUN_80056670(0x13, 0xC0, 0x1800);
                FUN_80031c50(0x37E, U32((uint)(param_1 + 4)), U32((uint)(param_1 + 8)), U32((uint)(param_1 + 0xC)));
                FUN_8001f004(iVar4, (uint)param_1);
                W32((uint)param_1, uint.MaxValue);
                return;
            }
            iVar6 = unchecked(iVar6 + ((int)sVar3 * (int)sVar1 >> 1));
            iVar5 = unchecked(iVar5 - ((int)sVar3 * (int)sVar2 >> 1));
            W32((uint)(param_1 + 4), (uint)iVar6);
            iVar7 = iVar7 + 1;
            W32((uint)(param_1 + 0xC), (uint)iVar5);
        } while (iVar7 < 4);

        short sVar1b = S16((uint)(param_1 + 0x20));
        ushort novaAltura = unchecked((ushort)(sVar1b - 2));
        W16((uint)(param_1 + 0x20), novaAltura);
        W32((uint)(param_1 + 8), unchecked(U32((uint)(param_1 + 8)) -
                                            (uint)((int)((uint)novaAltura << 0x10) >> 1)));
        W16((uint)(param_1 + 0x12), unchecked((short)(S16((uint)(param_1 + 0x12)) +
                                                      (S16((uint)(param_1 + 0x1A)) >> 1))));
        if (0 < S32((uint)(param_1 + 8)))
        {
            W32((uint)param_1, uint.MaxValue);
        }
    }
}
