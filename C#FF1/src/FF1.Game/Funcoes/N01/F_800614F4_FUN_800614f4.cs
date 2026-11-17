// PS1 0x800614F4  FUN_800614f4
// Traduzido de: referencia/GAME/800614F4_FUN_800614f4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: nenhuma.
// Quadro(72) cobre o frame inteiro (addiu sp,sp,-72): vetor de entrada em sp+0x10
// (local_38/36/34), saída do RotTrans em sp+0x18 (local_30/2c/28) e flag auStack_20 [8]
// em sp+0x28; os deslocamentos vêm do assembly (sh 0x10/0x12/0x14, lw 0x18/0x1c/0x20,
// addiu a2,sp,40). local_2c/local_28 são lidos da pilha que o RotTrans escreve, por isso
// aparecem como leituras de quadro; o conferir_traducao acusa essas leituras (C:22/23) sem
// par porque o C as vê como variáveis e não modela o alias escrito pela função chamada.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800614F4)]
    public static void FUN_800614f4(uint param_1, uint param_2, uint param_3, uint param_4)   // param_4: int*
    {
        using var quadro = new Quadro(72);

        FUN_80010170();
        W16(quadro.Endereco + 0x10, (ushort)(param_1 >> 0x10));
        W16(quadro.Endereco + 0x12, (ushort)(param_2 >> 0x10));
        W16(quadro.Endereco + 0x14, (ushort)(param_3 >> 0x10));
        RotTrans(quadro.Endereco + 0x10, quadro.Endereco + 0x18, quadro.Endereco + 0x28);
        W32(param_4, S32(quadro.Endereco + 0x18) << 0x10);
        W32(param_4 + 1 * 4, S32(quadro.Endereco + 0x1C) << 0x10);
        W32(param_4 + 2 * 4, S32(quadro.Endereco + 0x20) << 0x10);
        return;
    }
}
