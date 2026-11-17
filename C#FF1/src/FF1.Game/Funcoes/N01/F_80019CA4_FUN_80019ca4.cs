// PS1 0x80019CA4  FUN_80019ca4
// Traduzido de: referencia/GAME/80019CA4_FUN_80019ca4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80019CA4)]
    public static void FUN_80019ca4(int param_1)
    {
        short sVar1;
        short sVar2;
        int uVar4;   // em C e ushort; aqui fica int porque so serve de indice nas tabelas
        int iVar5;
        int iVar6;
        uint pcVar7;   // code*
        uint psVar8;   // short*
        uint psVar9;   // short*
        int iVar10;
        int iVar11;
        int iVar12;

        psVar9 = 0x8009EC70u;
        iVar11 = (int)(S16((uint)(((unchecked((int)0x800B4340u)) + (param_1 * 0xF4)) + 2)));
        iVar10 = (int)(S16((uint)(((unchecked((int)0x800B4348u)) + (param_1 * 0xF4)) + 2)));
        psVar8 = 0x8009EC76u;
        iVar12 = S32(0x8009479C);
        do
        {
            if (iVar12 < 1)
            {
                return;
            }
            // O C salta do tipo 2 e do fim do tipo 1 para LAB_80019ea4 (dentro do ramo do
            // tipo 1); aqui cada ramo deixa o bVar3 do C em "dentro" e a segunda chamada por
            // ponteiro fica num unico ponto, depois do despacho.
            bool dentro = false;
            sVar1 = S16(psVar8 + 1 * 2);
            pcVar7 = U32(0x8009CC98 + (uint)(sVar1 * 4));
            if (pcVar7 != 0u)
            {
                sVar2 = S16(psVar8 + 2 * 2);
                if (sVar2 == 0)
                {
                    if (((S16(psVar9) < iVar11) && (iVar11 < S16(psVar8 - 1 * 2))) && ((S16(psVar8 - 2 * 2) < iVar10) && (iVar10 < S16(psVar8))))
                    {
                        // a0 = psVar9 (s1), a1 = param_1 (s4) no assembly; sem a2/a3.
                        Despacho.Chamar(pcVar7, psVar9, (uint)param_1);
                    }
                }
                else if (sVar2 == 1)
                {
                    iVar5 = S32(psVar8 + 7 * 2);
                    uVar4 = U16((uint)(iVar5 + 0x10)) >> 5;
                    iVar6 = iVar11 - (S16((uint)(iVar5 + 6)));
                    iVar5 = iVar10 - (S16((uint)(iVar5 + 0xE)));
                    W32(0x80094290, ((iVar6 * S16(0x800806D0 + (uint)(uVar4 * 2))) + (iVar5 * S16(0x800802D0 + (uint)(uVar4 * 2)))) >> 0xF);
                    W32(0x80094294, ((iVar5 * S16(0x800806D0 + (uint)(uVar4 * 2))) - (iVar6 * S16(0x800802D0 + (uint)(uVar4 * 2)))) >> 0xF);
                    dentro = ((((-((int)S16(psVar9))) < S32(0x80094290)) && (S32(0x80094290) < S16(psVar9))) && ((-((int)S16(psVar8 - 2 * 2))) < S32(0x80094294))) &&
                             (S32(0x80094294) < S16(psVar8 - 2 * 2));
                }
                else if (sVar2 == 2)
                {
                    iVar5 = FUN_800163f4(iVar11, iVar10, (int)S16(psVar8 - 1 * 2), (int)S16(psVar8));
                    dentro = iVar5 < S16(psVar9);
                }
                if (dentro)
                {
                    Despacho.Chamar(U32(0x8009CC98 + (uint)(sVar1 * 4)), psVar9, (uint)param_1);
                }
            }
            iVar12 = iVar12 + -1;
            psVar8 = psVar8 + 12 * 2;
            psVar9 = psVar9 + 12 * 2;
        } while (true);
    }
}
