# Progresso

Marque `[x]` **somente** depois de rodar a verificação da tarefa (regra 12). A primeira tarefa com
`[ ]` é a sua. Detalhes de cada tarefa no arquivo da fase.

## Fase 0 — Ambiente (`docs/fases/FASE_0_AMBIENTE.md`)
- [ ] T0.1 Conferir as ferramentas
- [ ] T0.2 Conferir os arquivos do jogo
- [ ] T0.3 Ler a documentação base

## Fase 1 — Extração (`docs/fases/FASE_1_EXTRACAO.md`)
- [ ] T1.1 Rodar a extração
- [ ] T1.2 Conferir o que foi gerado
- [ ] T1.3 Conhecer os dados

## Fase 2 — Referência (`docs/fases/FASE_2_REFERENCIA.md`)
- [ ] T2.1 Gerar o C de referência do GAME.EXE
- [ ] T2.2 Conferir a qualidade do C gerado
- [ ] T2.3 Gerar a fila de funções
- [ ] T2.5 Entender a fila

## Fase 3 — Solução C# (`docs/fases/FASE_3_SOLUCAO.md`)
- [ ] T3.1 Criar os projetos
- [ ] T3.2 Directory.Build.props
- [ ] T3.3 Esqueleto do App

## Fase 4 — Runtime (`docs/fases/FASE_4_RUNTIME.md`)
- [ ] T4.1 Log e memória
- [ ] T4.2 Quadro, Ghidra, Ps1
- [ ] T4.3 Despacho, carregador, salto longo
- [ ] T4.4 PsyQ vazia e usings globais
- [ ] T4.5 Testes do runtime (15 aprovados)
- [ ] T4.6 Primeira função (reset_game_vars)

## Fase 5 — GTE (`docs/fases/FASE_5_GTE.md`)
- [ ] T5.1 Registradores
- [ ] T5.2 Divisão e limitadores
- [ ] T5.3 Comandos (8 vetores de teste)
- [ ] T5.4 Ponte com o C do Ghidra

## Fase 6 — Interpretador (`docs/fases/FASE_6_INTERPRETADOR.md`)
- [ ] T6.1 Esqueleto, ALU e laço
- [ ] T6.2 Leituras e escritas
- [ ] T6.3 Saltos e desvios
- [ ] T6.4 Multiplicação e divisão
- [ ] T6.5 COP0, COP2, SYSCALL, BREAK, BIOS
- [ ] T6.6 Interceptação do Despacho
- [ ] T6.7 Teste com o GAME.EXE real
- [ ] T6.8 Medir a velocidade

## Fase 7 — Plataforma (`docs/fases/FASE_7_PLATAFORMA.md`)
- [ ] T7.1 Interface com a janela e relógio virtual
- [ ] T7.2 Roteador de hardware
- [ ] T7.3 Memória e textos
- [ ] T7.4 sprintf
- [ ] T7.5 rand, srand, __main
- [ ] T7.6 Eventos, seções críticas, callbacks
- [ ] T7.7 VSync e fim de quadro
- [ ] T7.8 Contadores (RCnt)
- [ ] T7.9 Janela com Raylib
- [ ] T7.10 Controle
- [ ] T7.11 Imagem do CD e trilhas
- [ ] T7.12 ISO9660
- [ ] T7.13 API do CD
- [ ] T7.14 Música CD-DA
- [ ] T7.15 VRAM, estado, leitor de OT
- [ ] T7.16 Retângulos e sprites
- [ ] T7.17 Triângulos e quadriláteros
- [ ] T7.18 Polígonos texturizados
- [ ] T7.19 Semitransparência e máscara
- [ ] T7.20 Linhas
- [ ] T7.21 Transferências de imagem
- [ ] T7.22 Ambientes, sincronização, exibição
- [ ] T7.23 Conferência visual
- [ ] T7.24 Funções de primitivas (portar)
- [ ] T7.25 InitGeom e geometria
- [ ] T7.26 Arquivos do cartão
- [ ] T7.27 Funções do cartão
- [ ] T7.28 Registradores e DMA do SPU
- [ ] T7.29 Vozes: ADPCM e pitch
- [ ] T7.30 ADSR, KON/KOFF
- [ ] T7.31 Mistura e saída de áudio
- [ ] T7.32 SPU com a biblioteca original
- [ ] T7.33 Float
- [ ] T7.34 Pontes Spu*
- [ ] T7.35 Todas as 108 funções existem

## Fase 8 — Primeira execução (`docs/fases/FASE_8_PRIMEIRA_EXECUCAO.md`)
- [ ] T8.1 Opções e boot
- [ ] T8.2 Rastro para depuração
- [ ] T8.3 M1: 300 quadros sem janela
- [ ] T8.5 M2: primeira imagem
- [ ] T8.6 M3: menus, controle, fase 1, som
- [ ] T8.7 Gravar/reproduzir entrada (determinismo)
- [ ] T8.8 Verificador por função
- [ ] T8.9 Comparação de quadros
- [ ] T8.10 Registrar o estado

## Fase 9 — Porte das funções (`docs/fases/FASE_9_PORTE_DAS_FUNCOES.md`)
Progresso real: `python -I "C#FF1\ferramentas\fila.py" status`
- [ ] T9.0 longjmp atravessando o interpretador (antes da ordem 347)
- [ ] T9.1 Nível 0 (190)
- [ ] T9.2 Níveis 1–4 (586)
- [ ] T9.3 Níveis 5–16
- [ ] T9.4 Níveis 17–18 (main)
- [ ] T9.5 Fechamento

## Fase 10 — Finalização (`docs/fases/FASE_10_FINALIZACAO.md`)
- [ ] T10.1 Portar o que ainda roda em MIPS
- [ ] T10.2 Boot nativo
- [ ] T10.3 Desempenho
- [ ] T10.4 Melhorias opcionais (só com pedido)

---

## Diário

<!-- Uma linha por tarefa concluída: AAAA-MM-DD | Tn.n | o que fez | resultado da verificação -->
2026-11-13 | (preparação) | Porte antigo arquivado em `_backup\porte_antigo_2026-11-13.zip`. Ferramentas criadas e testadas; fases 1 e 2 já executadas uma vez durante a preparação (dados/ e referencia/ existem). | extração SUCESSO; 1250 funções exportadas; fila 931
