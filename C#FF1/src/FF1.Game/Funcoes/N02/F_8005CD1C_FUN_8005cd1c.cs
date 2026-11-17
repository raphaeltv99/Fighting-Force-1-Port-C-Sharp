// PS1 0x8005CD1C  FUN_8005cd1c
// Traduzido de: referencia/GAME/8005CD1C_FUN_8005cd1c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: 0x8008D4BC, 0x80093DD0 e 0x8009AD4C.
// Moldura original de 40 bytes (addiu sp,sp,-40): auStack_18 fica em sp+0x10 (a3 do FUN_800120bc) e
// local_c em sp+0x1C; a leitura de local_c sai da RAM do Quadro (escrita por FUN_800120bc).
// Terceiro argumento de FUN_80012594 (0x88) vai em a2 e a versao portada declara 2 parametros.
// DAT_8009ad4c e lida como meia-palavra (lh a1 em 0x8005CD94), sem indice.
// conferir-ignora: acesso (falso positivo do modelo: local_c e o quarto slot escrito por
// FUN_800120bc via param_4[3]; o C o trata como variavel, logo a leitura/escrita na RAM do
// Quadro nao tem par no texto C, mas existe no MIPS).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005CD1C)]
    public static void FUN_8005cd1c(uint param_1)   // param_1: int*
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
            if ((S32(0x80093DD0) & 1) != 0)
            {
                local_c = 0x2C0;
            }
            W32(p + 0xC, local_c);
            W32(0x8008D4BC, 0x2CFFFFFF);
            FUN_80012594(p, (int)S16(0x8009AD4C));
        }
        FUN_80010028();
        return;
    }
}
