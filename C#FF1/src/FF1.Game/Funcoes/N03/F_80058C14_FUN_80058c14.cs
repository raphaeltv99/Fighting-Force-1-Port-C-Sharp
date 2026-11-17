// PS1 0x80058C14  FUN_80058c14
// Traduzido de: referencia/GAME/80058C14_FUN_80058c14.c
// Gira tres grupos de 5 shorts da tabela 0x800947F8 (esquerda em 1), copia 0x1E bytes para
// 0x800B50D8 e dispara animacoes conforme os bits de 0x80093DD8 (bit 0x800940B0==1 troca os
// alvos do bit 1 para 0x800924E0/0x800924E8).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80058C14)]
    public static void FUN_80058c14()
    {
        ushort uVar1;
        uint bVar2;
        uint uVar3;
        int iVar4;
        uint psVar5;
        uint psVar6 = 0;
        int iVar7;

        psVar5 = 0x800947F8u;
        W32(0x8008D4D4, U32(0x8008D4D4) + 1);
        iVar7 = 0;
        do
        {
            uVar1 = U16(psVar5);
            iVar4 = 0;
            do
            {
                psVar6 = psVar5;
                W16(psVar6, U16(psVar6 + 2));
                iVar4 = iVar4 + 1;
                psVar5 = psVar6 + 2;
            } while (iVar4 < 4);
            W16(psVar6 + 2, uVar1);
            iVar7 = iVar7 + 1;
            psVar5 = psVar6 + 4;
        } while (iVar7 < 3);
        FUN_80011f50(0x800B50D8u, 0x800947F8u, 0x1E);
        if ((U8(0x80093DD8) & 0xF) != 0)
        {
            bVar2 = U8(0x80093DD8) & 3u;
            uVar3 = U32(0x800924E0u);
            if (S32(0x800940B0u) != 1)
            {
                if ((U8(0x80093DD8) & 1) != 0)
                {
                    FUN_80061adc(U32(0x800924E4u), 0x73u);
                }
                bVar2 = U8(0x80093DD8) & 2u;
                uVar3 = U32(0x800924E8u);
            }
            if (bVar2 != 0)
            {
                FUN_80061adc(uVar3, 0x73u);
            }
        }
        if ((U8(0x80093DD8) & 4) != 0)
        {
            FUN_80061adc(U32(0x800924D0u), 0x82u);
        }
        if ((U8(0x80093DD8) & 8) != 0)
        {
            FUN_80061adc(U32(0x800924D4u), 0x82u);
        }
        W32(0x8008D4C4, U32(0x8008D4C4) + 1);
        return;
    }
}
