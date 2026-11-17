// PS1 0x8005FF2C  FUN_8005ff2c
// Traduzido de: referencia/GAME/8005FF2C_FUN_8005ff2c.c
// FUN_800611f8 devolve o bloco carregado; header de 5 words: [0] = copiado para a tabela de
// alturas 0x800990D8[param_2], [2] = nº de entradas de 8 bytes, [3] = ponteiro para os registos
// de 0xC bytes, [4] = nº de registos. O header e reescrito em +4 (ponteiro para as entradas) e
// +12 (ponteiro para os registos, logo depois das entradas: +0x14 + n*8).
// Metade das tres primeiras shorts de cada entrada: lhu/sll 16/sra 17 em 0x8005FF94-0x8005FFCC.
// Registos (0xC bytes): short +0xA = 0x8009ACC8[S16(0x800AF418 + param_3*2) + (short)(S16(+0xA)/0xC)]*0xC,
// divisao por 0xC pela magia 0x2AAAAAAB em 0x80060044; o *0x10000>>0x10 do C e o truncamento a short.
// DAT_80081720[param_2] = bloco+4; os ids 0x299, 0x29A, 0x29B e 0x5E deixam a altura a zero.
// conferir-ignora: acesso operador aritmética (falso positivo do modelo de linhas: as tres leituras
// de short e o *0x10000>>0x10 do registo estao na mesma linha logica do C em 80060030-80060080).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005FF2C)]
    public static void FUN_8005ff2c(uint param_1, int param_2, int param_3)
    {
        uint bloco = (uint)FUN_800611f8(param_1);
        uint entradas;
        uint registos;
        uint psVar2;
        int nEntradas;
        int nRegistos;
        int i;

        W32(0x800990D8 + (uint)(param_2 * 4), U32(bloco));
        entradas = bloco + 4;
        nEntradas = S32(bloco + 8);
        nRegistos = S32(bloco + 16);
        W32(bloco + 4, bloco + 20);
        W32(bloco + 12, bloco + 4 + (uint)(nEntradas * 2) * 4 + 16);
        psVar2 = U32(bloco + 4);
        i = 0;
        if (0 < nEntradas)
        {
            do
            {
                W16(psVar2, (ushort)(S16(psVar2) >> 1));
                W16(psVar2 + 2, (ushort)(S16(psVar2 + 2) >> 1));
                W16(psVar2 + 4, (ushort)(S16(psVar2 + 4) >> 1));
                i = i + 1;
                psVar2 = psVar2 + 8;
            } while (i < nEntradas);
        }
        registos = U32(bloco + 12);
        i = 0;
        if (0 < nRegistos)
        {
            do
            {
                if (S16(registos + 4) != -1 || S16(registos + 6) != -1)
                {
                    int passo = S16(registos + 0xA) / 0xC * 0x10000 >> 0x10;
                    int indice = (int)S16(0x800AF418u + (uint)(param_3 * 2)) + passo;
                    W16(registos + 0xA, (ushort)(S16(0x8009ACC8u + (uint)(indice * 2)) * 0xC));
                }
                i = i + 1;
                registos = registos + 0xC;
            } while (i < nRegistos);
        }
        W32(0x80081720 + (uint)(param_2 * 4), entradas);
        if ((uint)(param_2 - 0x299) < 2u || param_2 == 0x29B || param_2 == 0x5E)
        {
            W32(0x800990D8 + (uint)(param_2 * 4), 0u);
        }
        return;
    }
}
