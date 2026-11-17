// PS1 0x8006BFFC  FUN_8006bffc
// Traduzido de: referencia/GAME/8006BFFC_FUN_8006bffc.c
// Le as entradas de um cartao de memoria: FUN_8006bf74 conta os arquivos "bu:%2.2x:%s" (formato em
// 0x80093CD0, buffer 0x80093F60) e para cada um abre (open modo 1), le 0x200 bytes para
// 0x80094AD8 e copia o nome em 0x80094ADC (strcpy quando o primeiro byte < 0x80, senao descompacta
// com FUN_8006c6e8) para o buffer local em sp+0x10 (Quadro 0x140) e dai para param_2, avancando
// 0x40 por nome e 0x28 por entrada. 0x80093CA0 (fatia do cartao) comeca em 0xF e desconta
// ((S32(param_3+0x18)+1) >> 13) com o ajuste +0x2000 quando negativo (sra).
// Globais: 0x80093CA0, 0x80093CD0, 0x80093F60 e 0x80094AD8/0x80094ADC.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006BFFC)]
    public static int FUN_8006bffc(uint param_1, uint param_2, uint param_3)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;

        using var quadro = new Quadro(0x140);   // auStack_130 [264] em sp+0x10
        uint p = quadro.Endereco + 0x10;

        W32(0x80093CA0, 0xFu);
        iVar1 = FUN_8006bf74(param_1, (int)param_3);
        iVar4 = 0;
        if (0 < iVar1)
        {
            do
            {
                sprintf(0x80093F60u, 0x80093CD0u, param_1 & 0xFF, param_3);
                iVar3 = S32(param_3 + 0x18) + 1;
                if (iVar3 < 0)
                {
                    iVar3 = S32(param_3 + 0x18) + 0x2000;
                }
                W32(0x80093CA0, U32(0x80093CA0) - (uint)(iVar3 >> 0xD));
                iVar3 = open(0x80093F60u, 1);
                iVar2 = (iVar3 == -1) ? -1 : read(iVar3, 0x80094AD8u, 0x200);
                if ((iVar3 == -1) || (iVar2 != 0x200))
                {
                    return 0;
                }
                if (U8(0x80094ADC) < 0x80)
                {
                    strcpy(p, 0x80094ADCu);
                }
                else
                {
                    FUN_8006c6e8(p, 0x80094ADCu);
                }
                strcpy(param_2, p);
                close(iVar3);
                param_2 = param_2 + 0x40;
                iVar4 = iVar4 + 1;
                param_3 = param_3 + 0x28;
            } while (iVar4 < iVar1);
        }
        return iVar1;
    }
}
