# Fighting Force 1 → C# — LEIA PRIMEIRO

> **Para a IA que vai trabalhar neste projeto:** este arquivo é o ponto de partida. Leia-o inteiro
> TODA VEZ que começar uma sessão nova. Depois siga o "Ciclo de trabalho" abaixo, sem pular passos.

## O que é este projeto

- **Jogo:** Fighting Force 1 (PlayStation 1, Core Design, 1997, serial **SLUS-00433**).
  "FF1" sempre significa **Fighting Force 1**. NUNCA é Final Fantasy.
- **Gênero:** beat 'em up 3D em tempo real (até 2 jogadores, personagens Hawk, Mace, Smasher, Alana).
  Não existe "combate por turnos", "cartas", "chefe com HP 100". Se você pensar nisso, pare: está
  inventando.
- **Objetivo atual:** o porte integral está feito e, desde a T11.6, o jogo roda por padrão no **modo
  nativo** (C# desde o `main`, sem interpretar MIPS), igual à referência MIPS quadro a quadro nos roteiros
  longos. O modo híbrido continua disponível para diagnóstico (`--modo hibrido`).

## A estratégia em uma frase

Construímos um **interpretador MIPS** que roda o `GAME.EXE` original junto com uma camada C# que imita
as bibliotecas do PlayStation (gráficos, CD, controle, som). Esse modo híbrido permitiu jogar desde cedo
e portar cada função comparando-a automaticamente com o original. Com todas as funções portadas, o modo
nativo (fase 11) virou o padrão; o híbrido e o interpretador ficam como referência e diagnóstico.

Por isso o jogo funciona desde cedo (fase 8) e cada função portada pode ser testada sozinha.

## Mapa de pastas

| Pasta / arquivo | O que é | Pode editar? |
|---|---|---|
| `LEIA-ME.md` | este arquivo | não |
| `PROGRESSO.md` | checklist de TODAS as tarefas, na ordem | **sim**: marque `[x]` ao concluir |
| `FILA_DE_FUNCOES.tsv` | lista das 931 funções do jogo a portar (fase 9) | só pelo `ferramentas/fila.py` |
| `BLOQUEIOS.md` | problemas que precisam de ajuda humana | sim (acrescentar) |
| `NOMES_DEDUZIDOS.md` | nomes que você deduziu para funções/variáveis | sim (acrescentar) |
| `docs/00_REGRAS.md` | regras obrigatórias | não |
| `docs/01_FATOS_VERIFICADOS.md` | tudo que já se sabe sobre o jogo, com prova | não (só acrescentar com fonte) |
| `docs/02_ARQUITETURA.md` | como o código C# é organizado (decisões fixas) | não |
| `docs/03_TRADUCAO_C_PARA_CSHARP.md` | como traduzir o C do Ghidra para C# | não |
| `docs/04_GLOSSARIO.md` | termos do PS1 explicados | não |
| `docs/05_TRADUTOR.md` | o tradutor automático C → C# da fase 9 (decisão, uso, riscos) | não |
| `docs/06_LOTES_PARALELOS.md` | rodadas de funções em paralelo (sub-lotes, sessões, achados) | só a sessão coordenadora |
| `docs/07_LAUNCHER_E_RECURSOS_PC.md` | decisões do launcher, configurações e online | sim, conforme a fase 10 |
| `lotes/` | relatório de cada sub-lote de uma rodada paralela (`subloteN.md`); criada quando houver uma rodada | só a sessão do sub-lote |
| `docs/fases/FASE_*.md` | as tarefas detalhadas, fase por fase | não |
| `docs/modelos/` | modelos de arquivo para copiar | não |
| `ferramentas/` | scripts prontos e testados (Python, PowerShell, Ghidra) | não |
| `dados/` | dados do CD decifrados (gerado na fase 1) | **nunca** |
| `referencia/` | código C gerado pelo Ghidra (fase 2) | **nunca** |
| `src/` | o código C# do porte (criado na fase 3) | sim, seguindo as regras |

## As fases

| Fase | Arquivo | Resumo |
|---|---|---|
| 0 | `docs/fases/FASE_0_AMBIENTE.md` | conferir ferramentas instaladas |
| 1 | `docs/fases/FASE_1_EXTRACAO.md` | decifrar e extrair o CD |
| 2 | `docs/fases/FASE_2_REFERENCIA.md` | gerar o C de referência com o Ghidra e a fila |
| 3 | `docs/fases/FASE_3_SOLUCAO.md` | criar a solução C# vazia |
| 4 | `docs/fases/FASE_4_RUNTIME.md` | memória, registradores, pilha, despacho de funções |
| 5 | `docs/fases/FASE_5_GTE.md` | coprocessador de geometria (GTE) |
| 6 | `docs/fases/FASE_6_INTERPRETADOR.md` | interpretador MIPS R3000 |
| 7 | `docs/fases/FASE_7_PLATAFORMA.md` | bibliotecas PsyQ em C#: CD, GPU, controle, som, save |
| 8 | `docs/fases/FASE_8_PRIMEIRA_EXECUCAO.md` | rodar o jogo original no modo híbrido + modo verificação |
| 9 | `docs/fases/FASE_9_PORTE_DAS_FUNCOES.md` | porte sob demanda das funções necessárias |
| 10 | `docs/fases/FASE_10_FINALIZACAO.md` | launcher, configurações de PC e jogo online |
| 11 | `docs/fases/FASE_11_MODO_NATIVO.md` | modo nativo: o jogo inteiro em C#, sem interpretar MIPS |
| 12 | `docs/fases/FASE_12_MELHORIAS.md` | melhorias opcionais: GPU, resolução interna, widescreen, 60 FPS |
| 13 | `docs/fases/FASE_13_DISTRIBUICAO.md` | pacote do jogador: só a imagem do disco é necessária |
| 14 | `docs/fases/FASE_14_ONLINE.md` | jogo online com salas e servidor próprio |
| 15 | `docs/fases/FASE_15_MODERNIZACAO_GRAFICA.md` | modernização gráfica opcional (perfil MODERNO) |
| 18 | `docs/fases/FASE_18_VERSAO_DEFINITIVA.md` | versão definitiva: online Clássico com campanhas e painel |

A fase 16 (protótipo na Godot) foi descartada e a 17 (remaster da rua inicial) está na branch
`feature/fase-17-remaster-rua-inicial`.

## Ciclo de trabalho (faça SEMPRE assim)

1. Leia `docs/00_REGRAS.md` (é curto).
2. Abra `PROGRESSO.md` e encontre a **primeira** tarefa com `[ ]`. Essa é a sua tarefa.
   - Na fase 9, só use `fila.py proxima` quando uma tarefa atual exigir explicitamente uma função.
3. Abra o arquivo da fase indicado e leia a seção **inteira** daquela tarefa
   (objetivo, pré-requisitos, passos, verificação, "pronto quando").
4. Confira os pré-requisitos. Se algum não está `[x]`, **pare** e faça o pré-requisito primeiro.
5. Execute os passos **na ordem**. Não pule. Não "melhore" o que não foi pedido.
6. Rode a **verificação** da tarefa. Ela tem que dar exatamente o resultado descrito.
7. Só então marque `[x]` no `PROGRESSO.md` e escreva uma linha no "Diário" no fim do arquivo.
8. Realizar um commit com a mensagem "fase y, tarefa X"(y é a fase, X a tarefa).
9. Se ficar travado (mesmo erro 3 vezes, ou algo não bate com a documentação): registre em
   `BLOQUEIOS.md` e pare. Não invente uma saída.

Uma tarefa por vez. Termine e verifique antes de começar outra.
