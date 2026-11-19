// PS1 0x80050798  FUN_80050798  (1328 bytes, até 0x80050CC4)
// Não está na fila das 931 funções: o Ghidra não criou a função porque o endereço só aparece como
// dado (FUN_80050270 grava PTR_FUN_800927ec = &LAB_80050798). O C de referência foi obtido criando a
// função num projeto Ghidra aberto só para leitura e conferido instrução a instrução com o MIPS
// (desmontar.py 80050798 1328). Moldura original de 120 bytes; o texto montado fica em sp+0x10.
// Tela de escolha de personagem (fase de seleção): desenha o título (FUN_80061adc 0xD6), relê os pads
// (find_player_pads; njpad -> 0x800940B0). Se faltam pads volta para FUN_80050270. Senão mostra o nome
// (1 jogador) ou "%s ET/UND/AND %s" (2 jogadores, idioma em 0x80093D70) e trata, por jogador,
// voltar (0x1000), esquerda/direita (0x80/0x20, procurando personagem livre por FUN_8004f4b8) e
// confirmar (0x4000, marca o bit do jogador em 0x8009272C). Todos confirmados -> 0x80092788 = 1.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80050798)]
    public static void FUN_80050798()
    {
        using var quadro = new Quadro(120);
        uint texto = quadro.Endereco + 0x10;   // C: auStack_68 (addiu a0,sp,16)

        if (U32(0x80092780u) == U32(0x8009277Cu))
            W32(0x80092780u, (U32(0x80092780u) + 1u) & 3u);
        FUN_80061adc(U32(0x8009469Cu), 0xD6);
        find_player_pads();
        W32(0x800940B0u, U32(Enderecos.njpad)); // C: DAT_800940b0 = njpad
        if (S32(Enderecos.njpad) < S32(0x80092784u))
        {
            W32(0x800927ECu, 0x80050270u); // C: PTR_FUN_800927ec = FUN_80050270
            FUN_8004f980(0x80092720u, 0, unchecked((short)-12032));
            FUN_8004f490();
            return;
        }

        uint nome;
        if (S32(0x80092784u) == 1)
        {
            FUN_80061adc(U32(0x80092510u), 0x1C);
            nome = NomeDoPersonagem(U32(0x8009277Cu));
        }
        else
        {
            FUN_80061adc(U32(0x80092514u), 0x1C);
            uint formato = S32(0x80093D70u) switch
            {
                1 => 0x80092828u, // "%s ET %s"
                2 => 0x80092834u, // "%s UND %s"
                _ => 0x80092840u  // "%s AND %s"
            };
            sprintf(texto, formato, NomeDoPersonagem(U32(0x8009277Cu)), NomeDoPersonagem(U32(0x80092780u)));
            nome = texto;
        }
        FUN_80061adc(nome, 0x32);

        for (int jogador = 0; jogador < S32(0x80092784u); jogador++)
        {
            uint deslocamento = (uint)jogador * 4u;
            uint escolha = 0x8009277Cu + deslocamento;    // C: piVar10
            uint novos = 0x80092798u + deslocamento;      // C: puVar7
            uint botoes = unchecked((uint)FUN_8005f5ac(S32(Enderecos.pad_ids + deslocamento)));
            uint anterior = 0x80092790u + deslocamento;
            W32(novos, (botoes ^ U32(anterior)) & botoes);
            W32(anterior, botoes);
            W32(0x800927A0u, botoes);

            if ((U32(novos) & 0x1000u) != 0)
            {
                W32(0x800927ECu, 0x80050270u);
                W32(0x8009272Cu, 0);
                FUN_8004f980(0x80092720u, 0, unchecked((short)-12032));
                FUN_8004f490();
            }
            if (((S32(0x8009272Cu) >> jogador) & 1) != 0)
                continue;

            if ((U32(novos) & 0x80u) != 0 && S32(escolha) > 0)
            {
                int candidato = S32(escolha) - 1;
                while (candidato >= 0)
                {
                    if (FUN_8004f4b8(candidato, 0x8009277Cu, S32(0x80092784u)) != 0)
                    {
                        W32(escolha, unchecked((uint)candidato)); // delay slot do jal FUN_8004fa10
                        FUN_8004fa10();
                        FUN_8004f468();
                        break;
                    }
                    candidato--;
                }
                if (candidato == -1)
                    FUN_80056670(5, 0xDF, 0x1F00);
            }

            if ((U32(novos) & 0x20u) != 0 && S32(escolha) < 3)
            {
                int candidato = S32(escolha) + 1;
                while (candidato < 4)
                {
                    if (FUN_8004f4b8(candidato, 0x8009277Cu, S32(0x80092784u)) != 0)
                    {
                        W32(escolha, unchecked((uint)candidato)); // delay slot do jal FUN_8004fa10
                        FUN_8004fa10();
                        FUN_8004f468();
                        break;
                    }
                    candidato++;
                }
                if (candidato == 4)
                    FUN_80056670(5, 0xDF, 0x1F00);
            }

            if ((U32(novos) & 0x4000u) != 0)
            {
                FUN_8004f490();
                W32(0x800940B0u, U32(0x80092784u));
                W32(0x8009272Cu, U32(0x8009272Cu) | (1u << jogador));
            }
        }

        if (S32(0x80092784u) == 1 && S32(0x8009272Cu) == 1)
            W32(0x80092788u, 1);
        if (S32(0x80092784u) == 2 && S32(0x8009272Cu) == 3)
            W32(0x80092788u, 1);
    }

    // (&DAT_800b6e90)[(short)(&DAT_800b434c)[escolha * 0x7a]]: personagem escolha (+0x34) -> nome.
    private static uint NomeDoPersonagem(uint escolha) =>
        U32(unchecked(0x800B6E90u + (uint)(S16(unchecked(0x800B434Cu + escolha * 0xF4u)) * 4)));
}
