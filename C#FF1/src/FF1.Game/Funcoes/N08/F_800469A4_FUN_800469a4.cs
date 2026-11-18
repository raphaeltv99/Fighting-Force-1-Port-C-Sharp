// PS1 0x800469A4  FUN_800469a4
// Traduzido de: referencia/GAME/800469A4_FUN_800469a4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800469A4)]
    public static void FUN_800469a4(uint param_1)   // param_1: uint*
    {
        using var quadro = new Quadro(16);   // locais com endereço: local_40 +0x0, local_3c +0x4, local_38 +0x8, local_34 +0xC
        short sVar1;
        int iVar2;
        int iVar3;
        uint psVar4;   // short*

        psVar4 = 0x8009EC70u;
        iVar2 = 0;
        if (0 < S32(0x8009479C))
        {
            do
            {
                if (U32(psVar4 + 10 * 2) == param_1)
                {
                    break;
                }
                iVar2 = iVar2 + 1;
                psVar4 = psVar4 + 12 * 2;
            } while (iVar2 < S32(0x8009479C));
        }
        if ((iVar2 != S32(0x8009479C)) && (0 < S16(param_1 + 6 * 4)))
        {
            iVar3 = ((int)(S16((uint)(((int)param_1) + 6)))) - ((int)S16(psVar4));
            iVar2 = ((int)(S16((uint)(((int)param_1) + 0xE)))) - ((int)S16(psVar4 + 1 * 2));
            iVar2 = (int)(FUN_80012b5c((iVar3 * iVar3) + (iVar2 * iVar2)));
            iVar3 = (int)((uint)((((int)((short)(U16(0x800802D0 + (uint)(S16(param_1 + 8 * 4) * 2))))) * iVar2) * 2) + U32(param_1 + 1 * 4));
            iVar2 = (int)(U32(param_1 + 3 * 4) - (uint)((((int)((short)(U16(0x800806D0 + (uint)(S16(param_1 + 8 * 4) * 2))))) * iVar2) * 2));
            W32(quadro.Endereco + 0x4, U32(param_1 + 2 * 4));
            W32(quadro.Endereco + 0xC, 1u);
            W32(quadro.Endereco, iVar3);
            W32(quadro.Endereco + 0x8, iVar2);
            FUN_8001bfa0((int)S16(param_1 + 7 * 4), quadro.Endereco, (int)U32(param_1));
            iVar2 = (int)FUN_80019718(iVar3, iVar2);
            if ((iVar2 == 0) || ((uint)S32(0x80093D04) == psVar4))
            {
                W16(param_1 + 4 * 4, S16(param_1 + 4 * 4) + (S16((uint)(((int)param_1) + 0x16))));
                W32(param_1 + 1 * 4, (uint)(((int)((short)(U16(0x800802D0 + (uint)(S16(param_1 + 8 * 4) * 2))))) * ((int)S16(param_1 + 6 * 4))) + U32(param_1 + 1 * 4));
                W32(param_1 + 3 * 4, U32(param_1 + 3 * 4) - (uint)(((int)((short)(U16(0x800806D0 + (uint)(S16(param_1 + 8 * 4) * 2))))) * ((int)S16(param_1 + 6 * 4))));
                W16(param_1 + 6 * 4, S16(param_1 + 6 * 4) + -1);
                sVar1 = S16((uint)(((int)param_1) + 6));
                W16(psVar4 + 2 * 2, sVar1);
                W16(psVar4, sVar1);
                sVar1 = S16((uint)(((int)param_1) + 0xE));
                W16(psVar4 + 3 * 2, sVar1);
                W16(psVar4 + 1 * 2, sVar1);
                FUN_8003b77c((int)psVar4, (int)U32(param_1));
                W32(0x8009479C, S32(0x8009479C) + -1);
            }
            else
            {
                W16(param_1 + 6 * 4, (ushort)0);
            }
        }
        return;
    }
}
