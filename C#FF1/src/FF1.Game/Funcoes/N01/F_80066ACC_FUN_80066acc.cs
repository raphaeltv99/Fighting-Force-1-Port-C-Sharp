// PS1 0x80066ACC  FUN_80066acc
// Traduzido de: referencia/GAME/80066ACC_FUN_80066acc.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Busca o encaixe do sprite (iVar8 x iVar9 celulas) na grade 0x100x0x40 de 0x80094208
// (ushort por linha, 0x100 = linha cheia) e no bitmap 0x00E1140; grava a posicao em
// 0x800947CC/0x800947CE e o retangulo (x<<2, y<<3, w<<2, h<<3) em param_4 (ushort[4]).
// 0x80094208 lido/escrito com lhu/shu; 0x800947CC/CE com sh. Se nao houver espaco,
// chama FUN_80061120 em laco sem retorno (estado de erro do jogo).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80066ACC)]
    public static void FUN_80066acc(int param_1, int param_2, uint param_3, uint param_4)   // param_4: ushort*
    {
        int iVar1;
        int iVar2;
        ushort uVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;

        iVar1 = 0x10 << (int)(param_3 & 0x1Fu);
        if (param_3 == 0u)
        {
            param_1 = param_1 >> 1;
        }
        if (param_3 == 2u)
        {
            param_1 = param_1 << 1;
        }
        iVar8 = (param_1 + 7) >> 3;
        iVar9 = (param_2 + 7) >> 3;
        if (0x20 < iVar8)
        {
            iVar8 = 0x20;
        }
        iVar7 = 0;
        if (0x20 < iVar9)
        {
            iVar9 = 0x20;
        }
        do
        {
            iVar6 = iVar7;
            if (iVar7 < (iVar7 - (iVar9 + -0x21)))
            {
                do
                {
                    if ((U16(0x80094208 + (uint)(iVar6 * 2))) != 0x100)
                    {
                        iVar4 = 0;
                        iVar2 = iVar1;
                        do
                        {
                            iVar5 = iVar4;
                            if (iVar4 < (iVar2 - (iVar8 + -1)))
                            {
                                do
                                {
                                    iVar2 = (int)FUN_80066e4c(iVar5, iVar6, iVar8, iVar9);
                                    if (iVar2 != 0)
                                    {
                                        if (iVar6 < (iVar6 + iVar9))
                                        {
                                            iVar1 = iVar6;
                                            do
                                            {
                                                memset((uint)(((iVar1 * 0x100) + iVar5) + 0xE1140), 1, iVar8);
                                                W16(0x80094208 + (uint)(iVar1 * 2), (U16(0x80094208 + (uint)(iVar1 * 2))) + ((short)iVar8));
                                                iVar1 = iVar1 + 1;
                                            } while (iVar1 < (iVar6 + iVar9));
                                        }
                                        W16(0x800947CC, (ushort)(iVar5 << 3));
                                        uVar3 = (ushort)(iVar6 << 3);
                                        W16(0x800947CE, uVar3);
                                        W16(param_4, (short)(iVar5 << 2));
                                        W16(param_4 + 1 * 2, uVar3);
                                        W16(param_4 + 2 * 2, (short)(iVar8 << 2));
                                        W16(param_4 + 3 * 2, (short)(iVar9 << 3));
                                        return;
                                    }
                                    iVar5 = iVar5 + 1;
                                } while (iVar5 < ((iVar4 + iVar1) - (iVar8 + -1)));
                            }
                            iVar4 = iVar4 + iVar1;
                            iVar2 = iVar4 + iVar1;
                        } while (iVar4 < 0x100);
                    }
                    iVar6 = iVar6 + 1;
                } while (iVar6 < (iVar7 - (iVar9 + -0x21)));
            }
            iVar7 = iVar7 + 0x20;
        } while (iVar7 < 0x40);
        do
        {
            FUN_80061120();
        } while (true);
    }
}
