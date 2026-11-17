// PS1 0x8005D53C  FUN_8005d53c
// Traduzido de: referencia/GAME/8005D53C_FUN_8005d53c.c
// Moldura original de 40 bytes (addiu sp,sp,-40): auStack_18 em sp+0x10 e local_c em sp+0x1C,
// quarto slot escrito por FUN_800120bc; leitura/escrita de local_c na RAM do Quadro.
// O MIPS grava antes 0x100 em local_c (0x8005D57C) e 0x2C404040 na cor (0x8005D58C), valores
// sobrescritos logo abaixo; o C so mostra as escritas finais.
// Terceiro argumento de FUN_80012594 e 0 (a2) e a versao portada declara 2 parametros.
// Globais: 0x8008D4BC e 0x8009AD5A.
// conferir-ignora: acesso (falso positivo do modelo: local_c e o quarto slot escrito por
// FUN_800120bc via param_4[3]; o C o trata como variavel, logo a leitura/escrita na RAM do
// Quadro nao tem par no texto C, mas existe no MIPS - lw/sw 0x1c(sp)).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005D53C)]
    public static void FUN_8005d53c(uint param_1)   // param_1: int*
    {
        using var quadro = new Quadro(0x28);
        uint p = quadro.Endereco + 0x10;

        FUN_80010040();
        FUN_8005c740(param_1);
        FUN_800120bc(0u, 0, 0u, p);
        if (S32(p + 0xC) == 0)
        {
            W32(0x8008D4BC, (uint)(((S16(param_1 + 0x16) * -4) + 0x40) * 0x10101 + 0x2C000000));
            W32(p + 0xC, (uint)(S16(param_1 + 0x16) * 0x10 + 0x100));
            FUN_80012594(p, (int)S16(0x8009AD5A));
        }
        FUN_80010028();
        return;
    }
}
