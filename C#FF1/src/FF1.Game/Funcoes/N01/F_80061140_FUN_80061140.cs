// PS1 0x80061140  FUN_80061140
// Traduzido de: referencia/GAME/80061140_FUN_80061140.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_80094038 (ponteiro para a tabela: word 0 = contagem, entradas de 5 words
// a partir de +4, com o offset do nome em [4]) e DAT_80094818 (base dos nomes).
// Deslocamentos confirmados no assembly: lw 0x0(s1) para a contagem, addiu s1,s1,4 para
// a primeira entrada, lw 0x10(s1) para o offset e addiu s1,s1,20 por iteração.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80061140)]
    public static uint FUN_80061140(uint param_1)
    {
        using var quadro = new Quadro(24);   // locais com endereço: auStack_28 +0x0
        int iVar1;
        int iVar2;
        uint uVar3;
        int iVar4;
        uint puVar5;   // uint*

        puVar5 = U32(0x80094038) + 1 * 4;
        iVar1 = (int)(FUN_80011f20(U32(U32(0x80094038))));
        memset(quadro.Endereco, 0, 0x10);
        strcpy(quadro.Endereco, param_1);
        iVar4 = 0;
        if (0 < iVar1)
        {
            do
            {
                iVar2 = memcmp(quadro.Endereco, puVar5, 0xC);
                iVar4 = iVar4 + 1;
                if (iVar2 == 0)
                {
                    uVar3 = FUN_80011f20((uint)S32(0x80094818) + U32(puVar5 + 4 * 4));
                    return uVar3;
                }
                puVar5 = puVar5 + 5 * 4;
            } while (iVar4 < iVar1);
        }
        return 0u;
    }
}
