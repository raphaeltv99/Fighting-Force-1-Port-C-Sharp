// PS1 0x80048530  FUN_80048530
// Traduzido de: referencia/GAME/80048530_FUN_80048530.c
// Avanca a animacao de um personagem (slot 0x800B4318 + param_1 * 0xF4). Se a animacao terminou
// (0x80093DD0 >= +0xB0) ou +0xA4 == 4 ou +0xA8 == -1, so reaplica FUN_8004c4d8 quando +0xC != +0xC8
// e +0x4 != -1. Senao, com FUN_80048488(+0xA8) verdadeiro, roda a maquina de acoes: sorteia entre as
// entradas de (&DAT_80084f84)[uVar6*4] (contagem, lista em +4 e acoes em +8; 16 bytes por entrada,
// uVar6 = byte em (+0xB8)*8 + +0xB4) e, quando (rand & 3) < acao[+0xBC], apenas avanca +0xBC.
// Valores negativos da lista viram indice baixo 16 bits e testam a arma (g_weapons, 9 words) contra
// o modelo em 0x800846B8 com mascara ((valor >> 16) & 0x3FFF); acao 0xA6 chama FUN_80047ac0.
// Depois de escolher, +0xBC avanca duas vezes, FUN_8004c4d8 e chamada exceto quando acao == 0x45,
// +0xC == +0xC8 e +0x4 != -1, e +0xB0 = 0x80093DD0 + acao escolhida.
// Globais com os nomes do C: DAT_800846b8 (modelos), DAT_80084f84 (+0), DAT_80084f88 (+4),
//   DAT_80084f8c (+8) — entrada de 0x10 bytes; DAT_80093dd0; DAT_8009a3c8 = g_weapons (0x24 bytes,
//   9 words por item); DAT_800b3be8 (words por S16(+0x34)); DAT_800b431c (+0x4), DAT_800b4324 (+0xC),
//   DAT_800b434c (+0x34, short, passo 0x7a shorts), DAT_800b4395/+0x7d, DAT_800b4396/+0x7e,
//   DAT_800b43bc (+0xA4), DAT_800b43c0 (+0xA8), DAT_800b43c8 (+0xB0), DAT_800b43cc (+0xB4),
//   DAT_800b43d0 (+0xB8), DAT_800b43d4 (+0xBC), DAT_800b43e0 (+0xC8); g_chars (0x800B4318, passo 0x3d
//   words = 0xF4 bytes); DAT_800b4394 = g_chars + 0x7C, logo +0x7D e +0x7E sao os bytes S8 lidos.
// Constantes: 0xa4, 0xa8, 0xb0, 0xb4, 0xb8, 0xbc, 0xc8, 0x34, 0x7d, 0x7e, 0x4 (== 4 e +0x4), 0xc,
//   8, 3, 0x1c00, 0x1800, 0x80000000, 0xffff, 0x10, 0x3fff, 0xa6, 0x45, 9, 0x24, 24 (passo 0x18).
// Chama: 80047AC0, 80048488, 8004C4D8, 8006D348 (rand).
// O C omite dois argumentos que o MIPS passa: FUN_80048488 recebe a0 = *(slot+0xA8) (lw a0,0xa8(s1)
//   em 0x800485D0, intocado ate o jal 0x8004860C) e FUN_8004c4d8 recebe a2: +0xC8 em 0x80048644
//   (lw a2,0xc8(s1) em 0x800485E4/0x80048620) e, no call site de 0x800487DC, a2 e o valor da acao
//   quando ela nao e 0x45 (lw a2,0x0(v0) em 0x800487A8) ou +0xC8 quando e 0x45 (lw a2,0xc8(s1) em
//   0x800487BC). Por isso aqui o 3o argumento acompanha o caminho.
//   // C: goto LAB_80048644 (0x80048644) = FUN_8004c4d8(slot, uVar7) e retorno; os LAB_80048770,
//   // LAB_80048778 e LAB_8004877C do C equivalem ao laco `do { ... } while (+0xBC == -1)` abaixo.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80048530)]
    public static void FUN_80048530(int param_1)
    {
        uint slot = 0x800B4318u + unchecked((uint)param_1) * 0xF4u; // C: iVar1 = param_1 * 0xf4
        int uVar6raw = U8(unchecked((uint)(S32(slot + 0xB8u) * 8 + S32(slot + 0xB4u)))); // C: uVar6
        uint tabela = unchecked(0x80084F84u + (uint)uVar6raw * 0x10u); // C: &DAT_80084f84 + uVar6 * 4
        int uVar7 = S32(0x800B3BE8u + unchecked((uint)(S16(slot + 0x34u) * 4)));

        // --- trecho 1/3 (linhas 38-63 do .c): testes de estado/animacao ---
        if (S32(0x80093DD0u) < S32(slot + 0xB0u) ||
            S32(slot + 0xA4u) == 4 ||
            S32(slot + 0xA8u) == -1)
        {
            if (S32(slot + 0xCu) != S32(slot + 0xC8u)) goto lab48644;
        }
        else
        {
            if (FUN_80048488(S32(slot + 0xA8u)))
            {
                // --- trecho 2/3 (linhas 46-99 do .c): maquina de acoes ---
                uint listaSorteio = U32(tabela + 4u); // C: (&DAT_80084f88)[uVar6 * 4]
                uint listaAcoes = U32(tabela + 8u);   // C: (&DAT_80084f8c)[uVar6 * 4]
                if (unchecked((int)(rand() & 3u)) < S32(listaAcoes + unchecked((uint)S32(slot + 0xBCu)) * 4u))
                {
                    W32(slot + 0xBCu, unchecked((uint)(S32(slot + 0xBCu) + 1)));
                }
                else
                {
                    do
                    {
                        int s0 = S8(slot + 0x7Eu);
                        if (s0 == -1)
                        {
                            s0 = S8(slot + 0x7Du);
                        }
                        uint r = rand();
                        int n = S32(tabela); // C: (&DAT_80084f84)[uVar6 * 4]
                        if (n == 0)
                        {
                            trap(0x1C00u);
                        }
                        if (n == -1 && r == 0x80000000u)
                        {
                            trap(0x1800u);
                        }
                        int a0 = S32(listaSorteio + unchecked((uint)(unchecked((int)r) % n)) * 4u);
                        W32(slot + 0xBCu, unchecked((uint)a0));
                        int manter = 0;
                        if (a0 < 0)
                        {
                            W32(slot + 0xBCu, unchecked((uint)(a0 & 0xFFFF)));
                            if (s0 != -1)
                            {
                                int arma = S32(Enderecos.g_weapons + unchecked((uint)(s0 * 0x24)));
                                int mascara = unchecked((a0 >> 16) & 0x3FFF);
                                manter = S32(0x800846B8u + unchecked((uint)arma * 4u)) & mascara;
                            }
                        }
                        else if (s0 == -1)
                        {
                            if (S32(listaAcoes + unchecked((uint)a0) * 4u) != 0xA6 ||
                                FUN_80047ac0(param_1, S32(slot + 0xA8u)) != 0)
                            {
                                manter = 1;
                            }
                        }
                        if (manter == 0)
                        {
                            W32(slot + 0xBCu, 0xFFFFFFFFu);
                        }
                    } while (S32(slot + 0xBCu) == -1);
                }
                int iVar2 = S32(slot + 0xBCu);
                W32(slot + 0xBCu, unchecked((uint)(iVar2 + 1)));
                int acao = S32(listaAcoes + unchecked((uint)iVar2) * 4u);
                if (acao != 0x45 ||
                    S32(slot + 0xCu) != S32(slot + 0xC8u) ||
                    S32(slot + 4u) == -1)
                {
                    int anim = acao != 0x45 ? acao : S32(slot + 0xC8u); // C: a2 = acao, ou +0xC8 quando acao == 0x45
                    FUN_8004c4d8(unchecked((int)slot), uVar7, anim);
                }
                int iVar3 = S32(slot + 0xBCu);
                W32(slot + 0xBCu, unchecked((uint)(iVar3 + 1)));
                W32(slot + 0xB0u, unchecked(U32(0x80093DD0u) + unchecked((uint)S32(listaAcoes + unchecked((uint)iVar3) * 4u))));
                return;
            }
            if (S32(slot + 0xCu) != S32(slot + 0xC8u)) goto lab48644;
        }
        if (S32(slot + 4u) != -1)
        {
            return;
        }

        // --- trecho 3/3 (linhas 107-109 do .c): LAB_80048644 ---
    lab48644:
        FUN_8004c4d8(unchecked((int)slot), uVar7, S32(slot + 0xC8u));
    }
}
