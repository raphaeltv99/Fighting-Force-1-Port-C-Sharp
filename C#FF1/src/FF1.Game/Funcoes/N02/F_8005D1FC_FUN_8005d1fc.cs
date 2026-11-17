// PS1 0x8005D1FC  FUN_8005d1fc
// Traduzido de: referencia/GAME/8005D1FC_FUN_8005d1fc.c
// Moldura original de 40 bytes (addiu sp,sp,-40): auStack_18 em sp+0x10 e local_c em sp+0x1C,
// quarto slot escrito por FUN_800120bc; leitura/escrita de local_c feitas na RAM do Quadro.
// O terceiro argumento de FUN_80012594 (0x98) vai em a2 e a versao portada declara 2 parametros.
// Indice em DAT_8009AD5C: ((ushort)*(param_1+0x16) << 16) >> 17 (sll/sra, 0x8005D2A4).
// Globais: 0x8008D4BC e 0x8009AD5C.
// conferir-ignora: acesso (falso positivo do modelo: local_c e o quarto slot escrito por
// FUN_800120bc via param_4[3]; o C o trata como variavel, logo a leitura/escrita na RAM do
// Quadro nao tem par no texto C, mas existe no MIPS - lw/sw 0x1c(sp)).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005D1FC)]
    public static void FUN_8005d1fc(uint param_1)   // param_1: int*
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
            if (S32(param_1) == 0x37C)
            {
                local_c = 0x800;
            }
            else if (S32(param_1) == 0x37D)
            {
                local_c = 0x400;
            }
            else if (S32(param_1) == 0x37E)
            {
                local_c = 0x100;
            }
            else if (S32(param_1) == 0x37F)
            {
                local_c = 0x80;
            }
            W32(p + 0xC, local_c);
            W32(0x8008D4BC, 0x2C404040);
            FUN_80012594(p, (int)S16(0x8009AD5Cu + (uint)(((int)(U16(param_1 + 0x16) << 0x10) >> 0x11) * 2)));
        }
        FUN_80010028();
        return;
    }
}
