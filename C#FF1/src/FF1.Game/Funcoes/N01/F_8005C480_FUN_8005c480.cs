// PS1 0x8005C480  FUN_8005c480
// Traduzido de: referencia/GAME/8005C480_FUN_8005c480.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_80080090, DAT_8008d4a4, DAT_8008d4a8 e DAT_8008d4ac.
// Quadro de 0x28 bytes = quadro da pilha inteiro (addiu sp,sp,-40). local_18 (sp+0x10),
// local_14 (sp+0x14), local_10 (sp+0x18) e local_c (sp+0x1C) formam a estrutura que
// FUN_800120bc preenche via param_4[0..3] (05_TRADUTOR, seção 7).
// O C omite a3 em FUN_80012240/800121a8; o assembly mantém a3 = S16(0x80080090 + idx*2)
// (lh em 8005C50C) até os jal, e as callees C# declaram os 4 parâmetros. O
// conferir_traducao acusa as leituras sem par porque o C as vê como variáveis e não
// modela o alias escrito pela função chamada.
// [operador] do conferir_traducao nas linhas C:30/C:34 (0 shifts no C, 1 no C#): o C
// calcula o a3 uma única vez na expressão da linha 26 e os outros dois jal o reaproveitam
// do registrador; inlinar a expressão (ou extrair uma variável) quebra o pareamento de
// statements, então a expressão (iVar1 >> 0x12) * 2 se repete nas três chamadas, como no
// assembly (lh em 8005C50C antes do desvio).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005C480)]
    public static void FUN_8005c480(int param_1)
    {
        using var quadro = new Quadro(0x28);   // local_18 +0x10, local_14 +0x14, local_10 +0x18, local_c +0x1C
        int iVar1;

        FUN_80010040();
        FUN_800100c4(
            S32((uint)(param_1 + 4)) - S32(0x8008D4A4),
            S32((uint)(param_1 + 8)) - S32(0x8008D4A8),
            S32((uint)(param_1 + 0xC)) - S32(0x8008D4AC));
        FUN_800120bc(0u, 0, 0u, quadro.Endereco + 0x10);
        if (S32(quadro.Endereco + 0x1C) == 0)
        {
            iVar1 = (int)((uint)U16((uint)(param_1 + 0x1A)) << 0x10);
            if ((iVar1 >> 0x10) < 0x11)
            {
                if (S16((uint)(param_1 + 0x1A)) < 9)
                {
                    FUN_800122e0(U32(quadro.Endereco + 0x10), S32(quadro.Endereco + 0x14), S32(quadro.Endereco + 0x18), (uint)S16(0x80080090 + (uint)((iVar1 >> 0x12) * 2)));
                }
                else
                {
                    FUN_80012240(U32(quadro.Endereco + 0x10), S32(quadro.Endereco + 0x14), S32(quadro.Endereco + 0x18), (uint)S16(0x80080090 + (uint)((iVar1 >> 0x12) * 2)));
                }
            }
            else
            {
                FUN_800121a8(U32(quadro.Endereco + 0x10), S32(quadro.Endereco + 0x14), S32(quadro.Endereco + 0x18), (uint)S16(0x80080090 + (uint)((iVar1 >> 0x12) * 2)));
            }
        }
        FUN_80010028();
        return;
    }
}
