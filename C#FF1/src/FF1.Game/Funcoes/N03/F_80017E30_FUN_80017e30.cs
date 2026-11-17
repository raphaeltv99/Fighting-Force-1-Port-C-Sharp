// PS1 0x80017E30  FUN_80017e30
// Traduzido de: referencia/GAME/80017E30_FUN_80017e30.c
// Igual a FUN_80017c78 sem o teste do id da arma: para as maos +2 e +1 do personagem param_1
// (registro de 0xF4 bytes em 0x800B4394), se o byte nao for 0xFF, le a posicao com FUN_8001b9f4,
// grava os 3 words em 0x8009A3CC..D4 (entrada de 9 words por arma), poe 0xFF no byte do registro
// e 4 em 0x8009A3E0 (+0x18 da entrada, words de 2 bytes).
// Quadro(48): o callee escreve os 3 resultados em sp+0x10 (addiu a2,sp,16); local_20/local_1c/
// local_18 vivem nesse buffer (p), lidos da RAM como o MIPS faz (lw 0x10/0x14/0x18(sp)).
// conferir-ignora: acesso (falso positivo do modelo: local_20/local_1c/local_18 sao os 3 slots
// escritos por FUN_8001b9f4 via param_3; o C os trata como variaveis, logo a leitura na RAM do
// Quadro nao tem par no texto C, mas existe no MIPS)
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80017E30)]
    public static void FUN_80017e30(int param_1)
    {
        using var quadro = new Quadro(48);   // buffer dos 3 words do callee em sp+0x10
        int iVar1;
        uint p = quadro.Endereco + 0x10;   // local_20

        iVar1 = (int)S8(0x800B4394u + (uint)(param_1 * 0xF4) + 2);
        if (iVar1 != -1)
        {
            FUN_8001b9f4(param_1, 3, p);
            W32(0x8009A3CCu + (uint)(iVar1 * 9) * 4, U32(p));
            W32(0x8009A3D0u + (uint)(iVar1 * 9) * 4, U32(p + 0x4));
            W32(0x8009A3D4u + (uint)(iVar1 * 9) * 4, U32(p + 0x8));
            W8(0x800B4394u + (uint)(param_1 * 0xF4) + 2, 0xFF);
            W16(0x8009A3E0u + (uint)(iVar1 * 0x12) * 2, 4);
        }
        iVar1 = (int)S8(0x800B4394u + (uint)(param_1 * 0xF4) + 1);
        if (iVar1 != -1)
        {
            FUN_8001b9f4(param_1, 2, p);
            W32(0x8009A3CCu + (uint)(iVar1 * 9) * 4, U32(p));
            W32(0x8009A3D0u + (uint)(iVar1 * 9) * 4, U32(p + 0x4));
            W32(0x8009A3D4u + (uint)(iVar1 * 9) * 4, U32(p + 0x8));
            W8(0x800B4394u + (uint)(param_1 * 0xF4) + 1, 0xFF);
            W16(0x8009A3E0u + (uint)(iVar1 * 0x12) * 2, 4);
        }
        return;
    }
}
