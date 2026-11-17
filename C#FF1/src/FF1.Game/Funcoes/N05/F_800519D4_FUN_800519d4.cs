// PS1 0x800519D4  FUN_800519d4
// Traduzido de: referencia/GAME/800519D4_FUN_800519d4.c
// Tela de opcoes em duas colunas: para cada coluna (0..1) monta os titulos com sprintf
// (FUN_8006d4a4, formatos 0x800928DC/0x800928E4) e desenha com FUN_80061b7c as 6 linhas de opcoes,
// lendo o rotulo da tabela 0x80093D78 e o valor de 0x80094458; se o rotulo for 3 desenha tambem
// "HINTEN"/"RETOURNE" conforme 0x80093D70. Depois, por pad, FUN_80068114 le os botoes e muda a opcao
// em 0x80094480 (-1 em 0x80, +1 em 0x20, mascara 7); 0x1000 troca PTR_FUN_800927ec (0x80050D98).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800519D4)]
    public static void FUN_800519d4()
    {
        using var quadro = new Quadro(0x110);
        uint auStack_128 = quadro.Endereco + 0x10; // C: auStack_128

        find_player_pads();                                // C: FUN_8005ec90
        W32(0x800940B0u, U32(Enderecos.njpad));            // C: DAT_800940b0 = njpad
        if (S32(Enderecos.njpad) == 0)
        {
            FUN_8004f4f8(0x62);
            return;
        }
        int iVar7 = 0;
        uint pcVar8 = 0x80094480u;                         // C: pcVar8 = &DAT_80094480
        int iVar6 = 0x20;
        FUN_80061adc(U32(0x80092500u), 0x14);              // C: FUN_80061adc(DAT_80092500, 0x14)
        do
        {
            // C: sprintf(auStack_128, s__s__d_800928dc, DAT_80092504, iVar7 + 1)
            sprintf(auStack_128, 0x800928DCu, U32(0x80092504u), unchecked((uint)(iVar7 + 1)));
            FUN_80061b7c(auStack_128, iVar6, 0x3C);
            FUN_8005f5ac(iVar7);
            if (S8(0x80094114u) != -1)                     // C: DAT_80094114 != -1
            {
                int iVar5 = 0;
                int iVar4 = 0x5A;
                // C: sprintf(auStack_128, s__s__d_800928dc, DAT_80092508, *pcVar8 + 1)
                sprintf(auStack_128, 0x800928DCu, U32(0x80092508u),
                        unchecked((uint)(S8(pcVar8) + 1)));
                FUN_80061b7c(auStack_128, iVar6 - 10, 0x46);
                do
                {
                    sbyte cVar1 = S8(0x80093D78u + unchecked((uint)(iVar5 + S8(pcVar8) * 6))); // C: (&DAT_80093d78)[iVar5 + *pcVar8 * 6]
                    // C: sprintf(auStack_128, &DAT_800928e4, (int)(char)(&DAT_800928d4)[iVar5], (&DAT_80094458)[cVar1])
                    sprintf(auStack_128, 0x800928E4u,
                            unchecked((uint)(int)S8(0x800928D4u + (uint)iVar5)),
                            unchecked((uint)S32(0x80094458u + unchecked((uint)(cVar1 * 4)))));
                    FUN_80061b7c(auStack_128, iVar6 - 0x10, unchecked((uint)iVar4));
                    if (cVar1 == 3)
                    {
                        if (S32(0x80093D70u) == 2)
                        {
                            iVar4 = iVar4 + 10;
                            FUN_80061b7c(0x800928ECu, iVar6 + 0x41, unchecked((uint)iVar4)); // C: s_HINTEN_800928ec
                        }
                        if (S32(0x80093D70u) == 1)
                        {
                            iVar4 = iVar4 + 10;
                            FUN_80061b7c(0x800928F4u, iVar6 + 0x19, unchecked((uint)iVar4)); // C: s_RETOURNE_800928f4
                        }
                    }
                    iVar5 = iVar5 + 1;
                    iVar4 = iVar4 + 0x10;
                } while (iVar5 < 6);
            }
            pcVar8 = pcVar8 + 1;
            iVar7 = iVar7 + 1;
            iVar6 = iVar6 + 0x96;
        } while (iVar7 < 2);
        iVar6 = 0;
        uint pbVar3 = 0x80094480u;                         // C: pbVar3 = &DAT_80094480
        do
        {
            FUN_8005f5ac(iVar6);
            if (S8(0x80094114u) != -1)
            {
                uint uVar2 = FUN_80068114(iVar6);
                if ((uVar2 & 0x80) != 0)
                {
                    FUN_8004f490();
                    W8(pbVar3, unchecked((byte)(U8(pbVar3) - 1))); // C: *pbVar3 = *pbVar3 - 1
                }
                if ((uVar2 & 0x20) != 0)
                {
                    FUN_8004f490();
                    W8(pbVar3, unchecked((byte)(U8(pbVar3) + 1))); // C: *pbVar3 = *pbVar3 + 1
                }
                W8(pbVar3, unchecked((byte)(U8(pbVar3) & 7)));     // C: *pbVar3 = *pbVar3 & 7
                if ((uVar2 & 0x1000) != 0)
                {
                    FUN_8004f490();
                    W32(0x800927ECu, 0x80050D98u);             // C: PTR_FUN_800927ec = FUN_80050d98
                }
            }
            iVar6 = iVar6 + 1;
            pbVar3 = pbVar3 + 1;
        } while (iVar6 < 2);
        FUN_80061adc(U32(0x800946A8u), 0xD6);              // C: FUN_80061adc(DAT_800946a8, 0xd6)
    }
}
