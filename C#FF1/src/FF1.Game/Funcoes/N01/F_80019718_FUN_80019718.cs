// PS1 0x80019718  FUN_80019718
// Traduzido de: referencia/GAME/80019718_FUN_80019718.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80019718)]
    public static uint FUN_80019718(int param_1, int param_2)
    {
        // Em C uVar2 e ushort; aqui fica int porque so serve de indice nas tabelas.
        int uVar2;
        short sVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        uint psVar7;   // short*
        int iVar8;
        uint psVar9;   // short*

        psVar9 = 0x8009EC70u;
        param_1 = param_1 >> 0x10;
        param_2 = param_2 >> 0x10;
        if (0 < S32(0x8009479C))
        {
            psVar7 = 0x8009EC76u;
            iVar8 = S32(0x8009479C);
            do
            {
                if (1 < S16(psVar7 + 3 * 2))
                {
                    // O C salta de dois ramos para LAB_80019950; os dois ramos só calculam bVar1,
                    // então aqui o resultado vai para "dentro" e o teste fica num único ponto.
                    bool dentro = false;
                    if (S16(psVar7 + 2 * 2) == 0)
                    {
                        if (((S16(psVar9) < param_1) && (param_1 < S16(psVar7 - 1 * 2))) && (S16(psVar7 - 2 * 2) < param_2))
                        {
                            dentro = param_2 < S16(psVar7);
                        }
                    }
                    else
                    {
                        if (S16(psVar7 + 2 * 2) != 1)
                        {
                            iVar4 = FUN_800163f4(param_1, param_2, (int)S16(psVar7 - 1 * 2), (int)S16(psVar7));
                            dentro = iVar4 < S16(psVar9);
                        }
                        else
                        {
                            iVar4 = S32(psVar7 + 7 * 2);
                            uVar2 = U16((uint)(iVar4 + 0x10)) >> 5;
                            iVar6 = param_1 - (S16((uint)(iVar4 + 6)));
                            iVar4 = param_2 - (S16((uint)(iVar4 + 0xE)));
                            iVar5 = ((iVar6 * S16(0x800806D0 + (uint)(uVar2 * 2))) + (iVar4 * S16(0x800802D0 + (uint)(uVar2 * 2)))) >> 0xF;
                            iVar4 = ((iVar4 * S16(0x800806D0 + (uint)(uVar2 * 2))) - (iVar6 * S16(0x800802D0 + (uint)(uVar2 * 2)))) >> 0xF;
                            if (((((-((int)S16(psVar9))) < iVar5) && (iVar5 < S16(psVar9))) && ((-((int)S16(psVar7 - 2 * 2))) < iVar4)) && (iVar4 < S16(psVar7 - 2 * 2)))
                            {
                                // sVar3 e short no C: a atribuicao de um int a short trunca; o cast
                                // explicito e o mesmo truncamento (a funcao portada devolve uint).
                                sVar3 = (short)FUN_8001627c(iVar5, iVar4, 0, 0);
                                iVar8 = (int)sVar3;
                                sVar3 = (short)(FUN_8001627c(0, 0, (int)S16(psVar9), -((int)S16(psVar7 - 2 * 2))));
                                iVar4 = (int)sVar3;
                                if ((iVar8 < iVar4) || ((0x800 - iVar4) < iVar8))
                                {
                                    W32(0x80093D04, psVar9);
                                    W32(0x8009411C, 0u);
                                    return 1u;
                                }
                                if (iVar8 < (0x400 - iVar4))
                                {
                                    W32(0x80093D04, psVar9);
                                    W32(0x8009411C, 1u);
                                    return 1u;
                                }
                                if (iVar8 < (iVar4 + 0x400))
                                {
                                    W32(0x80093D04, psVar9);
                                    W32(0x8009411C, 2u);
                                    return 1u;
                                }
                                W32(0x80093D04, psVar9);
                                W32(0x8009411C, 3u);
                                return 1u;
                            }
                        }
                    }
                    if (dentro)
                    {
                        W32(0x80093D04, psVar9);
                        return 1u;
                    }
                }
                iVar8 = iVar8 + -1;
                psVar7 = psVar7 + 12 * 2;
                psVar9 = psVar9 + 12 * 2;
            } while (0 < iVar8);
        }
        return 0u;
    }
}
