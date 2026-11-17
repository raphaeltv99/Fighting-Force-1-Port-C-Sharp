// PS1 0x80017F88  FUN_80017f88
// Traduzido de: referencia/GAME/80017F88_FUN_80017f88.c
// Chama FUN_8001b9f4(param_2, param_3, ...) e copia os 3 words resultantes para param_1+4/+8/+0xC.
// Quadro(40): o callee escreve os 3 resultados em sp+0x10 (addiu a2,sp,16); local_18/local_14/
// local_10 vivem nesse buffer (p), lidos da RAM como o MIPS faz (lw 0x10/0x14/0x18(sp)).
// conferir-ignora: acesso (falso positivo do modelo: local_18/local_14/local_10 sao os 3 slots
// escritos por FUN_8001b9f4 via param_3; o C os trata como variaveis, logo a leitura na RAM do
// Quadro nao tem par no texto C, mas existe no MIPS)
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80017F88)]
    public static void FUN_80017f88(int param_1, int param_2, int param_3)
    {
        using var quadro = new Quadro(40);   // buffer dos 3 words do callee em sp+0x10
        uint p = quadro.Endereco + 0x10;   // local_18

        FUN_8001b9f4(param_2, param_3, p);
        W32((uint)(param_1 + 4), U32(p));
        W32((uint)(param_1 + 8), U32(p + 0x4));
        W32((uint)(param_1 + 0xC), U32(p + 0x8));
        return;
    }
}
