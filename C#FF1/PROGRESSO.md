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
- [x] T4.6 Primeira função (reset_game_vars) — restaurada em 2026-11-14 (a linha foi apagada por engano no commit c63ba7b)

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
- F5.2 Divisão e limitadores: tabela UNR, divisão RTPT, limitadores com seus bits de FLAG e bit de resumo; acessores de registradores corrigidos para permitir compilar e validar o GTE. `dotnet build` sem avisos/erros; `dotnet test` 24 aprovados.
- F5.3 Comandos: MVMVA, RTPT, NCLIP, OP, SQR e GPF implementados; oito vetores prescritos aprovados. `dotnet build` 0 avisos/erros; `dotnet test` 32 aprovados.
- F5.4 Ponte Ghidra: funções `setCopReg`, `getCopReg`, acesso aos controles e despacho de comandos COP2 em `GhidraGte.cs`. Teste da ponte aprovado.

- [x] T5.2 Divisão e limitadores
- [x] T5.3 Comandos (8 vetores de teste)
- [x] T5.4 Ponte com o C do Ghidra

## Fase 6 — Interpretador (`docs/fases/FASE_6_INTERPRETADOR.md`)
- [x] T6.1 Esqueleto, ALU e laço
- [x] T6.2 Leituras e escritas
- [x] T6.3 Saltos e desvios
- [x] T6.4 Multiplicação e divisão
- [x] T6.5 COP0, COP2, SYSCALL, BREAK, BIOS
- [x] T6.6 Interceptação do Despacho
- [x] T6.7 Teste com o GAME.EXE real
- [x] T6.8 Medir a velocidade

## Fase 7 — Plataforma (`docs/fases/FASE_7_PLATAFORMA.md`)
- [x] T7.1 Interface com a janela e relógio virtual
- [x] T7.2 Roteador de hardware
- [x] T7.3 Memória e textos
- [x] T7.4 sprintf
- [x] T7.5 rand, srand, __main
- [x] T7.6 Eventos, seções críticas, callbacks
- [x] T7.7 VSync e fim de quadro
- [x] T7.8 Contadores (RCnt)
- [x] T7.9 Janela com Raylib
- [x] T7.10 Controle
- [x] T7.11 Imagem do CD e trilhas
- [x] T7.12 ISO9660
- [x] T7.13 API do CD
- [x] T7.14 Música CD-DA
- [x] T7.15 VRAM, estado, leitor de OT
- [x] T7.16 Retângulos e sprites
- [x] T7.17 Triângulos e quadriláteros
- [x] T7.18 Polígonos texturizados
- [x] T7.19 Semitransparência e máscara
- [x] T7.20 Linhas
- [x] T7.21 Transferências de imagem
- [x] T7.22 Ambientes, sincronização, exibição
- [x] T7.23 Conferência visual
- [x] T7.24 Funções de primitivas (portar)
- [x] T7.25 InitGeom e geometria
- [x] T7.26 Arquivos do cartão
- [x] T7.27 Funções do cartão
- [x] T7.28 Registradores e DMA do SPU
- [x] T7.29 Vozes: ADPCM e pitch
- [x] T7.30 ADSR, KON/KOFF
- [x] T7.31 Mistura e saída de áudio
- [x] T7.32 SPU com a biblioteca original
- [x] T7.33 Float
- [x] T7.34 Pontes Spu*
- [x] T7.35 Todas as 108 funções existem

## Fase 8 — Primeira execução (`docs/fases/FASE_8_PRIMEIRA_EXECUCAO.md`)
- [x] T8.1 Opções e boot
- [x] T8.2 Rastro para depuração
- [x] T8.3 M1: 300 quadros sem janela
- [x] T8.5 M2: primeira imagem
- [x] T8.6 M3: menus, controle, fase 1, som
- [x] T8.7 Gravar/reproduzir entrada (determinismo)
- [x] T8.8 Verificador por função
- [x] T8.9 Comparação de quadros
- [x] T8.10 Registrar o estado

## Fase 9 — Porte das funções (`docs/fases/FASE_9_PORTE_DAS_FUNCOES.md`)
Progresso real: `python -I "C#FF1\ferramentas\fila.py" status`
- [x] T9.0 longjmp atravessando o interpretador (antes da ordem 347)
- [x] T9.1 Base híbrida: 97/190 funções N00 portadas (porte sequencial encerrado em 2026-11-16)
- [ ] T9.2 Níveis 1–4 — EM ANDAMENTO: porte sequencial retomado a pedido do usuário em 2026-11-17; lotes 2–8 (ordens 11–15, 123–389) portados e verificados; N00 concluído em 190/190; N01 em 199/201; fila: VERIFICADO 303, FEITO 86, PENDENTE 542, BLOQUEADO 0
- T9.3–T9.5: continuam adiadas até o fim da T9.2

## Fase 10 — Launcher e recursos de PC (`docs/fases/FASE_10_FINALIZACAO.md`)
- [x] T10.1 Fundação: configuração persistente e fluxo launcher → jogo
- [x] T10.2 Interface visual inspirada em Fighting Force 1
- [x] T10.3 Configuração de controles dos jogadores 1 e 2
- [x] T10.4 Configuração de vídeo e apresentação
- [x] T10.5 Perfis, cartões e segurança dos saves
- [x] T10.6 Tela e diagnóstico de jogo online
- [x] T10.7 Protótipo online determinístico com atraso de entrada
- [x] T10.8 Integração, acessibilidade e testes completos
- [x] T10.9 Corrigir retorno das opções, legibilidade e upscale para 1080p/4K
- [x] T10.10 Resolução interna experimental com VRAM ampliada de apresentação
- [x] T10.11 Estabilizar resolução interna no jogo real e medir 1x–4x
- [x] T10.12 Criar ponte de apresentação GPU com fallback seguro
- [x] T10.13 Catálogo e substituição opcional de texturas HD externas
- [x] T10.14 Acabamento, comparação longa e limite documentado para retomar a Fase 9

## Futuro — Porte integral e modo nativo
- T9.2–T9.5, boot nativo e remoção do interpretador permanecem planejados, mas não bloqueiam a fase 10.

---

## Diário

<!-- Uma linha por tarefa concluída: AAAA-MM-DD | Tn.n | o que fez | resultado da verificação -->
2026-11-13 | (preparação) | Porte antigo arquivado em `_backup\porte_antigo_2026-11-13.zip`. Ferramentas criadas e testadas; fases 1 e 2 já executadas uma vez durante a preparação (dados/ e referencia/ existem). | extração SUCESSO; 1250 funções exportadas; fila 931
2026-11-14 | T5.2 | Corrigidos os acessores dos registradores GTE e implementados divisão UNR, limitadores e FLAG. | `dotnet build` 0 avisos/erros; `dotnet test` 24 aprovados
2026-11-14 | T5.3 | Implementados MVMVA, RTPT, NCLIP, OP, SQR e GPF, com os oito vetores documentados. | `dotnet build` 0 avisos/erros; `dotnet test` 32 aprovados
2026-11-14 | T5.4 | Criada a ponte com os nomes usados pelo C do Ghidra e verificado acesso ao registrador COP2 9 (IR1). | `dotnet build` 0 avisos/erros; `dotnet test` 33 aprovados
2026-11-14 | T6.1 | Criados o interpretador MIPS inicial, operações ALU, JR com delay slot, chamada e laço de execução; testes de retorno e aritmética. | `dotnet build` 0 erros; `dotnet test` 36 aprovados
2026-11-14 | T6.2 | Implementadas leituras/escritas MIPS, incluindo LB/LBU e operações desalinhadas LWL/LWR/SWL/SWR, com testes prescritos. | `dotnet build` 0 avisos/erros; `dotnet test` 39 aprovados
2026-11-14 | T6.3 | Implementados J/JAL/JALR, desvios condicionais e REGIMM, preservando execução dos delay slots; verificados laço e chamada. | `dotnet build` 0 avisos/erros; `dotnet test` 41 aprovados
2026-11-14 | T6.4 | Implementados MULT/MULTU, DIV/DIVU e transferências MFHI/MTHI/MFLO/MTLO; verificados quociente, resto, divisão por zero e HI/LO. | `dotnet build` 0 avisos/erros; `dotnet test` 45 aprovados
2026-11-14 | T6.5 | Implementados COP0, COP2 (incluindo CFC2/CTC2 com índice de controle +32), SYSCALL, BREAK, BIOS e LWC2/SWC2. | `dotnet build` 0 avisos/erros; `dotnet test` 50 aprovados
2026-11-14 | T6.6 | Interceptadas chamadas J/JAL/JR/JALR para versões C#, com argumentos, preservação de registradores e fallback MIPS ao desligar o despacho. | `dotnet build` 0 avisos/erros; `dotnet test` 51 aprovados
2026-11-14 | T6.7 | Carregado o GAME.EXE real; rand/srand e reset_game_vars executados com os valores de referência. | `dotnet build` 0 avisos/erros; `dotnet test` 53 aprovados
2026-11-14 | T6.8 | Medido o laço de 10 milhões: 84,39 milhões de instruções/s em Release, acima do mínimo de 30 milhões. | teste explícito aprovado; 40.000.005 instruções
2026-11-14 | T7.1 | Criados IJanela, JanelaNula e Plataforma com relógio virtual em ciclos de CPU. | `dotnet build` da solução: 0 erros (8 avisos CS8981 preexistentes)
2026-11-14 | T7.2 | Criado o roteador de hardware para SPU/DMA4, registradores de interrupção e DPCR/DICR, com fallback de log. | `dotnet build` 0 avisos/erros; `dotnet test` 54 aprovados
2026-11-14 | T7.3 | Implementadas funções de memória e texto PsyQ; assinaturas/retornos divergentes seguem os C de referência, com a decisão registrada em BLOQUEIOS.md. | `dotnet build` 0 avisos/erros; `dotnet test` 60 aprovados
2026-11-14 | T7.4 | Implementado `sprintf` com formatos, argumentos via Despacho e comportamento da referência para especificadores desconhecidos; divergência documentada em BLOQUEIOS.md. | `dotnet build` 0 erros (8 avisos CS8981 preexistentes); `dotnet test` 62 aprovados
2026-11-14 | T7.5 | Portados `rand`, `srand` e `__main`; validada a sequência de semente 1 diretamente e via interceptação do interpretador. | `dotnet build` 0 erros (8 avisos CS8981 preexistentes); `dotnet test` 64 aprovados
2026-11-14 | T7.6 | Implementados eventos, callback de evento, seção crítica, logging PsyQ e HLEs de PC/cache; assinaturas dos stubs documentadas. | `dotnet build` 0 erros (4 avisos CS8981 preexistentes); `dotnet test` 65 aprovados
2026-11-14 | T7.7 | Implementados VBlank temporizado, contagem em RAM, modos de VSync, callback e conexão com os ciclos MIPS; criados pontos de extensão para GPU, controles e áudio. | `dotnet build` 0 erros (8 avisos CS8981 preexistentes); `dotnet test` 67 aprovados
2026-11-14 | T7.8 | Implementados RCnt 0–2 e contador virtual de VBlank, com alvo, escala por modo e pausa/retomada. | `dotnet build` 0 erros (8 avisos CS8981 preexistentes); `dotnet test` 69 aprovados
2026-11-14 | T7.9 | Criada a janela Raylib redimensionável, conversão de VRAM 15/24 bits e modo `--teste-janela`; usuário confirmou visualmente as três faixas. | `dotnet build` 0 avisos/erros; `dotnet test` 69 aprovados; confirmação visual recebida
2026-11-14 | T7.10 | Implementados buffers PAD por VBlank, início/parada, detecção da porta desconectada e leitura de teclado/controles Raylib. | `dotnet build` 0 erros (8 avisos CS8981 preexistentes); `dotnet test` 71 aprovados
2026-11-14 | T7.11 | Implementada leitura de setores MODE2/2352, tabela baseada no cue e tamanhos das trilhas, conversões LBA/MSF e BCD. | `dotnet build` 0 erros (4 avisos CS8981 preexistentes); `dotnet test` 73 aprovados
2026-11-14 | T7.12 | Criado o índice ISO9660 recursivo com caminhos normalizados; conferidos 217 arquivos, GAME.EXE e cinco entradas do manifesto. | `dotnet build` 0 avisos/erros; `dotnet test` 75 aprovados
2026-11-14 | T7.13 | Implementados HLEs de busca/leitura de arquivos e setores, controle de unidade, TOC, volumes e sincronização; registrada a trilha 1 em `loc[1]`. | `dotnet build` 0 erros (8 avisos CS8981 preexistentes); `dotnet test` 79 aprovados
2026-11-14 | T7.14 | Implementado streaming CD-DA por setores e fração, matriz de volumes, pausa/retomada, AutoPause e avanço de faixa; `CdGetlocP` usa a posição musical. | `dotnet build` 0 erros (8 avisos CS8981 preexistentes); `dotnet test` 82 aprovados
2026-11-14 | T7.15 | Implementados VRAM 1024×512, estado GPU por GP0 E1–E6, preenchimento 0x02 e execução de ordering tables. | `dotnet build` 0 erros (8 avisos CS8981 preexistentes); `dotnet test` 84 aprovados
2026-11-14 | T7.16 | Implementados retângulos sólidos e sprites 4/8/15 bits, incluindo CLUT, janela, transparência de texel zero e modulação. | `dotnet build` 0 avisos/erros; `dotnet test` 88 aprovados
2026-11-14 | T7.17 | Implementados triângulos/quadriláteros sólidos e Gouraud com amostragem no centro, borda superior-esquerda e interpolação. | `dotnet build` 0 avisos/erros; `dotnet test` 91 aprovados
2026-11-14 | T7.18 | Implementados polígonos texturizados com interpolação UV e atualização do texpage pelo UV1. | `dotnet build` 0 avisos/erros; `dotnet test` 92 aprovados
2026-11-14 | T7.19 | Aplicados os quatro modos de semitransparência e as regras E6 de teste/força do bit de máscara. | `dotnet build` 0 avisos/erros; `dotnet test` 96 aprovados
2026-11-14 | T7.20 | Implementadas linhas sólidas/Gouraud e polilinhas com Bresenham, marcador de fim e extremos inclusivos. | `dotnet build` 0 avisos/erros; `dotnet test` 100 aprovados
2026-11-14 | T7.21 | Implementadas transferências RAM↔VRAM, Clear/MoveImage e GP0 0x80/0xA0; retorno especial de MoveImage documentado conforme o C. | `dotnet build` 0 avisos/erros; `dotnet test` 105 aprovados
2026-11-14 | T7.22 | Implementados ambientes DRAWENV/DISPENV, sincronização/callbacks, primitivas, reset gráfico e controle de exibição; isolado o registro de callback no teste. | `dotnet build` 0 avisos/erros; `dotnet test` 110 aprovados
2026-11-14 | T7.23 | Criado `--teste-gpu` com quadrilátero Gouraud, sprite e linha; captura local confirmou as três primitivas e levou a textura-fonte para fora da área exibida. | `dotnet build` 0 avisos/erros; `dotnet test` 110 aprovados; janela Raylib capturada e inspecionada (confirmação humana indisponível)
2026-11-14 | T7.24 | Portadas 19 funções PsyQ de primitivas, ambientes, textura e CLUT; todas comparadas com a versão MIPS em testes diferenciais. A subtração de `get_mode` foi validada como unsigned pelo binário. | `dotnet build` 0 erros (4 avisos CS8981 preexistentes); `dotnet test` 137 aprovados
2026-11-14 | T7.25 | Implementado `InitGeom`, portadas cinco funções de geometria e corrigida a ponte GTE para índices diretos/deslocados e controles; testes diferenciais confirmaram a escala observada em `VectorNormalS`. | `dotnet build` 0 avisos/erros; `dotnet test` 145 aprovados
2026-11-14 | T7.26 | Implementados arquivos do cartão `bu00:`/`bu10:`, descritores, eventos, leitura/escrita, formatação, exclusão e listagem `DIRENTRY`. | `dotnet build` 0 avisos/erros; `dotnet test` 146 aprovados
2026-11-14 | T7.27 | Implementados os stubs do cartão e eventos por porta; o chamador `test_cards` confirma as quatro specs abertas em `0x8006B050`. | `dotnet build` 0 avisos/erros; `dotnet test` 147 aprovados
2026-11-14 | T7.28 | Implementados registradores SPU, RAM/FIFO de 512 KB e DMA4 bidirecional, com roteamento de hardware. | `dotnet build` 0 avisos/erros; `dotnet test` 151 aprovados
2026-11-14 | T7.29 | Criadas as 24 vozes com decodificação ADPCM, histórico de predição, avanço fracionário por pitch e marcação de ENDX. | `dotnet build` 0 avisos/erros; `dotnet test` 154 aprovados
2026-11-14 | T7.30 | Integrados envelopes ADSR, leitura do volume atual e registradores KON/KOFF para iniciar e liberar vozes. | `dotnet build` 0 avisos/erros; `dotnet test` 155 aprovados
2026-11-14 | T7.31 | Implementadas mistura das vozes e do CD-DA e saída estéreo Raylib; usuário confirmou que ouviu a faixa 2. | `dotnet build` 0 avisos/erros; `dotnet test` 156 aprovados; `--teste-som` executado por 10 segundos e audível
2026-11-14 | T7.32 | Executada a SpuInit original do GAME.EXE com o Roteador instalado; verificado timeout de 5 s e ausência de leituras de hardware não tratadas. | teste dedicado aprovado em 47 ms; `dotnet build` 0 avisos/erros; `dotnet test` 157 aprovados
2026-11-14 | T7.33 | Implementadas `__addsf3`, `__divsf3`, `__fixsfsi` e `__floatsisf` com os endereços PsyQ verificados. | teste dos quatro vetores aprovado; `dotnet build` 0 avisos/erros; `dotnet test` 158 aprovados
2026-11-14 | T7.34 | Criadas pontes para as 15 funções `Spu*`, encaminhando parâmetros e retornos às rotinas MIPS originais; `SpuInit` testada pela ponte. | teste aprovado sem exceção; `dotnet build` 0 avisos/erros; `dotnet test` 159 aprovados
2026-11-14 | T7.35 | Verificadas por reflexão as 108 funções únicas da coluna `chama_biblioteca`; excluídas apenas `setjmp` e `longjmp` da busca de métodos. | teste aprovado; `dotnet build` 0 avisos/erros; `dotnet test` 160 aprovados
2026-11-14 | T4.6 | Linha restaurada (sumiu sem motivo registrado no commit c63ba7b). reset_game_vars traduzida em src/FF1.Game/Funcoes/N00/F_80014498_reset_game_vars.cs; feito também o item 4 da T6.7 (teste GAME_EXE_reset_game_vars_CSharp_igual_ao_original: RAM do C# idêntica à do MIPS original). | fila.py conferir OK; concluir → FEITO 1; dotnet build 0 avisos/erros; dotnet test 161 aprovados
2026-11-14 | T8.1 | Implementadas opções de linha de comando e Boot do GAME.EXE, seleção de funções C# do jogo e limite de quadros por VBlank. O rastro detalhado fica para T8.2. | `dotnet build` 0 avisos/erros; `dotnet test` 161 aprovados
2026-11-14 | T8.2 | Adicionados rastros circulares de 64 PCs e 32 chamadas JAL/JALR e logging de cada acesso de hardware sob `--log-hardware`. | teste da instrução inválida aprovado; `dotnet build` 0 avisos/erros
2026-11-14 | T8.3 | O modo sem janela executou 300 quadros; abriu `\FRONT\ENGLISH.WAD;1` e `\SOUND\SAMPSFE.WAD;1`. | última linha `Fim: 300 quadros`; saída 0; 4 avisos distintos (BIOS A(39), BIOS A(28), leitura e escrita em 0x1F801014)
2026-11-14 | T8.5 | A janela do jogo foi confirmada pelo usuário; o log registrou o carregamento de `TITLE.WAD`, chamadas a `PutDispEnv` e `DrawOTag`, e atualização da VRAM. Corrigido também o evento de conclusão do DMA4/SPU que prendia o boot. | usuário confirmou a janela com o jogo rodando; `dotnet build` 0 avisos/erros; `dotnet test` 162 aprovados
2026-11-14 | T8.6 | Confirmados Start, menu, seleção, fase 1, combate e áudio; demonstração repetida por três ciclos sem travar nem fechar. Separadas as posições de leitura de dados e CD-DA para corrigir o fechamento ao voltar ao título. | `dotnet test` 164 aprovados; build Release 0 avisos/erros; reteste manual confirmado pelo usuário
2026-11-14 | T8.7 | Gravação/reprodução de entrada (`--gravar-entrada`, `--entrada`) e `--hash-quadros` (FNV-1a sem a pilha). Usuário gravou `roteiros/fase1.txt` (2694 mudanças; START no quadro 14339, seleção do personagem e fase 1). | 2×3000 quadros com `fase1.txt`: hashes idênticos; 2×41400 quadros (roteiro inteiro, com carga da fase): idênticos; build Release 0 avisos/erros
2026-11-14 | T8.8 | `Verificador.cs` (intercepta `Mips.ChamarCSharp`, roda original MIPS e C# a partir do mesmo estado, compara RAM/scratchpad/GTE/retorno ignorando a pilha temporária; jogo segue com o resultado original), `Gte.Salvar/Restaurar`, `--verificar`/`--verificar-feitas` no Boot. PUREZA.tsv: 459 puras, 472 impuras. | `--verificar 80014498` em 3000 quadros: iguais=2, diferentes=0; com 0x180→0x181: diferentes=2 e `RAM 0x800B4360: original=80 C#=81` no log; estrago desfeito; build Release 0 avisos/erros
2026-11-14 | T8.9 | Opção `--relogio-por-quadro` (`Plataforma.Ciclos` = Quadros×564480; `QuadroSemVSync` só após 50 milhões de instruções) e `ferramentas/comparar_quadros.ps1` (referência com `--sem-csharp-do-jogo` × C# ligado ou `-Ligar LISTA`; mostra o primeiro quadro diferente). Bisseção não foi necessária (só `reset_game_vars` portada). | 3000 quadros de `fase1.txt`: `IGUAIS` (todas e `-Ligar 80014498`); com 0x180→0x181: `DIFERENTE no quadro 22`; estrago desfeito; 167 testes aprovados; build Release 0 avisos/erros
2026-11-14 | T8.10 | Registrados em `01_FATOS_VERIFICADOS.md` (seção 7): nenhuma HLE nova na fase 8 (107 `[Ps1]` = 108 − 15 `Spu*` em MIPS − setjmp/longjmp + 16 internas); ordem dos arquivos até STAGE11; `CdGetToc(0x80094948)` e música por `CdControlB(3, toc+trilha*4)`: título = trilha 24, fase 1 = trilha 22; `InitPAD` em `0x80094748`/`0x80094770` (0x22 bytes). | a seção tem as 4 informações, cada uma com prova (log de 41400 quadros de `fase1.txt` e C de referência)
2026-11-14 | T9.0 | `Mips.Executar` conta a profundidade e, só no nível mais externo (nível local, porque o filtro `when` roda antes dos `finally` internos), captura `SaltoLongoException`, põe buffer/valor em a0/a1 e continua no `longjmp` original (0x8006DD8C). Portadas `FUN_80056ecc` (N00) e `FUN_8005f5ac` (N01; `longjmp` → `throw new SaltoLongoException(0x80094298, 0)`; gotos para dentro de bloco viraram `bool`). Em vez de um roteiro de game over, criado `roteiros/reset.txt` (26000 quadros de `fase1.txt` + SELECT+START por 120 quadros na fase 1), que dispara o longjmp desta função. | `reset.txt`: log `longjmp(0x80094298, 0) do C# capturado`, volta ao título (`TITLE.WAD`, trilha 24) e segue para as demonstrações sem erro; `comparar_quadros.ps1 -Roteiro reset.txt -Quadros 29000`: IGUAIS; `fase1.txt` 3000: IGUAIS; CONFERÊNCIA OK nas duas; 167 testes; build 0 avisos/erros
2026-11-14 | T9.1 (lote 1) | Portadas e VERIFICADO 10 funções do N00 (`80010028`–`800104B4`: pilha de matrizes e rotações do GTE com tabela em `0x80087640` e matriz temporária no scratchpad `0x1F8003E0`); `reset_game_vars` marcada VERIFICADO. As 3 funções "de entrada" (`800101CC`, `8001033C`, `800104A0`) caem dentro da seguinte no assembly; o C repete o corpo. Larguras do scratchpad conferidas no assembly (ver 01_FATOS). | CONFERÊNCIA OK nas 10; verificador: iguais=3, diferentes=0 em cada; `comparar_quadros.ps1`: IGUAIS (3000); build 0 avisos/erros; fila N00: 13/190
2026-11-14 | T9.1 (lote 2) | Criado `ferramentas/desmontar.py` a pedido do usuário (desmontador MIPS só leitura; `--acessos` mostra loads/stores com o endereço final). Portadas e VERIFICADO 10 funções do N00 (`80010F94`–`80011D9C`), entre elas `8001100c`/`800112a4` (assembly escrito à mão: o aviso "instruction overlaps" é desvio para delay slot, já refletido no C) e `80011a50` (lê valores desalinhados byte a byte). BLOQUEADAS `80010B18` e `80011594` (`in_at`). | CONFERÊNCIA OK nas 10; verificador: iguais=3, diferentes=0 em cada (`800112a4` só é chamada no modo demonstração: `demo.txt`, 20000 quadros); `comparar_quadros.ps1`: IGUAIS (3000); build 0 avisos/erros; fila N00: 22/190, 2 bloqueadas
2026-11-14 | T9.1 (lote 3) | Portadas 10 funções do N00 (`80011E28`–`800121A8`): encadeamento em listas de desenho, teste de visibilidade com o GTE, troca de bytes, cópia, carga de matriz, projeção de ponto e pacote de retângulo. Escalas de ponteiro de `80012190`/`800121A8` e a função vazia `80011FEC` conferidas com `desmontar.py`. 8 VERIFICADO; `80011FEC` e `80012190` ficam FEITO (não são chamadas em `fase1.txt` 3000/41400 quadros nem em `demo.txt` 20000). | CONFERÊNCIA OK nas 10; verificador: iguais=3, diferentes=0 nas 8 chamadas; `comparar_quadros.ps1`: IGUAIS (3000); build 0 avisos/erros; fila N00: 32/190
2026-11-14 | T9.1 (tradutor) | Criado `ferramentas/traduzir.py` (rascunho C# a partir do C do Ghidra, sobre o pycparser instalado com autorização do usuário) e `docs/05_TRADUTOR.md` (decisão, alternativas pesquisadas, riscos, uso, validação); `desmontar.py` ganhou `listar()`. Validação nas 33 funções já portadas: o verificador pegou um erro de largura do tradutor (`_DAT_1f8003ec`), corrigido. A comparação longa achou um VBlank forçado no carregamento da fase (`0x800172FC`): `--hash-quadros` passa a gravar `FORCADO` nesses quadros (01_FATOS). | 33 CONFERÊNCIA OK; verificador 535 iguais, 0 diferentes; `comparar_quadros`: IGUAIS em 3000 e 41400 (`fase1.txt`) e 29000 (`reset.txt`); 167 testes; build 0 avisos/erros
2026-11-14 | T9.1 (lote 4) | Primeiro lote com o tradutor: 20 funções do N00 (`80012240`–`8001697C`: pacotes de sprite/retângulo da GPU, divisão/atan e raiz inteira, inicialização de personagens, alocação em `g_weapons`). 18 rascunhos sem REVISAR; resolvidos à mão o tipo de `DAT_8008d4b0` em `80012390` (assembly) e o operador vírgula de `80013848`. A revisão achou 4 erros do tradutor, corrigidos (05_TRADUTOR, seção 7). 19 VERIFICADO; `800124A0` fica FEITO (não chamada). | CONFERÊNCIA OK nas 20; verificador (41400 quadros, até 10 chamadas): 0 diferentes; `comparar_quadros`: IGUAIS em 3000 e 41400 (`fase1.txt`) e 29000 (`reset.txt`); build 0 avisos/erros
2026-11-14 | T9.1 (plano) | Combinado com o usuário: antes de afrouxar a revisão manual, criar `ferramentas/conferir_traducao.py` e rodá-lo em "modo sombra" por 2–3 lotes; automatizar só após 2 lotes seguidos sem achado exclusivo da revisão manual. Próxima sessão começa por aqui (`docs/05_TRADUTOR.md`, seção 9). | plano registrado em 05_TRADUTOR e FASE_9
2026-11-14 | T9.1 (conferidor) | Criado `ferramentas/conferir_traducao.py` a pedido do usuário (compara o `.c` com o `.cs` comando a comando: controle, largura/sinal/quantidade dos acessos, escala de ponteiro, Quadro, Despacho, chamadas, comparações, deslocamentos de bits, casts, divisão; endereços fixos contra o assembly). Documentado em 05_TRADUTOR 9.1, regra 7 e FASE_9. | 53 funções feitas: 0 ERRO (7 AVISO legítimos, 10 LER de divisão); 18/18 erros plantados em cópias acusados
2026-11-14 | T9.1 (lote 5) | 20 funções do N00 (`80018670`–`8002C454`) em modo sombra (tradutor gera, conferidor aponta, revisão manual completa). 5 operadores vírgula e 2 goto para dentro de bloco (`8001F230`) reescritos à mão. Achados só da revisão manual: estrutura na pilha fora do Quadro (`8001A3F8`, `8001F004`; corrigido também em `80013848`, já VERIFICADO), escala de `&DAT_8009ec70` fora do cabeçalho (`8001F004`), `undefined2 != -1` precisa de S16 (`800196A4`). Achados só da verificação (comparar_quadros 41400): 4º argumento em `a3` não passado no Despacho (`8001A3F8`) e escala de `&g_chars` (`8001F230`). Cada achado virou correção no tradutor e regra no conferidor (05_TRADUTOR seções 7 e 9.2); falsos positivos do conferidor corrigidos. Critério para afrouxar a revisão NÃO cumprido: próximo lote continua em modo sombra. 13 VERIFICADO; `80023C80`, `800292A4`, `8002A154`, `8002AD7C`, `8002B150`, `8002C2E4`, `8002C454` ficam FEITO (não chamadas em `fase1.txt` 41400 nem `demo.txt` 20000). | CONFERÊNCIA OK nas 20 e em 80013848; conferidor 0 ERRO nas 73 feitas, 24/24 erros plantados; verificador (até 10 chamadas): 0 diferentes; comparar_quadros: IGUAIS em 3000 e 41400 (`fase1.txt`) e 29000 (`reset.txt`); build 0 avisos/erros; 167 testes; fila N00: 72/190
2026-11-14 | T9.1 (comparar_quadros) | A pedido do usuário, `comparar_quadros.ps1` ganhou `-Lote` (fase1.txt 41400 + reset.txt 29000 em paralelo, cada execução na sua pasta) e cache da referência sem C# (chave: DLLs menos FF1.Game.dll, GAME.EXE, roteiro, quadros; `-SemCache` força). Documentado em 05_TRADUTOR seção 5, FASE_9 passo 8 e regra 7. | `-Lote`: IGUAIS nos dois; 237 s sem cache e 203 s com cache (antes ~10–11 min); erro de `&g_chars` plantado: DIFERENTE no quadro 7894 com a referência do cache; desfeito: IGUAIS
2026-11-15 | T9.1 (verificação e correções) | Concluída e verificada `800406C4`; a comparação global revelou e corrigiu erros preexistentes em `8003BB1C` (laço extra), `8003D370` (quatro bytes omitidos) e `80030FAC` (largura e escrita de volta do índice), todos conferidos contra C/assembly. | build Release 0 avisos/erros; 167 testes; diferenciais sem diferenças nas funções chamadas; `fase1.txt` 41400 e `reset.txt` 29000: IGUAIS; fila N00: 86/190
2026-11-15 | T9.1 (integração e fluxo) | Integradas 11 funções entregues pelos sub-lotes 2 e 3; substituído o lote de 100 por micro-rodadas de 16–30 funções, até três trabalhadoras, fila exclusiva da coordenadora e verificações de quadros centralizadas depois do merge. Nenhuma função nova foi iniciada. | 167 testes aprovados; verificador das 11: 0 diferenças; `fase1.txt` 41400 e `reset.txt` 29000: IGUAIS; fila N00: 97/190
2026-11-16 | roteiro | Porte sequencial pausado em 97/190 no N00. A fase 10 seguirá na `main`, com launcher pré-jogo, controles, vídeo, saves e online. Somente os portes de funções feitos sob demanda usarão uma branch separada. | documentação atualizada; nenhuma alteração em `src/` e nenhuma função iniciada
2026-11-16 | T10.1 | Criados configuração JSON versionada por usuário, gravação atômica, preservação de arquivo corrompido, `--sem-launcher` e o fluxo interativo launcher → `Boot.Rodar`; modos automatizados ignoram o launcher. | build Release 0 avisos/erros; 171 testes aprovados; execução `--sem-janela --quadros 1` encerrou sem abrir janela
2026-11-16 | T10.2 | Launcher Raylib redesenhado com identidade urbana industrial, fundo original gerado para o projeto, menu responsivo, painéis contextuais, navegação por mouse/teclado/gamepad, foco visível, animação curta e movimento reduzido. | build Release 0 avisos/erros; capturas verificadas em 1280×720, 1600×900 e 1920×1080; nenhum texto cortado na inspeção visual
2026-11-16 | T10.3 | Perfis persistentes independentes para P1/P2, seleção automática/teclado/gamepad, remapeamento dos 16 botões PS1, analógico com zona morta, conflitos, restauração padrão, conexão dinâmica e editor visual com máscara em tempo real. | build Release 0 avisos/erros; 174 testes aprovados; captura do editor em 1280×720 inspecionada sem sobreposição ou texto cortado
2026-11-16 | T10.4 | Configuração persistente de janela/tela cheia/sem borda, monitor, resolução de saída, FPS/VSync, escala inteira, proporção 4:3/esticada e filtro nearest/bilinear aplicada ao renderizador. | build Release 0 avisos/erros; 177 testes aprovados; captura 1280×720 inspecionada; padrão preserva 4:3 e nearest
2026-11-16 | T10.5 | Raiz de cartões injetável, perfil ativo persistente, cartões por porta e operações seguras de criar, duplicar, importar e exportar, com confirmação e backup antes de sobrescrever. | build Release 0 avisos/erros; 179 testes aprovados, incluindo pasta temporária, cópia, ZIP, bloqueio de travessia e compatibilidade dos cartões existentes
2026-11-16 | T10.6 | Tela online experimental com nome, papel hospedar/entrar, endereço, porta, atraso, estado e teste TCP somente sob comando, com validação, timeout e cancelamento. | build Release 0 avisos/erros; 184 testes aprovados, incluindo conexão local e cancelamento; visitar a tela não abre conexão
2026-11-16 | T10.7 | Protótipo UDP ponto a ponto com handshake de jogo/versão/configuração, sincronização inicial, lockstep com atraso, quadro, confirmação, retransmissão, hash, detecção explícita de dessincronização e encerramento. | build Release 0 avisos/erros; 189 testes aprovados; duas instâncias locais concluíram roteiro de 100 quadros com hashes iguais sob perda/reordenação simuladas
2026-11-16 | T10.8 | Integrados launcher → jogo → retorno, diagnóstico, mensagens de falha e acessibilidade com escala, alto contraste, movimento reduzido e navegação sem mouse; documentação e captura final atualizadas. | build Release 0 avisos/erros; 192 testes aprovados; `fase1` 41.400 e `reset` 29.000 quadros iguais ao MIPS puro; captura final 1280×720 inspecionada
2026-11-16 | T10.9 | Corrigido o reaproveitamento do ESC da subtela que fechava o launcher, ampliados e clareados os textos pequenos e adicionado upscale bicúbico por shader como opção para 1080p/4K, preservando nearest/bilinear e a VRAM nativa. | build Release 0 avisos/erros; 194 testes aprovados; execução de 3.000 quadros concluída; comparação de 3.000 quadros igual ao MIPS puro; shader compilado e capturas 1280×720/1920×1080 inspecionadas
2026-11-16 | T10.10 | Desativado o fechamento global por ESC do Raylib e criada resolução interna experimental 1x–4x com VRAM de apresentação ampliada, rasterização subpixel de polígonos/Gouraud/texturas/retângulos, espelhamento de linhas, limpezas e transferências, mantendo a VRAM PS1 canônica. | build Release 0 avisos/erros; 197 testes aprovados; execução real de 3.000 quadros em 2x concluída; hashes 1x/2x iguais nos 3.000 quadros; captura sintética 4x inspecionada
2026-11-16 | T10.11 | Estabilizada a resolução interna no jogo real: captura determinística por quadro, caminho de captura independente do diretório alterado pelo Raylib e descarte somente da saída de áudio em automação acelerada para impedir saturação da fila; título e demonstração 3D foram inspecionados em 2x. | build Release 0 avisos/erros; 198 testes aprovados; comparação de 3.000 quadros igual ao MIPS puro; 19.000 quadros reais sem travamento; desempenho em 600 quadros: 1x 252,6 FPS, 2x 197,3 FPS, 3x 105,4 FPS e 4x 61,5 FPS
2026-11-16 | T10.12 | Criada ponte GPU experimental 2x/3x com registro de triângulos/estado GP0 e shader 4/8/15-bit; a reprodução parcial de comandos foi retirada da saída após revelar perda em telas estáticas, mantendo a apresentação ampliada fiel como fallback. Corrigido depois o encaminhamento de alta resolução/GPU pela `JanelaComRoteiro`, que escondia essas extensões no jogo real. | build Release 0 avisos/erros; testes de encaminhamento e comandos; captura real de 3.000 quadros inspecionada sem perda; RAM/VRAM canônica preservada
2026-11-16 | T10.13 | Implementados catálogo por SHA-256 e PNG original, substituições externas por hash, pasta persistente/CLI, cache por revisão de transferência e amostragem da textura externa dentro da rasterização ampliada para preservar ordem GP0; 1x e VRAM canônica continuam originais. | build Release 0 avisos/erros; 205 testes aprovados; catálogo real gerou 24 páginas em 600 quadros; PNG exportado inspecionado; substituição real carregada; 3.000 quadros iguais ao MIPS puro
2026-11-16 | T10.14 | Adicionado FXAA opcional, inspecionada captura 3D real em 2x após 19.000 quadros e documentado o limite: modelos, perspectiva, interpolação, iluminação e memória nativa exigem portar as funções produtoras dos dados pela Fase 9. Corrigido o registro histórico: as métricas da T10.11 eram fallback porque a janela de roteiro ocultava a alta resolução; medições válidas posteriores são 2x ~81,1 FPS e 2x+FXAA 78,3 FPS em 600 quadros. | build Release 0 avisos/erros; 206 testes aprovados; `fase1.txt` 41.400 e `reset.txt` 29.000 quadros iguais ao MIPS puro; 2x+FXAA completou 19.000 quadros sem travar
2026-11-17 | T9.2 (lote 1) | Porte sequencial retomado a pedido do usuário: 20 funções do N00 (ordens 99–118, 0x80047434–0x80052744) geradas pelo tradutor e revisadas contra C/assembly. Resolvidos o operador vírgula de `80048CFC`/`8004C4A4`, o `goto` para dentro de bloco de `8004C9B0` (trocado por bool) e a leitura de 2 bytes de `DAT_800802d0` (escala ×2 confirmada no assembly) em `8004F520`. 14 VERIFICADO; `8004C464`, `8004C4A4`, `80051E14` e `8005205C` ficam FEITO (não chamadas em `fase1.txt` 41400 nem `demo.txt` 20000). | CONFERÊNCIA OK nas 20; conferidor 0 ERRO (avisos legítimos de vírgula/goto e de escala/cast em `8004F520`); verificador iguais=3, diferentes=0 nas 14 chamadas; `comparar_quadros -Lote` IGUAIS (41400 e 29000); build 0 avisos/erros; 206 testes aprovados; fila N00: 117/190
2026-11-17 | T9.2 (lote 2) | 149 funções novas: N00 restante (ordens 11–15, bloqueadas por `in_at`/artefato do Ghidra) e N01 ordens 123–292, traduzidas pelo tradutor e revisadas contra o C/assembly. Decisões: `80011594` usa `U32(U32(0x8008D494))` (o assembly lê `*DAT_8008d494`, um ponteiro para a matriz) e grava os dois shorts de UV nas words 7 e 9 do pacote (offsets 28/36), não em 7*2/9*2; `8001060C` fica em `S32(U32(0x8008D494))` porque `S32(endereço)` já desreferencia (o assembly usa uma indireção, `lw t8, 0x0(t8)` de gp+8); argumentos "sobrando" de `80042848`/`800428EC`/`80044CD4`/`800454E0`/`80046EF0`/`80047108` vão em a0, como no assembly; `80047600` monta a0..a3 em expressão de atribuição; acesso parcial (S16) preservado; `// conferir-ignora` justificado em `80047174` (0x800B4348) e `80047600` (0x800B4434/0x800B443C), cujos C usam `(&DAT_x)[i]` = base efetiva + 2i. Diferença de método: o VBlank forçado do carregamento dependia da cobertura do porte — cada VBlank artificial incrementa 0x8008CAE8 e roda o callback de VSync do jogo, então a 50 milhões de instruções a referência tinha 1 VBlank a mais que o C# e toda a RAM divergia a partir do quadro 16600 (bisseção a 17000: só as 144 antigas ou só as 149 novas ainda forçavam o quadro e batiam; as 293 não forçavam). `Mips.LimiteRelogioPorQuadro` passou a 1 bilhão: nenhum dos dois lados força VBlank e a comparação vira estrita (sem quadro `FORCADO`). Lição: `CONFERÊNCIA OK` + build 0 erros não provam equivalência; o verificador e a bisseção de quadros são o portão. | CONFERÊNCIA OK nas 149; verificador 28 puras iguais=3, diferentes=0; `comparar_quadros -Lote` IGUAIS em 41400 e 29000 sem nenhum quadro forçado; build 0 avisos/erros; 206 testes aprovados; fila: VERIFICADO 293, FEITO 0, PENDENTE 638, BLOQUEADO 0
2026-11-17 | T9.2 (lote 3) | 15 funções novas do N01 (ordens 293–307, 0x800476E8–0x80056A3C), traduzidas pelo tradutor e revisadas contra C/assembly. Decisões: `800569BC` chama `FUN_80067640` sem argumento no C, mas o `jal` em 800569C4 não escreve a0, então passa o a0 vivo (`Cpu.R[Cpu.A0]`); `8004FA10` usa `Quadro(32)` para o vetor local passado a `FUN_8004F980` e mantém cada divisão antes do `trap` na ordem do C; `800489F4` teve o rótulo `LAB_80048CAC` convertido em ramo else com `// conferir-ignora` justificado; `80056A18` seleciona a tabela de reverb por nível com `U32(Enderecos.g_level)` embutido em cada comparação (variável local fazia o conferidor contar leitura sem par) e usa `Quadro(0x14)` para o parâmetro de `SpuSetReverbModeParam`; `80055B68` mantém o único `while` com atribuição na condição para preservar a ordem de curto-circuito; `800568C8` lê o byte `0x80093D6E` (acesso parcial do dword 0x80093D6C); índices de personagem escritos como `(i * 0x3d) * 4` para casar com o C. 6 VERIFICADO pelo verificador; `8004CFE4`, `8004FA10`, `800523C8`, `800523F8` e `80055B68` ficam FEITO (0 chamadas em `fase1.txt` 3000 quadros). | CONFERÊNCIA OK nas 15 (uma ATENÇÃO só de cast em `800569BC`); verificador 6 funções iguais=3, diferentes=0; `comparar_quadros -Lote` IGUAIS (41400 e 29000); build 0 avisos/erros; fila: VERIFICADO 299, FEITO 9, PENDENTE 623, BLOQUEADO 0
2026-11-17 | T9.2 (lote 4) | 12 funções novas do N01 (ordens 308–319, 0x80056F08–0x8005B404), traduzidas pelo tradutor e revisadas contra C/assembly. Decisões: onde o C omite argumentos que o assembly carrega em a0 (`80058D9C`, `8005AB18`, `8005AD54`, `8005AE3C`, `8005B178`, `8005B350`, `8005B404`), o valor vai no próprio `if` por atribuição (`(sVar = S16(...)) != 0`), porque carregar para uma variável antes do `if` quebra o pareamento de leituras do conferidor; `8005AE3C` tem estrutura na pilha (`auStack_20[8]` + `local_18` + `local_14`) que `FUN_800120bc` preenche por `param_4[0..3]` (sw em sp+0x18/sp+0x1C): os 0x20 bytes vão inteiros para o `Quadro` e são lidos/gravados por endereço, como manda a regra da seção 7 do 05_TRADUTOR; o `conferir_traducao` acusa essas 3 posições como leitura/escrita sem par (o C as vê como variáveis e não modela o alias escrito pela chamada) — modo sombra, fila.py conferir OK, verificador 3/3 e quadros IGUAIS confirmam o comportamento; o 3º argumento 0x88 de `FUN_80012594` foi omitido porque o C# (e o C) declaram só 2 parâmetros; `80056F08`/`80056F94` leem o byte `0x80093D6E` (`U8`, acesso parcial de DAT_80093d6c); `8005AB84` usa `S16(0x800B4342/0x800B434A)` para DAT_800b4340._2_2_/DAT_800b4348._2_2_. 3 VERIFICADO pelo verificador; os outros 9 ficam FEITO (0 chamadas em `fase1.txt` 3000 quadros). | CONFERÊNCIA OK nas 12 no fila.py; conferidor sem ERRO em 11 e com ERRO de acesso legítimo só em `8005AE3C` (limitação do modo sombra acima); verificador 3 funções iguais=3, diferentes=0; `comparar_quadros -Lote` IGUAIS (41400 e 29000); build 0 avisos/erros; fila: VERIFICADO 302, FEITO 18, PENDENTE 611, BLOQUEADO 0
2026-11-17 | T9.2 (lote 5) | 15 funções novas do N01 (ordens 320–334, 0x8005B4F8–0x8005C2F0), traduzidas pelo tradutor e revisadas contra C/assembly. Decisões: `8005B4F8`/`8005B598`/`8005B71C`/`8005C0E8` repetem o padrão de argumentos omitidos (atribuição no `if`); `8005B684`/`8005B7AC`/`8005B844`/`8005BA28`/`8005BBAC` têm estrutura na pilha que `FUN_800120bc` preenche por `param_4[0..3]` — o `Quadro` passou a cobrir o quadro inteiro (0x28/0x30 bytes, `addiu sp,sp,-N`) com a estrutura no deslocamento real (sp+0x10..), como na regra da seção 7 do 05_TRADUTOR; o tradutor acusava `Quadro(8)` e local_10/local_18 isolados, o que lia lixo; `8005B844` tem divisões por 0x270 (constante, sem trap); `8005BA28` e `8005C2F0` chamam FUN_800122e0/80012240/800121a8 com a2/a3 vindos dos registradores (a2 = local_18, a3 = iVar1 ou (0x10-iVar2)*0x421), documentados no cabeçalho porque o C os omite e as callees C# declaram 4 parâmetros; o operador vírgula de `8005BA28` (atribuição dentro do `&&`) virou `if` aninhado após testar local_14, preservando ordem e curto-circuito; `8005BFF4` lê DAT_80093dd0 como meia-palavra (`lhu` em 8005C070, conforme o `(ushort)` do C). 0 VERIFICADO novo pelo verificador: as 15 ficam FEITO com 0 chamadas em `fase1.txt` 3000 quadros (o TSV só traz 8004CFE4/8004FA10 com 0). | CONFERÊNCIA OK nas 15 no fila.py; conferidor sem ERRO em 6 e com ERRO de acesso legítimo só nas que usam o Quadro (limitação do modo sombra já documentada no lote 4); `comparar_quadros -Lote` IGUAIS (41400 e 29000); build 0 avisos/erros; fila: VERIFICADO 302, FEITO 33, PENDENTE 596, BLOQUEADO 0
2026-11-17 | T9.2 (lote 6) | 24 funções novas do N01 (ordens 335–359, 0x8005C480–0x8006351C), traduzidas pelo tradutor e revisadas contra C/assembly. Decisões: `800614F4` é o padrão Quadro da seção 7 com o vetor de entrada em sp+0x10, a saída do RotTrans em sp+0x18 e a flag em sp+0x28 (Quadro(72)) — as leituras da pilha que o RotTrans escreve são a limitação sombra já documentada; `8006159C`/`800616DC`/`80061B7C`/`80061C68`/`80061D0C`/`8006351C` montam o retângulo em sp+0x10 e chamam FUN_80012594/FUN_80012390 com 3 argumentos no C, mas as portadas declaram 2 (a2 = 0 no assembly); `80061800` tinha operador vírgula com atribuição morta (iVar2) e `goto` para dentro do laço — o C# não compila goto para dentro de bloco (CS0159), então virou a flag `forcarCorpo` no for interno, e DAT_800940d4 (fora do cabeçalho do .c) é indexado em words nas duas bases confirmadas no assembly (s5 = 0x800940D4 para a leitura, s4 = 0x800940D8 para a gravação); `80062AB4`/`80063100`/`8006351C` escrevem na OT pelo cursor DAT_8008d4b0 (+0x24 G4, +0x18 F4, +0x28 pacote) com FUN_80011e28/80011e40 em DAT_8008d4b4 + 0x1ffc, e as divisões já vêm com os traps do C; `800611F8` também já trazia os traps de divisão e a escala de 0x800b8938 justificada no cabeçalho. Nenhuma dessas é chamada em `fase1.txt` 3000 quadros (0 verificações), então ficam FEITO; o verificador confirmou `8005C2F0` (lote 5), que vira VERIFICADO. | CONFERÊNCIA OK nas 24 no fila.py; conferidor sem ERRO em 18 e com ERRO [acesso] legítimo só nas que leem a pilha escrita por chamada (limitação do modo sombra documentada); verificador: `8005C2F0` 3/3 iguais, 0 diferentes; `comparar_quadros -Lote` IGUAIS (41400 e 29000); build 0 avisos/erros; fila: VERIFICADO 303, FEITO 56, PENDENTE 572, BLOQUEADO 0
2026-11-17 | T9.2 (lote 7) | 19 funções novas do N01 (ordens 360–378, 0x80064638–0x80066D14), traduzidas pelo tradutor e revisadas contra C/assembly. Decisões: `80064638` só enfileira bytes mortos de argumentos e chama FUN_80064620 (callee vazio de 8 bytes) — a portada chama sem argumentos e ignora 0x4/0xF/0x11/0x16 com `// conferir-ignora`; `8006471C` grava a cor de fundo com lbu (o cabeçalho do .c diz 2 bytes, mas o assembly lê 1); `80064D34` monta Quadro(96) com os quatro vetores projetados em sp+0x10/0x20/0x30/0x40 e lê x/y com lhu (o `local_50 [2]` do C virou a menção "[2]" no cabeçalho para a checagem de constantes); `80065274`/`800655C0`/`80066160` usam a posição animada de 0x8008D490 (lhu + sll 16/sra 21) e as condições com lw + blez — o tradutor gerou comparação sem sinal em `800655C0` e `800664F0` e as duas foram corrigidas para `0 < (S32(D4D0) + -N)`, pois blez é com sinal; `800655C0`/`800664F0`/`8006686C` também tiveram os campos Y trocados de `(short)U32` para aritmética `U16` (lhu); `80065B3C` lê a tabela de 0x800802D0 com lh (índice D490 >> 5), a metade alta 0x80093B9A com lh e usa Quadro(128) com projeções em sp+0x18/28/38/48; `80066ACC`/`80066D14` são o alocador de sprites na grade 0x80094208 (lhu/sh por linha, bitmap 0xE1140, memset) e terminam em laço infinito com FUN_80061120 quando não há espaço — resto do laço preservado como no C; `80066A44` passa o dfe por parâmetro para SetDrawMode e enfileira em DAT_8008D4B4 + param_2*4. Nenhuma dessas é chamada em `fase1.txt` 3000 quadros (0 verificações novas), então ficam FEITO. | CONFERÊNCIA OK nas 19 no fila.py; conferidor sem ERRO exceto os casos de pilha escrita por chamada já documentados (`80064D34`, `80065B3C` — limitação do modo sombra); verificador: 0 diferenças em todas as 12 funções verificadas; `comparar_quadros -Lote` IGUAIS (41400 e 29000); build 0 erros; fila: VERIFICADO 303, FEITO 75, PENDENTE 553, BLOQUEADO 0
2026-11-17 | T9.2 (lote 8) | 11 funções novas do N01 (ordens 379–389, 0x80067284–0x8006BF14), traduzidas pelo tradutor e revisadas contra C/assembly. Decisões: `80067820` reescreve o operador vírgula do C (`CdControlB(1,...), (local_10[0]&0x40)==0`) como chamada seguida de `if`, e a chamada `FUN_80067670()` sem argumentos no C recebe `(DAT_80093BB0, current_track)` recuperados do assembly (a0 = lw 0x6724(gp), a1 continua em a1), com as leituras dentro do próprio `if` para o conferidor parear; `800678E8`/`80067908` são invólucros diretos; `80067B8C` chama FUN_80010b18 com os registradores vivos (a0..a2), como no caso de `800569BC`; `8006A1B4` usa Quadro(64) com o vetor em sp+0x10 e a saída do VectorNormalS em sp+0x20 (as leituras dessa pilha são a limitação sombra) e deslocamento aritmético (sra 8006A218) em uVar7; `8006B710`/`8006B9D0` usam sprintf/erase e FUN_8006b77c (a3=0x2000 não é lido, então 3 argumentos); `8006B9D0` copia os 4 bytes de 0x000E2F40..43 com lbu; `8006BF14` converte a string com lbu → `(byte)cVar2` e avança 2 bytes no destino. ERRO importante: `80067554` estava com Quadro(4), mas o frame é 56 bytes e o buffer do CdSearchFile fica em sp+0x10 — o CdSearchFile escrevia sobre a pilha viva do chamador e a comparação divergia no quadro 2 (bisseção com `-Ligar`: só `80067554` reproduzia); corrigido para Quadro(56) com buffer em +0x10 e tamanho em +0x14. Nenhuma das 11 aparece chamada no verificador (0 verificações), então ficam FEITO. | CONFERÊNCIA OK nas 11 no fila.py; conferidor com ERRO [acesso] legítimo só nas leituras de pilha escrita por chamada (limitação do modo sombra); verificador: 0 diferenças; `comparar_quadros -Lote` IGUAIS (41400 e 29000) após a correção; build 0 erros; fila: VERIFICADO 303, FEITO 86, PENDENTE 542, BLOQUEADO 0
