// PS1 0x8001721C  FUN_8001721c
// Traduzido de: referencia/GAME/8001721C_FUN_8001721c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// A tabela de entradas (12 bytes: str*, u16, indice) comeca em 0x8007A12C;
// o fim da tabela e o indice da entrada seguinte em +20 (0xFFFFFFFF).
// FUN_8006d474/FUN_8006d230 no binario == strlen/memcmp do C.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001721C)]
    public static void FUN_8001721c(uint param_1, int param_2)
    {
        uint ppuVar1;   // byte**
        sbyte cVar2;
        uint pcVar3;   // char*
        int iVar4;
        int iVar5;
        uint ppuVar6;   // byte**
        uint puVar7;   // byte*

        if (param_2 == -1)
        {
            puVar7 = 0x8008409Cu;
        }
        else if (param_2 == -2)
        {
            puVar7 = 0x80084520u;
        }
        else if (param_2 == -3)
        {
            puVar7 = 0x800849A4u;
        }
        else
        {
            puVar7 = U32(0x800B3BE8 + (uint)(param_2 * 4));
        }
        pcVar3 = (uint)FUN_800611f8(param_1);
        cVar2 = S8(pcVar3);
        while (cVar2 != 0)
        {
            iVar4 = strlen(pcVar3);
            if (8 < iVar4)
            {
                iVar4 = 8;
            }
            if (S32(0x8007A134) != -1)
            {
                ppuVar6 = 0x8007A12Cu;
                do
                {
                    iVar5 = strlen(U32(ppuVar6));
                    if ((iVar5 == iVar4) && ((iVar5 = memcmp(pcVar3, U32(ppuVar6), iVar4)) == 0))
                    {
                        W32(puVar7 + (uint)(S32(ppuVar6 + 2 * 4) * 4), pcVar3 + 0xC);
                        W16(0x800B39A0 + (uint)(S32(ppuVar6 + 2 * 4) * 2), U16(ppuVar6 + 1 * 4));
                    }
                    ppuVar1 = ppuVar6 + 5 * 4;
                    ppuVar6 = ppuVar6 + 3 * 4;
                } while (U32(ppuVar1) != 0xFFFFFFFFu);
            }
            pcVar3 = (uint)(((int)(pcVar3 + 8)) + S32(pcVar3 + 8));
            cVar2 = S8(pcVar3);
        }
        return;
    }
}
