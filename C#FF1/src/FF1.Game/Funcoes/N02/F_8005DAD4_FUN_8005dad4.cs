// PS1 0x8005DAD4  FUN_8005dad4
// Traduzido de: referencia/GAME/8005DAD4_FUN_8005dad4.c
// Moldura original de 40 bytes (addiu sp,sp,-40): auStack_18 em sp+0x10 e local_c em sp+0x1C,
// quarto slot escrito por FUN_800120bc; leitura/escrita de local_c na RAM do Quadro.
// FUN_800120bc recebe a1 = 0x40 (ori a1,0x40 em 0x8005DB24).
// Terceiro argumento de FUN_80012594 (0x88) vai em a2 e a versao portada declara 2 parametros.
// Globais: 0x80081720, 0x8008D4BC, 0x80093DD0 e 0x8009AD4C.
// conferir-ignora: acesso (falso positivo do modelo: local_c e tratado como variavel no C, logo a
// leitura/escrita na RAM do Quadro nao tem par no texto C, mas existe no MIPS - lw/sw 0x1c(sp)).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005DAD4)]
    public static void FUN_8005dad4(uint param_1)   // param_1: int*
    {
        using var quadro = new Quadro(0x28);
        int local_c;
        uint p = quadro.Endereco + 0x10;

        FUN_80010040();
        FUN_8005c740(param_1);
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        if (0 < S16(param_1 + 0x16))
        {
            FUN_800120bc(0u, 0x40, 0u, p);
            local_c = S32(p + 0xC);
            if (local_c == 0)
            {
                local_c = 0x100;
                if ((S32(0x80093DD0) & 1) != 0)
                {
                    local_c = 0x1C0;
                }
                W32(p + 0xC, local_c);
                W32(0x8008D4BC, 0x2CFFFFFF);
                FUN_80012594(p, (int)S16(0x8009AD4C));
            }
            if (0 < S16(param_1 + 0x16))
            {
                FUN_8002bdd0((int)param_1);
            }
        }
        FUN_80010028();
        return;
    }
}
