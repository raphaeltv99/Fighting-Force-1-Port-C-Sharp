// PS1 0x8004471C  FUN_8004471c
// Traduzido de: referencia/GAME/8004471C_FUN_8004471c.c
// Movimento de um projetil/objeto: quando x (+0x4) + 0x18000000 passa de 0x30000000 (comparacao
// unsigned), inverte o bit 0x8000 do angulo (+0x10) e sorteia o tipo (+0x0) na tabela de words
// 0x8007F328 com (rand() & 7). Sempre anda com seno/cosseno (fator 0xC0) e termina com a busca na
// tabela 0x8009EC70 e FUN_80029afc.
// Globais com os nomes do C: DAT_8007f328 (8 words), DAT_800802d0, DAT_800806d0, DAT_8009479c,
//   DAT_8009ec70, DAT_8009ec84 (+0x14), DAT_8009ec88 (passo 0x18), DAT_8009ec9c, DAT_8009eca0.
//   puVar2 + 10 (0xA shorts) = registro + 0x14; passo de 0xc shorts = 0x18 bytes.
//   param_1[1] (indice 1) = +0x4; param_1 + 4 (ushorts) = +0x10; param_1[3] (indice 3) = +0x0C.
// Constantes: 0x18000000, 0x30000000, 0x8000, 7, 4, 0xc0, 0x10, 5, 0x14, 0x18, 0xa, 0xc, 0x4, 0x0C.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004471C)]
    public static void FUN_8004471c(int param_1)
    {
        uint p = unchecked((uint)param_1);

        if (0x30000000u < unchecked(U32(p + 4u) + 0x18000000u))
        {
            W16(p + 0x10u, unchecked(U16(p + 0x10u) ^ 0x8000u));
            W32(p, U32(0x8007f328u + (rand() & 7u) * 4u));
        }

        uint idx = unchecked((uint)U16(p + 0x10u) >> 5) * 2u;
        W32(p + 4u, unchecked(S32(p + 4u) - S16(0x800802d0u + idx) * 0xc0));
        W32(p + 0xcu, unchecked(S32(p + 0xcu) + S16(0x800806d0u + idx) * 0xc0));

        uint puVar2 = 0x8009ec70u;
        int iVar3 = 0;
        int limite = S32(0x8009479cu);
        if (0 < limite)
        {
            do
            {
                iVar3++;
                if (S32(puVar2 + 0x14u) == param_1) break;
                puVar2 += 0x18u;
            } while (iVar3 < limite);
        }
        FUN_80029afc(puVar2, param_1);
    }
}
