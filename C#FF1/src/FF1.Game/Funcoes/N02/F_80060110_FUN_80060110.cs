// PS1 0x80060110  FUN_80060110
// Traduzido de: referencia/GAME/80060110_FUN_80060110.c
// FUN_800611f8 devolve o bloco carregado; header: [0] = copiado para 0x800990D8[param_2],
// [5] (+0x14) = tamanho em bytes a copiar. O bloco+4 e relocado uma vez dentro do proprio
// bloco: FUN_80011d74(bloco+0x14, bloco+4) soma o segundo ao primeiro (o destino passa a
// apontar para o fim do bloco). A copia vai para o cursor 0x80094844 (memcpy = Mem.Copiar),
// que avanca iVar3 bytes. No destino, +0x8 e +0xC sao relocados com a base do destino
// (FUN_80011d74(+8, base) e FUN_80011d74(base, base)); S32(destino+8) e o ponteiro para os
// registos de 0xC bytes e S32(destino+0xC) a contagem.
// Registos: short +0xA = 0x8009ACC8[S16(0x800AF418 + param_3*2) + (short)(S16(+0xA)/0xC)]*0xC
// (mesma magia de divisao 0x2AAAAAAB de FUN_8005ff2c).
// DAT_80081720[param_2] = destino e, no fim, 0x800990d8[param_2] = iVar5 << 0x10 com iVar5 da
// tabela de ids em 0x80060244-0x80060340 (padrao 0xff50, sem os ids 4, 0x11-0x1b, 0x20-0x25...).
// conferir-ignora: chamada acesso operador aritmética (memcpy e Mem.Copiar; o destino lido de
// 0x80094844 fica numa variavel e o *0x10000>>0x10 do registo esta na mesma linha logica do C
// 800601D0-80060220; falso positivo do alinhamento de linhas do modelo).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80060110)]
    public static void FUN_80060110(uint param_1, int param_2, int param_3)
    {
        uint bloco = (uint)FUN_800611f8(param_1);
        uint destino;
        uint registos;
        int iVar3;
        int iVar4;
        int i;
        int iVar5;

        W32(0x800990D8 + (uint)(param_2 * 4), U32(bloco));
        iVar3 = S32(bloco + 0x14);
        FUN_80011d74(bloco + 0x14, (int)(bloco + 4));
        Copiar(U32(0x80094844), bloco + 4, iVar3);
        destino = U32(0x80094844);
        iVar4 = S32(destino + 0xC);
        W32(0x80094844, (uint)(iVar3 + (int)destino));
        FUN_80011d74(destino, (int)destino);
        FUN_80011d74(destino + 8, (int)destino);
        registos = (uint)S32(destino + 8);
        i = 0;
        if (0 < iVar4)
        {
            do
            {
                int passo = S16(registos + 0xA) / 0xC * 0x10000 >> 0x10;
                int indice = (int)S16(0x800AF418u + (uint)(param_3 * 2)) + passo;
                W16(registos + 0xA, (ushort)(S16(0x8009ACC8u + (uint)(indice * 2)) * 0xC));
                i = i + 1;
                registos = registos + 0xC;
            } while (i < iVar4);
        }
        W32(0x80081720 + (uint)(param_2 * 4), destino);
        iVar5 = 0xFF50;
        if (param_2 == 0) iVar5 = 0xFF58;
        if (param_2 == 1) iVar5 = 0xFF68;
        if (param_2 == 2) iVar5 = 0xFF5C;
        if (param_2 == 3) iVar5 = 0xFF74;
        if (param_2 == 5) iVar5 = 0xFF58;
        if (param_2 == 8) iVar5 = 0xFF58;
        if (param_2 == 6) iVar5 = 0xFF58;
        if (param_2 == 9) iVar5 = 0xFF58;
        if (param_2 == 7) iVar5 = 0xFF58;
        if (param_2 == 10) iVar5 = 0xFF58;
        if (param_2 == 0xB) iVar5 = 0xFF54;
        if (param_2 == 0xD) iVar5 = 0xFF60;
        if (param_2 == 0xC) iVar5 = 0xFF60;
        if (param_2 == 0x1D) iVar5 = 0xFF60;
        if (param_2 == 0x26) iVar5 = 0xFF60;
        if (param_2 == 0x30) iVar5 = 0xFF6C;
        if (param_2 == 0x1F) iVar5 = 0xFF5C;
        if (param_2 == 0xE) iVar5 = 0xFF5C;
        if (param_2 == 0x31) iVar5 = 0xFF5C;
        if (param_2 == 0x33) iVar5 = 0xFFC0;
        if (param_2 == 0x1C) iVar5 = 0xFFB0;
        W32(0x800990D8 + (uint)(param_2 * 4), (uint)(iVar5 << 0x10));
        return;
    }
}
