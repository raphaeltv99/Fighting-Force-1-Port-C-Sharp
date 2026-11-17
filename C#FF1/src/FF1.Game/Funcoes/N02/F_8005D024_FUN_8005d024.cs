// PS1 0x8005D024  FUN_8005d024
// Traduzido de: referencia/GAME/8005D024_FUN_8005d024.c
// Moldura original de 64 bytes (addiu sp,sp,-64): auStack_30 em sp+0x10 e auStack_20 em sp+0x20.
// local_28 (sp+0x18) e local_24 (sp+0x1C) sao os terceiro/quarto slots do primeiro bloco;
// local_18 (sp+0x28) e local_14 (sp+0x2C) os do segundo - todos escritos/relidos na RAM do Quadro.
// O MIPS grava o valor cru de param_1+0x1C em 0x8008D4BC (sw 0x8005D0C4) e o sobrescreve logo
// depois (sw 0x8005D0EC); o C so mostra a escrita final, seguida aqui.
// O quarto argumento de FUN_8006a1b4 (0x98, em a3) vai num registrador e a versao portada
// declara 3 parametros.
// Globais: 0x8008D4A4, 0x8008D4A8, 0x8008D4AC, 0x8008D4BC, 0x8008D4C0 e 0x8009ACC8.
// conferir-ignora: acesso (falso positivo do modelo: local_28/local_18 sao os terceiro slots dos
// blocos escritos por FUN_800120bc; o C os trata como variaveis no ajuste -0x20, logo a
// leitura/escrita na RAM do Quadro nao tem par no texto C, mas existe no MIPS - lw/sw 0x18(sp),
// lw/sw 0x28(sp)).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005D024)]
    public static void FUN_8005d024(uint param_1)   // param_1: int*
    {
        using var quadro = new Quadro(0x40);
        uint p1 = quadro.Endereco + 0x10;
        uint p2 = quadro.Endereco + 0x20;

        FUN_80010040();
        FUN_800100c4(S32(param_1 + 4) - S32(0x8008D4A4), S32(param_1 + 8) - S32(0x8008D4A8),
            S32(param_1 + 0xC) - S32(0x8008D4AC));
        FUN_800120bc(0u, 0, 0u, p1);
        FUN_800120bc((uint)(int)S16(param_1 + 0x10), (int)S16(param_1 + 0x12),
            (uint)(int)S16(param_1 + 0x14), p2);
        W32(p1 + 8, S32(p1 + 8) - 0x20);
        W32(p2 + 8, S32(p2 + 8) - 0x20);
        W32(0x8008D4C0, (uint)(S32(param_1 + 0x1C) >> 0x18));
        W32(0x8008D4BC, (U32(param_1 + 0x1C) & 0xFFFFFF) | 0x2C000000);
        W32(p1 + 0xC, (uint)(int)S16(param_1 + 0x18));
        W32(p2 + 0xC, (uint)(int)S16(param_1 + 0x1A));
        FUN_8006a1b4(p1, p2, (int)S16(0x8009ACC8u + (uint)(S16(param_1 + 0x16) * 2)));
        FUN_80010028();
        return;
    }
}
