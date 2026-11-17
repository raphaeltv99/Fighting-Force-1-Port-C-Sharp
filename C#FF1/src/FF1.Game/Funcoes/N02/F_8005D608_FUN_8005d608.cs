// PS1 0x8005D608  FUN_8005d608
// Traduzido de: referencia/GAME/8005D608_FUN_8005d608.c
// Moldura original de 40 bytes (addiu sp,sp,-40): auStack_18 em sp+0x10 e local_c em sp+0x1C,
// quarto slot escrito por FUN_800120bc; leitura/escrita de local_c na RAM do Quadro.
// Terceiro argumento de FUN_80012594 (0x88) vai em a2 e a versao portada declara 2 parametros.
// DAT_8009AD4C lida como meia-palavra (lh a1 em 0x8005D654), sem indice.
// Globais: 0x8009AD4C.
// conferir-ignora: acesso (falso positivo do modelo: local_c e tratado como variavel no C, logo a
// leitura/escrita na RAM do Quadro nao tem par no texto C, mas existe no MIPS - lw/sw 0x1c(sp)).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005D608)]
    public static void FUN_8005d608(uint param_1)
    {
        using var quadro = new Quadro(0x28);
        int local_c;
        uint p = quadro.Endereco + 0x10;

        FUN_80010040();
        FUN_8005c740(param_1);
        FUN_800120bc(0u, 0, 0u, p);
        local_c = S32(p + 0xC);
        if (local_c == 0)
        {
            local_c = 0x200;
            W32(p + 0xC, local_c);
            FUN_80012594(p, (int)S16(0x8009AD4C));
        }
        FUN_80010028();
        return;
    }
}
