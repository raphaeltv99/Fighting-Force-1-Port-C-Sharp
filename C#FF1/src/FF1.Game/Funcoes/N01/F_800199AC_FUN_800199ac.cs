// PS1 0x800199AC  FUN_800199ac
// Traduzido de: referencia/GAME/800199AC_FUN_800199ac.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800199AC)]
    public static int FUN_800199ac(int param_1, int param_2)
    {
        int uVar2;   // em C e ushort; aqui fica int porque so serve de indice nas tabelas
        int iVar3;
        int iVar4;
        uint psVar5;   // short*
        int iVar6;
        uint psVar7;   // short*

        psVar7 = 0x8009EC70u;
        iVar6 = 0;
        param_1 = param_1 >> 0x10;
        param_2 = param_2 >> 0x10;
        if (0 < S32(0x8009479C))
        {
            psVar5 = 0x8009EC76u;
            do
            {
                if (1 < S16(psVar5 + 3 * 2))
                {
                    // O C salta de tres ramos para LAB_80019b5c (so o rodape); aqui cada ramo
                    // calcula "dentro" e o teste do retorno fica num unico ponto.
                    bool dentro = false;
                    if (S16(psVar5 + 2 * 2) == 0)
                    {
                        bool fora = ((param_1 <= S16(psVar7)) || (S16(psVar5 - 1 * 2) <= param_1)) || (param_2 <= S16(psVar5 - 2 * 2));
                        dentro = (!fora) && (param_2 < S16(psVar5));
                    }
                    else if (S16(psVar5 + 2 * 2) == 1)
                    {
                        iVar3 = S32(psVar5 + 7 * 2);
                        uVar2 = U16((uint)(iVar3 + 0x10)) >> 5;
                        iVar4 = param_1 - (S16((uint)(iVar3 + 6)));
                        iVar3 = param_2 - (S16((uint)(iVar3 + 0xE)));
                        W32(0x80094290, ((iVar4 * S16(0x800806D0 + (uint)(uVar2 * 2))) + (iVar3 * S16(0x800802D0 + (uint)(uVar2 * 2)))) >> 0xF);
                        W32(0x80094294, ((iVar3 * S16(0x800806D0 + (uint)(uVar2 * 2))) - (iVar4 * S16(0x800802D0 + (uint)(uVar2 * 2)))) >> 0xF);
                        bool fora = ((S32(0x80094290) <= (-((int)S16(psVar7)))) || (S16(psVar7) <= S32(0x80094290))) ||
                                    (S32(0x80094294) <= (-((int)S16(psVar5 - 2 * 2))));
                        dentro = (!fora) && (S32(0x80094294) < S16(psVar5 - 2 * 2));
                    }
                    else
                    {
                        iVar3 = FUN_800163f4(param_1, param_2, (int)S16(psVar5 - 1 * 2), (int)S16(psVar5));
                        dentro = iVar3 < S16(psVar7);
                    }
                    if (dentro)
                    {
                        return iVar6;
                    }
                }
                iVar6 = iVar6 + 1;
                psVar5 = psVar5 + 12 * 2;
                psVar7 = psVar7 + 12 * 2;
            } while (iVar6 < S32(0x8009479C));
        }
        return -1;
    }
}
