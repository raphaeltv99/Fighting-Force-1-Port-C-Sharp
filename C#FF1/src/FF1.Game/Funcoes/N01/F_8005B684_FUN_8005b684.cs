// PS1 0x8005B684  FUN_8005b684
// Traduzido de: referencia/GAME/8005B684_FUN_8005b684.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Quadro de 0x28 bytes = quadro da pilha inteiro (addiu sp,sp,-40). auStack_18[8] em
// sp+0x10 recebe param_4 de FUN_800120bc; local_10 (sp+0x18) só é escrito por ela e fica
// na mesma estrutura (05_TRADUTOR, seção 7: deslocamento = maior - N). O conferir_traducao
// acusa a leitura de local_10 sem par porque o C a vê como variável e não modela o alias
// escrito pela função chamada."
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005B684)]
    public static void FUN_8005b684(uint param_1)   // param_1: int*
    {
        using var quadro = new Quadro(0x28);   // auStack_18[8] em +0x10, local_10 em +0x18

        FUN_800120bc(0u, 0, 0u, quadro.Endereco + 0x10);
        if (((uint)S32(quadro.Endereco + 0x18) - 1u) < 0x2FFFu)
        {
            W32(0x8008D4BC, ((0x80 - (S32(quadro.Endereco + 0x18) >> 7)) * 0x10101) + 0x2C000000);
            FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        }
        return;
    }
}
