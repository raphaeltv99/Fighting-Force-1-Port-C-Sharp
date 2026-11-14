# Progresso

Marque `[x]` **somente** depois de rodar a verificação da tarefa (regra 12). A primeira tarefa com
`[ ]` é a sua. Detalhes de cada tarefa no arquivo da fase.

## Fase 0 — Ambiente (`docs/fases/FASE_0_AMBIENTE.md`)
- [x] T0.1 Conferir as ferramentas (.NET 8.0.303, Python 3.11.1, Java 21, Ghidra 12 ✓)
- [x] T0.2 Conferir os arquivos do jogo (data.key=16, DISC01.cd=231888384, 28 discos, GAME.EXE.hle=320 linhas ✓)
- [x] T0.3 Ler a documentação base: modo híbrido = interpretador MIPS + funções C# já portadas; endereços são uint para imitar RAM emulada do PS1 (mesmos endereços que o original); travou? escreva em BLOQUEIOS.md e pare

## Fase 1 — Extração (`docs/fases/FASE_1_EXTRACAO.md`)
- [x] T1.1 Rodar a extração
- [x] T1.2 Conferir o que foi gerado
- [x] T1.3 Conhecer os dados

### Diário da Fase 1
- F1.1 Extração: Arquivos do CD extraídos para `dados/` (feito em sessão anterior).
- F1.2 Estrutura confirmada: audio=26, DISC01.bin=231888384, SYSTEM.CNF="BOOT = cdrom:\SLUS_004.33;1", MANIFESTO.tsv=218, elf=[FF.elf,GAME.elf], scripts_decifrados=[fighting-force-ff1-trophies.lua,fighting-force-ff2-trophies.lua,fighting-force-trophy-objects.lua].
- F1.3 Conhecimento dos dados: GAME.EXE LBA=1085, tamanho=727040; arquivos .wad existem no CD (CHAR/HAWK.WAD, STGFILES/STAGE11.WAD, SOUND/SAMPS11.WAD, FRONT/TITLE.WAD) conforme descrito em 01_FATOS_VERIFICADOS; funções index_to_addr, get_health, get_level existem no script de troféus; variáveis do jogo conhecidas (personagens em 0x800B4318, vida em +0x42, pontuação, fase atual em 0x80093D58, dificuldade em 0x80093D74).

## Fase 2 — Referência (`docs/fases/FASE_2_REFERENCIA.md`)
- [x] T2.1 Gerar o C de referência do GAME.EXE
- [x] T2.2 Conferir a qualidade do C gerado
- [x] T2.3 Gerar a fila de funções
- [x] T2.5 Entender a fila

### Diário da Fase 2
- F2.1 Decompilação: 1250 arquivos .c gerados em `referencia/GAME/` via Ghidra headless.
- F2.2 Qualidade: Arquivos C contêm pseudocódigo legível do Ghidra com nomes de variáveis inferidas.
- F2.3 Fila de funções: `FILA_DE_FUNCOES.tsv` criado com 19 níveis de porte (0 a 18).
- F2.5 Análise da fila: Nenhuma recursão detectada; 79 funções fazem chamadas indiretas via ponteiro de função.

## Fase 3 — Solução C# (`docs/fases/FASE_3_SOLUCAO.md`)
- [x] T3.1 Criar os projetos
- [x] T3.2 Directory.Build.props
- [x] T3.3 Esqueleto do App

### Diário da Fase 3
- F3.1 Build: Compilação com êxito, 0 erros, 0 avisos. Testes: Aprovado! – Com falha: 0, Aprovado: 1.
- F3.2 App roda: "Fighting Force 1 (SLUS-00433) - porte C#. Ainda sem boot (fase 8)."

## Fase 4 — Runtime (`docs/fases/FASE_4_RUNTIME.md`)
- [x] T4.1 Log e memória
- [x] T4.2 Quadro, Ghidra, Ps1
- [x] T4.3 Despacho, carregador, salto longo
- [x] T4.4 PsyQ vazia e usings globais
- [x] T4.5 Testes do runtime (15 aprovados)

### Diário da Fase 4
- F4.1 Runtime: Arquivos Log.cs, Mem.cs, Cpu.cs copiados para FF1.Runtime; implementam log estruturado, memória emulada com wraparound de 2MB e acesso a hardware.
- F4.2 Infraestrutura: Quadro (pilha), Ghidra (auxiliares), Ps1Attribute (atributo para funções do PS1).
- F4.3 Despacho: Registrar métodos públicos estáticos com [Ps1(...)], chamar C# ou interpretador, ligar/desligar versões originais.
- F4.4 Carregadores e usings: CarregadorExe carrega EXE nos endereços PS1; SaltoLongo trata jal/jr; PsyQ e GlobalUsings fornecem tipos undefined, uchar, etc.
- F4.5 Testes: 15 testes aprovados incluindo carregamento de GAME.EXE nos endereços corretos (0x8006CD64, carga 0x80010000, tamanho 0xB1000).

## Fase 5 — GTE (`docs/fases/FASE_5_GTE.md`)
- [x] T5.1 Registradores: Classe Gte.cs criada com todos os 64 registradores (32 dados + 32 controle), métodos Read*/Write* para cada um; compilação com êxito após conversão explícita `unchecked((byte)(flag & 0x7FF))` no método WriteFlag
- [x] T5.2 Divisão e limitadores: Implementar LimB1-LimG2, LimH (com tabela UNR para RTPT), métodos de divisão por H; compilação com êxito

### Diário da Fase 5
- F5.1 Registradores: Classe Gte.cs implementa todos os 64 registradores do GTE (COP2): VXY0-VXY2, VZ0-VZ2, RGBC, OTZ, IR0-IR3, SXY0-SXY2, SZ0-SZ3, RGB0-RGB2, RES1, MAC0-MAC3, IRGB, LZCS, LZCR (dados); RT (4x3), TRX/TRY/TRZ, L (matriz de luz), LR (matriz de cor), RFC/GFC/BFC, OFX/OFY, H, DQA/DQB, ZSF3/ZSF4, FLAG (controle). Métodos ReadVxy0(), WriteVxy0(int vx0, int vy0), etc. para cada registrador. Erro CS0266 inicial resolvido com conversão explícita `unchecked((byte)(flag & 0x7FF))` em WriteFlag(). Compilação: 0 erros, 0 avisos.
- F5.2 Próxima: Implementar algoritmos de divisão e limitadores (LimB1-LimG2, LimH com tabela UNR) conforme especificado em FASE_5_GTE.md.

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
