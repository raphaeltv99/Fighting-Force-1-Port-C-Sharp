// PS1 0x80064638  FUN_80064638
// Traduzido de: referencia/GAME/80064638_FUN_80064638.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: nenhuma.
// FUN_80064620 é uma função vazia (8 bytes: jr ra; nop) e a portada não tem parâmetros; o C
// calcula a1/a2/a3 a partir de lWait+0x10, mas a chamada ignora os valores. O assembly confirma
// que 80064620 não lê registrador nem memória, então os cálculos mortos foram omitidos e a
// chamada é feita sem argumentos.
// conferir-ignora: 0x4 0xF 0x11 0x16
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80064638)]
    public static void FUN_80064638(int param_1, uint param_2, uint param_3)
    {
        FUN_80064620();
        return;
    }
}
