// PS1 0x80017C78  FUN_80017c78
// Traduzido de: referencia/GAME/80017C78_FUN_80017c78.c
// Para o personagem param_1 (registro de 0xF4 bytes em 0x800B4394), se o byte de arma +2 (ou +1)
// nao for 0xFF e a arma em g_weapons (0x8009A3C8, 9 words por entrada) for >= 0x20A ou == 0x200,
// le a posicao da mao com FUN_8001b9f4 e grava os 3 words na entrada da arma (0x8009A3CC..D4),
// marca o byte do registro como 0xFF e liga o word de estado em +0x18 da entrada (via 0x8009A3E0).
// Quadro(56): o callee escreve os 3 resultados em sp+0x10 (addiu a2,sp,16); local_28/local_24/
// local_20 vivem nesse buffer (p), lidos da RAM como o MIPS faz (lw 0x10/0x14/0x18(sp)).
// conferir-ignora: acesso (falso positivo do modelo: local_28/local_24/local_20 sao os 3 slots
// escritos por FUN_8001b9f4 via param_3; o C os trata como variaveis, logo a leitura na RAM do
// Quadro nao tem par no texto C, mas existe no MIPS)
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80017C78)]
    public static void FUN_80017c78(int param_1)
    {
        using var quadro = new Quadro(56);   // buffer dos 3 words do callee em sp+0x10
        int iVar1;
        uint p = quadro.Endereco + 0x10;   // local_28

        iVar1 = (int)S8(0x800B4394u + (uint)(param_1 * 0xF4) + 2);
        if (iVar1 != -1)
        {
            if ((0x209 < (int)S32(0x8009A3C8u + (uint)(iVar1 * 9) * 4)) || (S32(0x8009A3C8u + (uint)(iVar1 * 9) * 4) == 0x200))
            {
                FUN_8001b9f4(param_1, 3, p);
                W32(0x8009A3CCu + (uint)(iVar1 * 9) * 4, U32(p));
                W32(0x8009A3D0u + (uint)(iVar1 * 9) * 4, U32(p + 0x4));
                W32(0x8009A3D4u + (uint)(iVar1 * 9) * 4, U32(p + 0x8));
                W8(0x800B4394u + (uint)(param_1 * 0xF4) + 2, 0xFF);
                W16(0x8009A3E0u + (uint)(iVar1 * 0x12) * 2, 4);
            }
        }
        iVar1 = (int)S8(0x800B4394u + (uint)(param_1 * 0xF4) + 1);
        if ((iVar1 != -1) && (0x209 < (int)S32(0x8009A3C8u + (uint)(iVar1 * 9) * 4)))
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
