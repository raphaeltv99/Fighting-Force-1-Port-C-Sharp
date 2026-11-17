// PS1 0x80061800  FUN_80061800
// Traduzido de: referencia/GAME/80061800_FUN_80061800.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_800800d0 (largura por caractere), DAT_800940d8 (até 10 ponteiros de início de
// linha, zerados pelo memset de 0x28) e DAT_80094330 (contador de fim; é o último laço que o
// deixa em 0 ou em 10). DAT_800940d4 não está no cabeçalho do .c: o assembly mostra duas
// bases de words, s5 = 0x800940D4 (leitura do ponteiro anterior, lw 0(sll idx,2)+s5) e
// s4 = 0x800940D8 (gravação/indexação), então a escala é *4 em ambas.
// Expressão com vírgula do laço: iVar2 = iVar1 é resíduo (o valor vivo é sempre o próprio
// acumulador); o corpo soma a largura em iVar1, como o assembly faz (addu s0,s0,v0), inclusive
// no caminho do goto.
// C# não permite goto para dentro de um laço (CS0159), então o goto LAB_800619a0
// (800618E8 bne → 800619A0) virou forcarCorpo = true + continue: o for interno processa
// uma vez o caractere atual (espaço, forcarCorpo zera no início do corpo) e volta a avaliar
// a condição, como no assembly.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80061800)]
    public static void FUN_80061800(uint param_1, uint param_2)   // param_2: char*
    {
        int iVar1;
        int iVar3;
        uint pcVar4;   // char*

        memset(0x800940D8u, 0, 0x28);
        strcpy(param_2, param_1);
        W32(0x80094330, 0u);
        iVar3 = 0;
        iVar1 = 0;
        pcVar4 = param_2;
        W32(0x800940D8, param_2);
        bool forcarCorpo = false;
        do
        {
            for (; forcarCorpo || ((S8(param_2) != 0x20) && (S8(param_2) != 0)); param_2 = param_2 + 1)
            {
                forcarCorpo = false;
                iVar1 = iVar1 + ((sbyte)(U8(0x800800D0 + (uint)FUN_80018670((int)S8(param_2)))));
            }
            if (0x110 < (iVar3 + iVar1))
            {
                W32(0x80094330, S32(0x80094330) + 1);
                if ((U32(0x800940D4 + (uint)(S32(0x80094330) * 4))) != pcVar4)
                {
                    W32(0x800940D8 + (uint)(S32(0x80094330) * 4), pcVar4);
                }
                W8(pcVar4 - 1, (byte)0);
                iVar3 = iVar1;
                if (S8(param_2) == 0)
                {
                    W32(0x80094330, 0u);
                    do
                    {
                        iVar3 = S32(0x80094330) + 1;
                        if ((U32(0x800940D8 + (uint)(S32(0x80094330) * 4))) == 0u)
                        {
                            return;
                        }
                        W32(0x80094330, iVar3);
                    } while (iVar3 < 0xA);
                    return;
                }
                forcarCorpo = true;   // goto LAB_800619a0: processa o caractere atual
                continue;
            }
            iVar3 = (iVar3 + 0xA) + iVar1;
            iVar1 = 0;
            if (S8(param_2) == 0)
            {
                W32(0x80094330, 0u);
                do
                {
                    iVar3 = S32(0x80094330) + 1;
                    if ((U32(0x800940D8 + (uint)(S32(0x80094330) * 4))) == 0u)
                    {
                        return;
                    }
                    W32(0x80094330, iVar3);
                } while (iVar3 < 0xA);
                return;
            }
            param_2 = param_2 + 1;
            pcVar4 = param_2;
        } while (true);
    }
}
