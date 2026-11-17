// PS1 0x80056CCC  FUN_80056ccc
// Traduzido de: referencia/GAME/80056CCC_FUN_80056ccc.c
// Zera a tabela 0x800B6E8C..0x800B6AB8 (246 words), inicializa o CD e a SPU, carrega o arquivo
// cujo nome esta em param_1 para 0x116000, soma o espaco de todas as amostras alinhando 0x80094570
// em 0x10, aloca em SpuMalloc e transfere cada amostra (SpuWrite a partir de +0x30). O tipo da
// amostra em 0x800B6F68 e 2 quando o nome comeca com "L_".
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80056CCC)]
    public static void FUN_80056ccc(uint param_1)
    {
        uint ppuVar1;
        byte uVar2;
        uint puVar7;
        int iVar4;
        int iVar5;
        int iVar6;

        iVar6 = 0xF5;
        uint puVar3 = 0x800B6E8Cu;
        do
        {
            W32(puVar3, 0xFFFFFFFFu);
            iVar6 = iVar6 + -1;
            puVar3 -= 4;
        } while (-1 < iVar6);
        iVar6 = 0;
        FUN_80056bc8();
        CdInit();
        FUN_80061448((int)param_1, 0x116000u);
        ppuVar1 = 0x8007F848u;
        puVar7 = U32(0x8007F84Cu);
        while (puVar7 != 0xFFFFFFFFu)
        {
            iVar4 = (int)FUN_80061140(U32(ppuVar1));
            if (iVar4 != 0)
            {
                FUN_800611f8(U32(ppuVar1));
                W32(0x80094570u, (U32(0x80094570u) + 0xF) & 0xFFFFFFF0u);
                iVar6 = iVar6 + -0x30 + S32(0x80094570u);
            }
            puVar7 = U32(ppuVar1 + 3 * 4);
            ppuVar1 = ppuVar1 + 2 * 4;
        }
        W32(0x8009354Cu, SpuMalloc((uint)(iVar6 + 0x400)));
        SpuIsTransferCompleted(1);
        iVar6 = 0;
        ppuVar1 = 0x8007F848u;
        puVar7 = U32(0x8007F84Cu);
        while (puVar7 != 0xFFFFFFFFu)
        {
            iVar4 = (int)FUN_80061140(U32(ppuVar1));
            if (iVar4 != 0)
            {
                iVar5 = FUN_800611f8(U32(ppuVar1));
                iVar4 = S32(0x8009354Cu);
                W32(0x800B6AB8u + (uint)((int)puVar7 * 4), (uint)iVar6);
                W32(0x80094570u, (U32(0x80094570u) + 0xF) & 0xFFFFFFF0u);
                SpuSetTransferStartAddr(iVar4 + iVar6);
                SpuWrite((uint)(iVar5 + 0x30), U32(0x80094570u) - 0x30);
                SpuIsTransferCompleted(1);
                iVar6 = iVar6 + -0x30 + S32(0x80094570u);
                uVar2 = 1;
                if (U8(U32(ppuVar1)) == 'L' && U8(U32(ppuVar1) + 1) == '_')
                {
                    uVar2 = 2;
                }
                W8(0x800B6F68u + puVar7, uVar2);
            }
            puVar7 = U32(ppuVar1 + 3 * 4);
            ppuVar1 = ppuVar1 + 2 * 4;
        }
        return;
    }
}
