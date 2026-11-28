# Fatos verificados

- Fase 5 T5.2 (2026-11-13): Implementados métodos de limitadores e tabela UNR no coprocessador GTE:
  * Tabela UNR: Array de 257 entradas para divisão rápida no comando RTPT, com fórmula UNR[i] = max(0, (0x40000 / (i + 0x100) + 1) / 2 - 0x101).
  * Métodos de limitadores:
    - LimB1/2/3: Aplicam limites ao registrador IR1/2/3 conforme bit lm do FLAG (lm=1: faixa 0..0x7FFF; lm=0: faixa -0x8000..0x7FFF).
    - LimC1/2/3: Limitadores para cores R/G/B, faixa 0..0xFF.
    - LimD: Limitador para SZ3 e OTZ, faixa 0..0xFFFF.
    - LimE: Limitador para resultados de divisão, faixa 0..0x1FFFF (máximo 65535).
    - LimG1/2: Limitadores para SX2/SY2, faixa -0x400..0x3FF.
    - LimH: Limitador para IR0, faixa 0..0x1000.
  * Método DividirRTPT: Realiza divisão no comando RTPT usando tabela UNR quando H < SZ3*2; caso contrário retorna 0x1FFFF. Implementação simplificada em C# (algoritmo original complexo).
  * Compilação final após adição dos limitadores: 0 erros, alguns avisos CS8981 sobre nomes de tipos em caixa baixa.


Tudo aqui foi conferido em 2026-11-13 lendo os arquivos. Cada fato tem a **prova** (de onde veio).
Use estes fatos à vontade. Para acrescentar um fato novo, use a seção do fim e **sempre** coloque a prova.

---

## 1. Arquivos da versão Steam

| Arquivo | O que é | Prova |
|---|---|---|
| `game/ff1_v3/DISC.cd` | arquivo `.cue` **cifrado** (texto) | decifrado começa com `FILE "DISC01.cd" BINARY` |
| `game/ff1_v3/DISC01.cd` | trilha 1 do CD, dados, MODE2/2352, **cifrada** | decifrado: setor 16 contém `CD001` e `PLAYSTATION` |
| `game/ff1_v3/DISC02.cd` … `DISC27.cd` | trilhas 2–27, **áudio CD-DA** (música), cifradas | `.cue`: `TRACK nn AUDIO` |
| `data.key` (raiz) | chave de 16 bytes: `70 FB CC 8E 35 A8 0B 66 C0 83 50 E1 8F 42 4D 8B` | leitura direta |
| `game/ff1_v3/GAME.EXE.hle`, `FF.EXE.hle` | **texto**: mapa `ENDERECO=nome` das funções de biblioteca PsyQ (320 e 166 linhas) | leitura direta |
| `scripts/*.lua` | scripts do emulador da Steam ("syrup"). `ff1-addr.lua` tem endereços úteis | leitura direta |
| `scripts/*.els` | scripts Lua **cifrados** com a mesma chave; o de troféus tem nomes de funções originais | decifrado em `dados/scripts_decifrados/` |
| `libmipsaot-SLUS00433_*.dll` | o MIPS recompilado para x64 pelo emulador da Steam. **Não usamos mais** (o `GAME.EXE` original é melhor) | — |
| `fighting-force.exe`, `pancake_libretro.dll` | emulador/launcher da Steam. Não é o jogo. | `config.ini`: `core = pancake_libretro` |

### Cifra

XOR simples: `decifrado[N] = cifrado[N] XOR chave[N % 16]`, N = posição do byte no arquivo
(começando em 0). A mesma regra vale para todos os `.cd` e `.els`.
Prova: ao decifrar `DISC.cd` sai um `.cue` legível; `DISC01.cd` sai com o padrão de sincronismo
`00 FF FF FF FF FF FF FF FF FF FF 00` no início de cada setor.

### Formato da trilha de dados (DISC01)

- Setor bruto = 2352 bytes. Dados do usuário = 2048 bytes começando no **byte 24** do setor
  (MODE2 Form1: 12 de sincronismo + 4 de cabeçalho + 8 de subcabeçalho).
- Sistema de arquivos ISO9660. Primary Volume Descriptor no setor (LBA) 16.
- 217 arquivos. A lista completa com LBA, tamanho e MD5 fica em `dados/MANIFESTO.tsv` (fase 1).

### Áudio (DISC02–DISC27)

PCM cru: 16 bits com sinal, estéreo, 44100 Hz, little-endian, sem cabeçalho. Cada arquivo tem
2 segundos (150 setores de 2352 bytes) de silêncio no início (`INDEX 00 00:00:00`, `INDEX 01 00:02:00`).

---

## 2. Conteúdo do CD (resumo)

| Caminho no CD | Conteúdo |
|---|---|
| `SYSTEM.CNF` | `BOOT = cdrom:\SLUS_004.33;1`, `TCB = 4`, `EVENT = 10`, `STACK = 801ffff0` |
| `SLUS_004.33` | carregador inicial (24 KB) |
| `FF.EXE` | toca os vídeos `LOGO.FMV` e `FFNEW7.FMV` e depois carrega `cdrom:\GAME.EXE;1` |
| `GAME.EXE` | **o jogo inteiro** (menus, fases, tudo). É o que portamos. |
| `CHAR/*.WAD` | personagens: `HAWK.WAD`, `HAWK2.WAD`, `MACE.WAD`, `SMASHER.WAD`, `ALANA.WAD`, `CHARSnn.WAD` por fase |
| `STGFILES/STAGEnn.WAD` | cenários das fases (`nn` = fase e sub-fase, ex. `11`, `32A`); `STAGEFE.WAD` = front-end |
| `MODFILES/MODELSnn.WAD` | modelos/objetos por fase |
| `SOUND/SAMPSnn.WAD` | sons por fase; `SAMPS.WAD` e `SAMPSFE.WAD` gerais/front-end |
| `AID/LEVnn.MVS`, `AII/LEVnn.INT` | dados por fase (provavelmente roteiros/IA; **não confirmado**) |
| `CUTFILES/` | cenas (modelos e cenários) |
| `FRONT/` | telas: `TITLE.WAD`, `LOADING.WAD`, `MEMCARD.WAD`, `CREDITS.WAD`, idiomas `ENGLISH/FRENCH/GERMAN.WAD` |
| `DEMOS/000.DEM`–`003.DEM` | gravações do modo demonstração |
| `CONTENTS.DAT`, `MENU.FF` | dados do front-end (formato não analisado) |
| `G3/`, `KAIN2/`, `TOMB3/`, `MOVIES/` | **demos de outros jogos** (Gex 3, Kain 2, Tomb Raider 3, trailers). Ignorar. |

O `GAME.EXE` contém os nomes desses arquivos como texto (ex. `\CHAR\HAWK.WAD;1`). Prova: busca de
strings no `GAME.EXE`.

---

## 3. Executáveis (formato PS-X EXE)

Cabeçalho de 0x800 bytes; o código começa no byte 0x800 do arquivo.

| Arquivo | MD5 | Entrada (pc0) | Carrega em | Tamanho do código |
|---|---|---|---|---|
| `GAME.EXE` | `710d16162394c279cc45496a09bf8523` | `0x8006CD64` (`start`) | `0x80010000` | `0xB1000` |
| `FF.EXE` | `99ee15a99a5324de28ae6e2ef130110f` | `0x80010EE4` | `0x80010000` | `0xA5000` |
| `SLUS_004.33` | `3601e52cb4625a30c7a4588d1e2a89e9` | `0x801FBF00` | `0x801F8000` | `0x5800` |

Campos do cabeçalho: `pc0` no offset 0x10, `gp0` 0x14 (é 0 nos três), `t_addr` 0x18, `t_size` 0x1C,
`s_addr` (pilha) 0x30. Prova: leitura dos bytes.

### Mapa de memória do GAME.EXE

| Faixa | O que é | Prova |
|---|---|---|
| `0x80010000`–`0x8007A0D4` | código (1250 funções) | última função do Ghidra: `_SN_write` em `0x8007A0B4` (24 bytes) |
| `0x8007A0D4`–`0x80093F40` | dados inicializados (tabelas, textos) | fim do código / início do BSS |
| `0x80093F40`–`0x800C0D68` | BSS (variáveis zeradas pelo `start`) | código de `start` (0x8006CD64) |
| `0x800C0D6C`– … | heap (`InitHeap(0x800C0D6C, tamanho)`) | código de `start` |
| `0x801FFFF0` | topo da pilha | `SYSTEM.CNF` e cabeçalho do EXE |
| `0x1F800000`–`0x1F8003FF` | scratchpad (1 KB de RAM rápida); o jogo usa ex. `0x1F8003E0`–`0x1F8003F0` | `_DAT_1f8003ec` no C do Ghidra |
| `0x1F801000`–`0x1F802FFF` | registradores de hardware (GPU, SPU, CD, timers…) | padrão do PS1 |

- **Registrador gp do GAME.EXE = `0x8008D48C`.** Prova: `start` faz `lui gp,0x8009` /
  `addiu gp,gp,-0x2B74` em `0x8006CDE4`. Para o FF.EXE: `0x800302F0` (mesmo método, em `0x80010EE4`).
- `start` zera o BSS, chama `InitHeap` e depois chama `main` (`0x80015C6C`).

---

## 4. Funções (resultado da fase 2)

- GAME.EXE: **1250 funções**. **319** são de biblioteca PsyQ (nomeadas pelo `GAME.EXE.hle`),
  **931** são do jogo. Tamanho total do código do jogo: 367.656 bytes.
- FF.EXE: 287 funções (166 de biblioteca).
- Fila de porte: 19 níveis (0 a 18); nenhuma recursão detectada pelas chamadas diretas.
- **79 funções** fazem chamadas indiretas (ponteiro de função). Exemplo: tabela de funções em
  `0x8007A0CC` (`PTR_FUN_8007a0cc`) indexada por `DAT_800b434c`.
- 19 funções do jogo usam o GTE diretamente (`setCopReg`/`getCopReg`/`copFunction` no C).
- O jogo chama **108 funções de biblioteca diferentes** (lista em `docs/fases/FASE_7_PLATAFORMA.md`).

### Nomes originais conhecidos (todos estão em `ferramentas/simbolos_jogo.txt`)

| Endereço | Nome | Fonte |
|---|---|---|
| `0x80015C6C` | `main` | chamada por `start` |
| `0x80014498` | `reset_game_vars` | `ff1-addr.lua` |
| `0x8005F558` | `get_pad_data_nt` | `ff1-addr.lua` |
| `0x8006BB44` | `test_cards` (Memory Card!) | `ff1-addr.lua` |
| `0x8004B1F4`* | `make_baddie` (cria inimigo, retorna índice) | script de troféus |
| `0x8001F468` | `object_damage_player` (a0 atacante, a1 alvo, a2 tipo de arma) | script de troféus |
| `0x8001FF08` | `brk_handler_car` | script de troféus |
| `0x80031F64` | `damage_enemies` | script de troféus |
| `0x8005EA10`* | `refresh_score` (a0 jogador, a1 pontuação) | script de troféus |
| `0x80030DBC` | `trg_handler_instoken` | script de troféus |
| `0x8001C4F0`* | `do_detect_sub` | script de troféus |
| `0x80019C9C`* | `weap_enemy` | script de troféus |
| `0x80015720` | `do_cutscene` (a0 = número da cena) | script de troféus |
| `0x800690D8` | `do_memorycard_load` | script de troféus |
| `0x8005A280` | `run_end_credits` | script de troféus |
| `0x80029684` | `char_fall_sfx` (a0 = índice do personagem) | script de troféus |
| `0x800293D8` | `char_hit_sfx` (a0 = índice do personagem) | script de troféus |

`*` = o endereço é um ponto **dentro** da função; o nome é da função que o contém.

---

## 5. Estruturas e variáveis do jogo

| Endereço | Significado | Prova |
|---|---|---|
| `0x800B4318 + i*0xF4` | personagem `i` (bloco de 0xF4 = 244 bytes). `i = 0,1` são os jogadores; inimigos a partir de 2 | troféus `index_to_addr`; `reset_game_vars` percorre 8 blocos de 0xF4 |
| personagem `+0x42` (s16) | vida. Máximo = `0x17C` (380) | troféus `get_health`; cheat de vida infinita escreve `0x017C` em `0x800B435A` |
| personagem `+0xF0` (u32) | ponteiro para o nome (texto) | troféus `get_name` |
| `0x800B4396` (u8) | índice da arma equipada do jogador 1 (`0xFF` = nenhuma) | troféus `equipped_weapon` |
| `0x8009A3C8 + i*0x24` | tabela de armas/objetos (0x24 bytes cada); `+0` = tipo | troféus |
| tipos de arma | `0x01F3` revólver, `0x01FA` lança-foguetes, `0x020B` extintor, `0x0210` roda | troféus (`local ITEM`) |
| `0x80093D58` (u32) | fase atual (primeira = 0). Valor `0x19` tem tratamento especial em `main` | troféus `get_level`; C de `main` |
| `0x80093D74` (u8) | dificuldade: 0 fácil, 1 normal, 2 difícil | troféus |
| `0x80093D08` (u32, só o byte baixo) | ≠ 0 durante o modo demonstração | troféus |
| `0x80093BAC` | trilha de música atual | `ff1-addr.lua` |
| `0x80094748`, `0x80094770` | dados do controle 1 e 2 | `ff1-addr.lua` |
| `0x80092450`… | tabela de ponteiros para os textos do Memory Card | `fighting-force-hle.lua` |
| `0x800CDC84`–`0x800CDDAA` | variáveis do carregador (`load2_*`), na área do heap | `ff1-addr.lua` |

`reset_game_vars` (prova: o C) percorre os 8 primeiros personagens. Para cada um cujo s16 em
`+0x34` não é -1, escreve `+0x42 = 0x17C`, `+0x44 = 0x17C`, `+0x46 = 0x17C`, `+0x48 = 0x180` e zera
os bytes `+0x9D`, `+0x9E`, `+0x9F`. Também escreve 50000 em `0x800941B0` e `0x800941B4`.
(O ponteiro do C começa em `0x800B43B5` = base + 0x9D; os deslocamentos negativos levam aos campos acima.)

---

## 6. Ferramentas instaladas nesta máquina (verificado)

| Ferramenta | Versão / caminho |
|---|---|
| .NET SDK | 8.0.303 |
| Python | 3.11 (`python`) |
| Java (JDK) | 21 (Eclipse Adoptium), `JAVA_HOME` definido |
| Ghidra | 12.1.4 em `C:\Tools\ghidra_12.1.4_PUBLIC` (`GHIDRA_INSTALL_DIR`) |

Limitações descobertas:
- O servidor MCP **REA** neste Windows **não descompila MIPS** (o Ghidra dele só aceita PE e 6502).
  Por isso usamos o Ghidra direto, em modo headless, pelo `ferramentas/descompilar.ps1`.
- O Ghidra **não aceita `#` no caminho do projeto** (`C#FF1` tem `#`). O script já coloca o projeto
  do Ghidra em `%TEMP%\ff1_ghidra_projeto`.

---

## 7. Acrescentados durante o trabalho

- **Modelos e animação da primeira fase (T15.9).** O rastro nativo/MIPS identificou
  `STG1WALL.MOD` no slot `0x3C` e `PCARBOD1.MOD` no slot `0x6C` pelos ponteiros
  de modelo usados na chamada de `FUN_80010b18`. O `HAWK.ACH` traz 363 vértices,
  296 quadriláteros e 19 blocos associados a 20 juntas com a raiz. `FUN_80011a50`
  alimenta os 60 componentes da pose usados por `FUN_8001060c`, conferidos no MIPS.
  [Estruturas e provas](15_MODELOS_HD.md).

- **Sombra de contato e cor de modelo (T15.8).** `SHADOW.MOD` ocupa o slot `0x35C`,
  com ponteiro em `0x80082490`. `FUN_800593fc` configura a matriz da sombra e chama
  `FUN_80010b18`, que emite a primitiva na tabela de ordenação. No recorte 3998–4001
  da primeira fase, o GP0 recebeu oito quadriláteros `0x2F` da sombra, todos com página
  `0x4B` e CLUT `(64, 257)`. O rastro dos pacotes e o RGB modulado do jogador
  coincidiram no nativo e no MIPS. [Fontes e reprodução](15_SOMBRAS_ILUMINACAO.md).

- **SXY no caminho da geometria (T15.6).** `FUN_8001060c` grava as palavras SXY do RTPT no
  buffer de projeção e consulta os índices da face. `FUN_80010b18` copia as palavras inteiras
  para os pacotes de desenho. No VBlank 3980 do roteiro de auditoria, duas projeções válidas
  diferentes foram registradas para a palavra `005100D4`. O pacote GP0 não traz a identidade
  dessa emissão. Ver [referências, medidas e teste reduzido](15_ESTABILIDADE_GEOMETRICA.md).

- **Recortes de atlas (T15.4).** No porte nativo, no roteiro `auditoria_grafica.txt`, a página GP0
  254 com CLUT (0, 501) é compartilhada entre partes do carro e um objeto à direita. No quadro 4000,
  os recortes observados são distintos. Prova: rastro de XY/UV com `ferramentas/sondar_uv.ps1` e
  comparação de captura com uma sonda sintética. Ao limitar a sonda aos quatro recortes UV do carro,
  os 2.125 pixels do carro mudaram e a região protegida à direita teve zero diferenças.
  Ver [resultados da coleta](15_TEXTURAS_HD.md#sonda-limitada-ao-carro).

- Fase 9 T9.3 (2026-11-18, lote 50) — `80055574` forma o prazo com o contador signed +0x4A deslocado aritmeticamente por dois; negativos não podem usar divisão C# truncada para zero. `80055770` calcula o prazo das ações EA/EB com HP e HP máximo signed e, em EE com prazo vencido, trunca HP+32 para short antes de limitar ao máximo. Fontes: C/MIPS de ambas; encaminhadores 800553A4/80055528/80055918 preservam a0 (jals 800553D8/8005555C/8005594C). Os 624 casos dirigidos incluem contadores -32768/-5/-4/-1, HP+32 com overflow e prazo antes/igual/depois, comparando RAM e SP. `80067E20` mantém os três sprites de largura 128/128/64 e o polígono de 320×256 conforme o C; não está coberta por esses testes dirigidos de personagens.

- Fase 9 T9.3 (2026-11-18, lote 49) — Os encaminhadores `80053298/80053CA0/80053DD0` passam o slot em a0 para `80053558` (jals `0x800532A0/0x80053CD4/0x80053E04`). `80053E1C` desfaz os vínculos +0x7A/+0x78 mesmo com quadro ativo; `80053FC4` incrementa `80093D24` antes de testar quadro e HP, preserva os curto-circuitos de identidade das tabelas 80082A08/80082E8C/80083794/800849A4 e calcula o prazo com HP/HP máximo signed. Fontes: C de ambas as funções, rótulos 8005436C e instruções MIPS correspondentes. `80053A70` aceita IDs de arma 499–503 por comparação unsigned; `80055100/800551F0` preservam a ação em variável local antes das transições. Os 988 casos dirigidos comparam RAM e SP em C# direto/MIPS integral, cobrindo IDs limítrofes, vida -1/0/1/50/100, contador 32/33, prazos 999/1000/1001, cinco tabelas e vínculos; as tabelas de animação sintéticas não substituem os roteiros completos.

- Fase 9 T9.3 (2026-11-18, lote 48) — Os encaminhadores `8004D288/8004EC48/8004EC94/8004EF18/8004EF6C/8004F000/8004F038/80053278` preservam o slot em a0 para `80053558/8004F084` (jals `0x8004D2BC`, `0x8004EC7C`, `0x8004ECC8`, `0x8004EF4C`, `0x8004EFA0`, `0x8004F008`, `0x8004F06C`, `0x80053280`). `8004D2D4` compara a velocidade filtrada +0xDC nos limites -321/-320 e 256/257; os prazos e ações seguem os rótulos originais 8004D424/8004D500/8004D510/8004D518. `8004D914` passa quatro vetores contíguos para `8004D64C`, com XYZ em +0/+4/+8 e vetores separados por 0x10; o MIPS usa sp+0x20 até sp+0x58, preservados em Quadro(64). Os 1164 casos dirigidos comparam RAM e SP e incluem prazo 999/1000/1001, dois slots, quadros finais/ativos e flags de partículas; são fixtures sintéticas, não substitutos dos roteiros completos.

- Fase 9 T9.3 (2026-11-18, lote 47) — `80054598` escreve apenas o byte +0x81 do alvo (`sb` em `0x80054678/0x80054704`); `800547B8/80054900` leem vínculo -1 com sinal (`lb` em `0x80054808/0x80054950`). As chamadas de `800532B8` recebem o slot, não o ponteiro escalado; provas nos pares jal/delay slot `0x8005478C/90`, `0x80054828/2C` e `0x80054970/74`, e a0 preservado em `0x800548E0/0x80054A28`. Ponteiros de personagem usam passo 0xF4. Em `80054A40`, a flag +0x9C é alterada por byte (`lbu/sb` em `0x80054AAC/0x80054AB8`), independentemente do quadro final. Os 1296 casos dirigidos comparam RAM e SP em C# direto e MIPS integral, cobrindo seis identidades de tabela, quatro sementes, vínculos, quadros e flags, com asserções dos bytes vizinhos. As animações são sintéticas e não substituem os roteiros completos.

- Fase 9 T9.3 (2026-11-17, lote 46) — Os agarrões `8004CB88` e `8004CE48` escrevem apenas o byte +0x81 do alvo: `sb` em `0x8004CCB0/0x8004CF90`. Os registros de personagem usam passo 0xF4, inclusive nos ponteiros `g_chars` de `8004CE48/8004F084/80053558`. `8004CB88/8004CD5C` passam o índice do ator a `800532B8` (MIPS `0x8004CD30/0x8004CE24`); o chamado não usa a1. Os 648 casos diferenciais de três rotinas de agarrão preservam RAM e SP, variando slots, vínculo, distância, ângulo, quadro e os dois ramos do sorteio da IA.
- Fase 9 T9.3 (2026-11-17, lote 46) — Na seleção de personagens `8004FBCC`, os seis shorts com índices `-0xffffffff00000018` até `-0xffffffff00000013` do C são artefatos: o MIPS faz três `sw` em `0x8004FD88/0x8004FD8C/0x8004FD90`, nos deslocamentos -0x30/-0x2C/-0x28 relativos ao ponteiro de modelo. A tradução mantém essas três escritas de word; as constantes residuais do conferidor receberam justificativa específica, sem alterar a ferramenta. As chamadas de câmera em `8004FBCC/800524B0` usam ângulos signed (`lh` em `0x8005004C/0x8005005C/0x800525D4/0x800525E4`).
- Fase 9 T9.3 (2026-11-17, lote 46) — As tabelas de IA `80084F84/88/8C` não são inicializadas ao carregar apenas GAME.EXE: `8004C1CC` as preenche com contagem, lista de sorteio e lista de ações, após carregar o arquivo de fase (C, linhas 33–50). Os testes de agarrão inicialmente deixavam essas tabelas zeradas e 16 casos lançavam `DivideByZeroException` em `80048530`; a preparação passou a fornecer uma entrada sintética válida, mantendo todas as asserções e ampliando de 324 para 648 casos, todos aprovados. Isso não demonstra equivalência para tabelas inválidas nem altera a rotina do jogo.

- Fase 9 T9.2 (2026-11-17, lote 45) — `FUN_80023fd0` recebe X/Z e os repassa a `FUN_80019718`, embora o Ghidra não exponha parâmetros. Prova: `jal` em `0x80023FD8` não redefine a0/a1; os chamadores `0x800250D4/0x8002565C`, dentro de `80024008`, preparam as coordenadas nesses registradores. A assinatura C# agora recebe os dois inteiros explicitamente, sem depender de registradores antigos; 24 testes cobrem limites de coordenadas e altura signed em MIPS integral e C#.
- Fase 9 T9.2 (2026-11-17, lote 45) — `FUN_80024008` escreve somente o byte +0x81 do alvo nos três caminhos de agarrão: `sb` em `0x800266E4/0x80026BE0/0x80026D48`, sobre registros de 0xF4 bytes. As leituras de HP em `0x80024314/0x80026E4C/0x80026ED4/0x80027678` são `lh`, não unsigned. O lançamento relê X/Y/Z após `8001B9F4`, conforme `lw` em `0x80027480/0x80027490/0x800274A0` e escritas em `0x8002748C/0x8002749C/0x800274AC`. Testes diferenciais de 3256 transições comparam a RAM abaixo da pilha em MIPS integral e C#, incluindo dois slots, quatro modelos, HP negativo, quadros -1/0 e bytes vizinhos do alvo. O handler mínimo dos testes isola as transições; não simula avanço real de animações.
- Fase 9 T9.2 (2026-11-17, lote 45) — Os seis vetores de `FUN_8004e7e8` ocupam 96 bytes contíguos; os dois vetores de cada par são transformados em RAM antes de chamar `8004150C`, com matriz `0x800BA254 + slot*0x1F8`. Prova: `referencia/GAME/8004E7E8_FUN_8004e7e8.c`, linhas 76–87, 95–106 e 114–125, e MIPS completo da rotina. Quarenta testes cobrem flags 0/0x2000/0x4000/0x8000/0xE000, bloqueio de efeitos e dois slots, conferindo posição, velocidade e atributos em MIPS integral e C#.

- Fase 9 T9.2 (2026-11-17, lote 44) — `FUN_8002ba88` passa x/y/z contíguos ao handler de colisão e exclui somente os tipos 0x17/0x18 da comparação de intervalo. Prova: MIPS guarda o vetor em sp+0x10/0x14/0x18, prepara a2 em `0x8002BBC8` e faz `jalr` em `0x8002BBCC`; `0x8002BB24` lê o tipo com lhu, `0x8002BB2C` subtrai 23 e `0x8002BB30` compara sem sinal. A tradução anterior deixava Z fora da RAM e promovia a subtração para int, rejeitando tipos menores que 23. Cinquenta testes de explosão com cinco contadores e cinco tipos, em MIPS integral e C#, reproduziram três falhas antes da correção; todos passaram com Quadro(16), Z na RAM e subtração uint. O contador de `FUN_8002bc1c` só dispara a explosão quando positivo e decrementado até zero, conforme `0x8002BC3C`–`0x8002BC58`.
- Fase 9 T9.2 (2026-11-17, lote 44) — `FUN_80030310` e `FUN_80030440` copiam Y transformado para a estrutura de arma temporária e mantêm o ângulo em RAM. As novas tentativas de `80030440` aplicam -0x180 e depois +0x300 ao ângulo já escalado; `FUN_8004e6ac` usa `(ângulo-0x180)<<5` e `(ângulo+0x180)<<5`, reinicializando x/y/z a cada tentativa. Prova: C e MIPS completos das três rotinas; 48 combinações de rotina, slot, ângulo e modelo verificam retorno, estrutura temporária, altura, orientação final e restauração de SP contra MIPS integral.

- Fase 9 T9.2 (2026-11-17, lote 43) — `FUN_80041b54` passa X e Z à consulta `FUN_800199ac`, embora o Ghidra omita Z. Prova: MIPS `0x80041C28`–`0x80041C40` carrega os words +4/+0xC do objeto em a0/a1. Em `FUN_800420f8`, as coordenadas-alvo são shorts com sinal nos meios words altos de `0x800B4340/0x800B4348`, conforme `lh` em `0x80042114/0x80042118`; 24 casos dirigidos com quatro estados, X negativo/positivo e dois alvos comparam o objeto completo contra MIPS integral.
- Fase 9 T9.2 (2026-11-17, lote 43) — `FUN_80055c30` precisa de quatro words contíguos para os vetores/caches de posição e consulta o vínculo +0x58 como short com sinal, incluindo -1. Prova: C `80055C30_FUN_80055c30.c` e MIPS; a matriz das ações 0x115/0x116 é `0x800BA214 + slot*0x1F8`, formada em `0x800561D4`–`0x800561E8` e `0x80056264`–`0x80056278`. Na ação 0x115 a velocidade negativa soma 4, de 0 a 95 soma 1 e a partir de 96 não muda; na 0x116 uma velocidade positiva subtrai 4. Quarenta e oito casos com dois slots, três ações e quatro velocidades verificam posições do vínculo, efeito e restauração da matriz em MIPS integral e C#.

- Fase 9 T9.2 (2026-11-17, lote 42) — `FUN_8001ced0` devolve o retorno inteiro de `do_detect_sub`, apesar de seu C decompilado declarar `void`. Prova: MIPS `0x8001CEEC` chama a detecção e o epílogo `0x8001CEF4`–`0x8001CF04` não altera v0; os chamadores em `0x800258B0/0x80025900/0x800259B4/0x80025A84/0x80025C98/0x80025E74/0x80025EE0/0x80025F40` testam v0 contra 1, também visível no C de `80024008`. A bisseção da divergência no quadro 1716 isolou esse wrapper; a captura mostrou 11 bytes diferentes nos índices/atributos de som. Doze testes cobrem retornos 0/1/2, dois slots e vetor x/y/z/word final, com MIPS integral e C#: quatro casos C# falhavam antes da correção e todos passaram depois, sem mudar asserções.

<!-- Formato: - <fato>. Prova: <de onde veio>. (tarefa Tn.n, data) -->

- Fase 9 T9.2 (2026-11-17, lote 42) — Os quatro vetores de `FUN_80040fac` ocupam 64 bytes contíguos; todos os componentes x/y/z precisam estar no `Quadro`, porque `FUN_800234e8` os transforma no próprio endereço antes das duas chamadas de `FUN_8004141c`. Prova: `referencia/GAME/80040FAC_FUN_80040fac.c`, linhas 58–83; MIPS `0x800411B0/0x800411C0/0x800411D0/0x800411E0` passa os vetores em sp+0x20/0x30/0x40/0x50 e `0x800411E8`–`0x80041284` relê os componentes transformados. O rascunho mantinha oito componentes em locais C# e o conferidor sombra não detectou; 24 casos dirigidos verificam posições, velocidades, flags e dois slots no MIPS e no C#.
- Fase 9 T9.2 (2026-11-17, lote 42) — `FUN_8002b2e4` decrementa o short +0x16 somente após as exclusões de modelo, trunca para 16 bits e grava 0xFFFF quando o resultado é <=0; a segunda consulta de colisão só ocorre com o bit 0 de +0x22 limpo. Prova: `referencia/GAME/8002B2E4_FUN_8002b2e4.c`, linhas 103–108 e 126–131; MIPS `0x8002B5B8`–`0x8002B5CC` e `0x8002B654`–`0x8002B674`. A reorganização dos rótulos de som mantém os caminhos de 0x8002B860/0x8002B888/0x8002B8A0/0x8002B8C8; 17 casos dirigidos em ambas as versões verificam amostra, tom e parada do giro (não validam saída audível da SPU).

- Fase 9 T9.2 (2026-11-17, lote 41) — O buffer local de `FUN_80058634` precisa de 16 bytes: `FUN_800120bc` escreve quatro words, embora o chamador só leia o segundo para `0x8008D4D0`. Prova: `referencia/GAME/800120BC_FUN_800120bc.c`, linhas 26–33; MIPS `0x80058868`–`0x80058878` passa `sp+0x10`, lê `sp+0x14` e grava o global. O fade final recebe três argumentos iguais, não os dois exibidos pelo Ghidra: MIPS `0x80058BE8`–`0x80058BF4` mantém o mesmo valor em a0/a1/a2.
- Fase 9 T9.2 (2026-11-17) — `FUN_800620bc` usa os valores dos ponteiros em `0x800941C8`, `0x800941CC` e `0x800941D0` para zerar somente os dois bytes de cada objeto em `+0xC`, quando `g_level == 6`, `DAT_80093d60 != 0` e `DAT_800941b8 == 0`. Prova: `referencia/GAME/800620BC_FUN_800620bc.c`, linhas 194–199, e MIPS `lw` em `0x8006267C/84/8C`, seguido de `sh` em `0x80062694/98/9C`.
- Fase 9 T9.2 (2026-11-17) — Em `do_detect_sub`, `piVar13` aponta para `g_chars + 0x30`; `(char)piVar13[0x12]` lê o byte com sinal em `g_chars + 0x78`, portanto o deslocamento relativo a `piVar13` é `0x48`. Prova: `referencia/GAME/8001C35C_do_detect_sub.c` e instruções `lb v1,0x48(s1)` em `0x8001CA1C` e `0x8001CA64`.
- Fase 9 T9.2 (2026-11-17) — `FUN_8001d10c` guarda x/y/z em registradores antes de chamar `FUN_8001bbe8` e passa um buffer de quatro words, não apenas três: o quarto recebe 1 no delay slot anterior à chamada e volta a 0 quando ela retorna 0. `FUN_8001bbe8` repassa esse buffer aos handlers indiretos. Prova: MIPS `0x8001D194`–`0x8001D1AC` e `0x8001D1FC`, além de `referencia/GAME/8001BBE8_FUN_8001bbe8.c`; teste `Ataque_de_arma_preserva_quarto_word_do_buffer` executa os dois retornos no MIPS e no C#.

- Fase 5 T5.1 (2026-11-13; corrigido em 2026-11-14): a API `Gte` numera os registradores de dados 0–31 e os de **controle 32–63** (controle n da tabela da FASE_5 = índice `n + 32`). O FLAG guarda só os bits 12–30 na escrita (`& 0x7FFFF000`) e calcula o bit 31 na leitura. Prova: `src/FF1.Runtime/Gte.cs` (`LerControle`, `WriteFlag`, `CalcularFlag`) e `GteTests.cs`.
- Fase 7 T7.13 (2026-11-14; corrigido no mesmo dia): `CdGetToc(loc)` = `CdGetToc2(1, loc)`. `loc[0]` recebe a posição do **fim do disco** (lead-out), porque o original faz GetTN e depois GetTD(0) no mesmo buffer; `loc[n]` (n = 1..27) recebe o início da trilha n. Cada entrada tem só minuto e segundo em BCD, o 3º byte = 0 e o 4º byte não é escrito. Retorna 27. Prova: `referencia/GAME/800727B8_CdGetToc2.c` e `80072794_CdGetToc.c`; o jogo chama com `0x80094948` (`800675FC_FUN_800675fc.c`) e usa o retorno como quantidade de trilhas.
- Fase 7 T7.24 (2026-11-14): `get_mode` (`0x80070344`) compara o tipo gráfico com subtração sem sinal de 32 bits: o tipo 0 toma o ramo alternativo por wraparound, enquanto os tipos 1 e 2 tomam o ramo PsyQ. Prova: comparação diferencial de `get_mode` com MIPS para tipos 0–3 em `src/FF1.Tests/MipsTests.cs`; a referência é `referencia/GAME/80070344_get_mode.c`.
- Fase 7 T7.25 (2026-11-14): as chamadas GTE do C do Ghidra usam tanto índices `rd` deslocados (`0xC800`) quanto números diretos (`0x19`); registradores de controle usam o índice do campo mais 32 no modelo GTE. Prova: referências `800726C4_RotTrans.c`, `80072694_SetGeomOffset.c` e comparações diferenciais em `src/FF1.Tests/MipsTests.cs`.
- Fase 7 T7.25 (2026-11-14): no GAME.EXE, `VectorNormalS` grava MAC1–MAC3 deslocados aritmeticamente 8 bits para a direita, em vez de copiar os valores de entrada como sugere o pseudocódigo do Ghidra. Prova: comparação com MIPS nos testes `VectorNormalS_compara_com_MIPS` e `VectorNormalS_com_componentes_negativos_compara_com_MIPS`, com vetores (100, 200, 300) e (-100, -200, -300), respectivamente; referências `80072480_VectorNormalS.c` e `800724F0_FUN_800724f0.c`.
- Fase 8 T8.10 (2026-11-14) — **HLE além das 108:** nenhuma função nova foi necessária na fase 8. O `FF1.Psx` registra 107 métodos `[Ps1]`: as 108 funções chamadas pelo jogo **menos** os 15 `Spu*` (rodam o código ORIGINAL em MIPS sobre o hardware SPU emulado, via `PsyQ.SpuPontes.cs`) e `setjmp`/`longjmp` (fase 9), **mais** 16 funções internas das bibliotecas já previstas na fase 7 (`ClearImage`, `FlushCache`, `GetClut`, `GetGraphType`, `GetVideoMode`, `MoveImage`, `get_mode`, `get_tw`, `FUN_800724f0`, `memchr`, `memcpy_80075320`, `memset_80071B4C`, `printf`, `puts`, `strcmp`, `strncmp`). Numa execução de 41400 quadros (título, 4 demonstrações, fase 1 e início da fase 2) só aparecem 4 avisos: `BIOS A(39) chamada por ra=0x8006CDF8`, `BIOS A(28) chamada por ra=0x80075C94` e leitura/escrita não tratadas em `0x1F801014` (PC `0x80077400`/`0x80077414`). Prova: log de `dotnet run --project src/FF1.App -c Release -- --sem-janela --entrada ../roteiros/fase1.txt --quadros 41400` (roteiro gravado pelo usuário na T8.7); `git diff 695f141 HEAD -- C#FF1/src/FF1.Psx` não acrescenta nenhum `[Ps1]`.
- Fase 8 T8.10 (2026-11-14) — **ordem dos arquivos até a fase 1** (`CdSearchFile`): `\FRONT\ENGLISH.WAD`, `\SOUND\SAMPSFE.WAD`, `\FRONT\MEMCARD.WAD`, `\FRONT\TITLE.WAD` (título) → ao começar a fase: `\FRONT\LOADING.WAD`, `\AID\LEV11.MVS`, `\AII\LEV11.INT`, `\STGFILES\STAGE11.WAD`, `\SOUND\SAMPS11.WAD`, `\MODFILES\MODELS11.WAD`, `\CHAR\CHARS11.WAD` e o WAD do personagem (`\CHAR\HAWK.WAD` na demonstração 000, `\CHAR\ALANA.WAD` com Alana). A demonstração lê depois `\DEMOS .DEM`. Num jogo iniciado pelo menu, antes da fase 1 vêm os arquivos `FE` (front-end: `LOADING.WAD`, `\STGFILES\STAGEFE.WAD`, `\SOUND\SAMPSFE.WAD`, `\MODFILES\MODELSFE.WAD`) e a cena `CUTFILES` (`LOADING.WAD`, `\CUTFILES\STAGEC1.WAD`, `\CUTFILES\MODELSC1.WAD`). Prova: linhas `CdSearchFile` do log de `dotnet run --project src/FF1.App -c Release -- --sem-janela --entrada ../roteiros/fase1.txt --quadros 41400` (roteiro gravado pelo usuário na T8.7).
- Fase 8 T8.10 (2026-11-14) — **CdGetToc e música:** `FUN_800675fc` chama `CdGetToc(0x80094948)` uma vez, guarda a quantidade de trilhas em `0x80093BA8` (trava em laço infinito se < 1) e a TOC fica em `0x80094948` (4 bytes por trilha, `loc[n]` = início da trilha n). `FUN_80067670(modo, trilha)` toca a música com `CdControlB(0x0E, {7})` (modo) e `CdControlB(3 /*Play*/, 0x80094948 + trilha*4)` e guarda a trilha em `current_track`. Trilha = (parâmetro − 0x80094948) / 4: **título = trilha 24** (`0x800949A8`), **fase 1 (STAGE11) = trilha 22** (`0x800949A0`); também cena STAGEC1 = 6 (`0x80094960`), STAGE12 = 13 (`0x8009497C`), demonstrações STAGE13 = 15 (`0x80094984`), STAGE32B = 18 (`0x80094990`), STAGE33 = 17 (`0x8009498C`). Prova: `referencia/GAME/800675FC_FUN_800675fc.c`, `referencia/GAME/80067670_FUN_80067670.c` e linhas `CdControl comando de música=0x03 parametro=…` do log de `dotnet run --project src/FF1.App -c Release -- --sem-janela --entrada ../roteiros/fase1.txt --quadros 41400` (roteiro gravado pelo usuário na T8.7).
- Fase 8 T8.10 (2026-11-14) — **buffers de controle:** `InitPAD(0x80094748, 0x22, 0x80094770, 0x22)` — porta 1 em `0x80094748` e porta 2 em `0x80094770`, 34 bytes cada. Prova: linha `InitPAD buffer1=0x80094748 tamanho1=0x22 buffer2=0x80094770 tamanho2=0x22` do log de `dotnet run --project src/FF1.App -c Release -- --sem-janela --entrada ../roteiros/fase1.txt --quadros 41400` (roteiro gravado pelo usuário na T8.7).
- Fase 9 T9.1 (2026-11-14) — **globais `_DAT_` sobrepostas podem ter a largura errada no C do Ghidra.** Com o aviso "Globals starting with '_' overlap smaller symbols", o Ghidra às vezes escreve como 4 bytes o que o código grava com `sh` (2 bytes). Em `FUN_800104a0`/`FUN_800104b4`, `_DAT_1f8003e4 = 0` é `sh zero, 0x4(a1)` em `0x800104EC`; 4 bytes apagariam `0x1F8003E6`, escrito antes. Nesses casos confira o `sw/sh/sb` no assembly. Prova: desmontagem de `0x800101CC`–`0x80010608` do GAME.EXE; as 10 funções deram `iguais=3, diferentes=0` no verificador (`--verificar-feitas`, 3000 quadros de `fase1.txt`).
- Fase 9 T9.1 (2026-11-14) — **VBlank forçado no carregamento da fase.** Ao carregar a fase 1 o jogo passa mais de 50 milhões de instruções sem chamar VSync; com `--relogio-por-quadro` o interpretador força um VBlank em `PC=0x800172FC` (dentro de `FUN_8001721c`, que compara nomes de animação como `PUNCH1` durante o carregamento). Com funções em C# o número de instruções muda e o VBlank forçado cai em outro ponto do mesmo trabalho: o hash da RAM daquele único quadro difere, os outros 28999 são iguais. Por isso o `--hash-quadros` grava `FORCADO` nesses quadros. Prova: `reset.txt`, 29000 quadros, `--ligar-somente 80011D50`: 1 quadro diferente (16600), e o log temporário `VBlank forçado PC=0x800172FC` nas duas execuções (referência após 1893850630 instruções, C# após 1825873309); depois da marcação, `comparar_quadros.ps1`: IGUAIS.
- Fase 9 T9.1 (2026-11-14) — **`DAT_8009ec70` é uma tabela de registros de 24 bytes.** `FUN_8001f004` passa `0x8009EC70 + param_1 * 24` (assembly: `sll 1`, `addu`, `sll 3`, `addiu -5008` sobre `lui 0x800a`) e lê/grava `+0xC` (2 bytes), `+0x10` (2 bytes) e `+0x14` (4 bytes) desse endereço; `FUN_800292a4` percorre a mesma tabela com `ushort *` e passo `+ 0xc` (24 bytes). No C do Ghidra o símbolo não está no cabeçalho, e `&DAT_8009ec70 + param_1 * 0xc` é aritmética de elementos de 2 bytes. Prova: `desmontar.py 8001F004` e `referencia/GAME/800292A4_FUN_800292a4.c`.
- Fase 9 T9.2 (2026-11-17) — **A quantidade de VBlanks forçados depende da cobertura do porte.** No modo `--relogio-por-quadro` o interpretador força um VBlank depois de 50 milhões de instruções sem VSync, e cada VBlank (real ou forçado) chama `PsyQ.InterrupcaoVBlank`, que incrementa `0x8008CAE8` e roda o callback de VSync do jogo. Como as funções em C# não executam instruções MIPS, quanto mais funções portadas, menos instruções o carregamento da fase gasta: com 293 funções ligadas o trecho longo deixa de estourar o limite e o lado C# deixa de ter o VBlank artificial que a referência MIPS tem, ficando um tick atrás do jogo para sempre — a comparação diverge a partir do quadro 16600 e todos os quadros seguintes. Prova: bisseção a 17000 quadros de `fase1.txt` com o lote 2 da T9.2 — só as 144 funções antigas ou só as 149 novas ainda forçavam o quadro 16600 e batiam com a referência; as 293 juntas não forçavam e 24800/24800 quadros a partir de 16600 diferiam. Correção: `LimiteRelogioPorQuadro` passou para 1 bilhão (válvula contra laço sem VSync, mas acima do carregamento), então nenhum dos dois lados força VBlank e a comparação é estrita de novo. Prova: 17000 quadros IGUAIS sem nenhum `FORCADO` e `comparar_quadros -Lote` IGUAIS em 41400 e 29000.
### Posição de arrays locais dentro da moldura MIPS (T9.3, lotes 51–52)

- O `Quadro` deve reservar a moldura MIPS completa, e cada local deve usar `Quadro.Endereco + deslocamento_original_do_sp`. Reservar apenas a distância entre o SP anterior e um buffer pode produzir o endereço correto desse buffer, mas deixa o SP incorreto durante chamadas C# aninhadas e desloca as molduras das funções chamadas. Prova: `FUN_80069554` divergia no quadro 4 ao chamar `FUN_800687e8`; com `Quadro(296)` e buffer em `Endereco+16`, a comparação isolada e o lote completo ficam IGUAIS.
- Em `FUN_800687E8`, a moldura tem 288 bytes e o buffer de 256 bytes passado a `FUN_80061800` começa em `sp+16`; portanto usa `Quadro(288)` e `Endereco+16`. Em `FUN_80068788`, a moldura tem 280 bytes e o buffer equivalente também começa em `sp+16`, portanto usa `Quadro(280)` e `Endereco+16`. Prova: MIPS em `0x80068788`/`0x800687E8` (`addiu sp`, depois `a1 = sp+16`) e comparações de quadros dos lotes 51–52.

### Fechamento dos níveis 17–18 (T9.4–T9.5, lotes 55–56)

- A moldura MIPS completa continua obrigatória mesmo em funções antigas sem um array local evidente: uma cadeia de chamadas pode ler slots residuais da moldura do chamador. No quadro 1742, as molduras reais de `8001A3F8` (40), `8001D640` (64), `80058634` (48), `800532B8` (56) e `80014A34` (104) foram necessárias para manter a mesma disposição observada pelo MIPS. Prova: `addiu sp,sp,-N` das cinco funções e bisseção/captura de RAM do roteiro `fase1.txt`; após os ajustes, 3000 quadros e o lote integral ficaram IGUAIS.
- `longjmp` não executa `setjmp` outra vez: ele restaura o contexto salvo e retoma no PC posterior à chamada. Em `main` (`80015C6C`), somente a entrada inicial e os saltos normais para `0x80015CEC` regravam `0x80094298`; a retomada por `SaltoLongoException` deixa o buffer intacto. Nos saltos normais posteriores, S0–S5 persistentes precisam ser salvos. Prova: MIPS `0x80015CEC`–`0x80015CFC`, dumps dos quadros 2670 e 31740 e lote final IGUAL em 41400/29000 quadros.
- Em `80050D98`, o byte alto de `0x80093D6C` é lido por `lbu 0x80093D6F` em `0x8005164C`. Expressá-lo como `S32(valor) >> 24` produz `0xFFFFFFFF` quando o byte é `0xFF`; o equivalente correto é leitura unsigned (`U8(0x80093D6F)` ou `U32(valor) >> 24`). Prova: dump no quadro 14758 mostrou somente `0x80093D6F` diferente; após a correção, a função isolada e o lote integral ficaram IGUAIS.

### Fundação do modo nativo (T11.1)

- O startup nativo deve zerar a BSS em `[0x80093F40, 0x800C0D68)`, usar SP `0x80200000`, GP `0x8008D48C`, FP igual ao SP e guardar RA em `0x80093FB0` antes de entrar em `main` (`0x80015C6C`). Prova: `8006CD64_start`, `8006CD88_stup1` e campo de SP do cabeçalho de `GAME.EXE`; teste `NativeBootTests` confere registradores, BSS e limites adjacentes.
- `0x8006467C` é uma entrada interna usada como callback de VSync: `FUN_8005748c` passa esse endereço a `VSyncCallback`, e as duas instruções no executável são `jr ra; addu v0,zero,zero`, portanto retorna zero. O Ghidra a representa como `LAB_8006467c`, entre `FUN_80064638` e `FUN_80064684`; não se deve inventar uma função independente na fila.
- Com `LAB_8006467c` registrada no despacho, o modo nativo conclui um quadro e, ao avançar o bootstrap, carrega `FRONT\\ENGLISH.WAD;1` antes de parar no primeiro fallback restante: `SpuInit` chama `0x8007676C`. Não apareceu outra entrada interna entre a callback e essa ponte. Prova: execução estrita `--modo nativo --sem-janela --velocidade-maxima --quadros 300`, teste diferencial MIPS/C# da callback e regressão híbrida longa igual em 41.400/29.000 quadros (T11.2).
- Em `FUN_8001B2C4`, a condição comprovada é `(id == 0xB4 && valor < 0x14) || (id == 0x93 && valor < 0x0C) || id == 0x94`; o efeito colateral sugerido pelo operador vírgula do C decompilado não existe. Prova: desvios MIPS em `0x8001B358`–`0x8001B394` e regressão longa igual.
- Em `FUN_8004A704`, as máscaras carregadas pelo MIPS são `0x0A5FFFFF`, `0x077FFFFF` e `0x02FFFFFE`; os valores mais largos no rascunho eram leitura incorreta do pseudocódigo. Prova: pares `lui`/`ori` em `0x8004A9AC`–`0x8004A9C0`, `fila.py conferir` e regressão longa igual.

### Save no cartão de memória e quantidade de jogadores (T18.6)

- O save `BASLUS-00433` guarda os dados da partida em `0x000E2F40`: +0 fase, +1 quantidade de jogadores, +2/+3 personagens, +4/+6 energia, +8/+C pontos, +10/+14, +18 e +1C. `do_memorycard_load` (`0x800690D8`) copia +0 para `0x800947D4`, +1 para `0x80094816`, os demais para os globais da partida, e liga `0x80094000 = 1`. Prova: `referencia/GAME/800690D8_do_memorycard_load.c`, linhas 131–143.
- O carregamento só é oferecido quando a quantidade gravada no save (`0x80093CF1`, lida do byte +1 por `FUN_8006b9d0`) é menor ou igual à de controles ligados (`njpad`, com mínimo 1). Prova: `800690D8_do_memorycard_load.c`, linha 113, e `8006B9D0_FUN_8006b9d0.c`, linha 26.
- Com `0x80094000` ligado, o laço do título (`FUN_8004fbcc`, `0x8004FBCC`) faz `g_level = 0x800947D4` e `0x800940B0` (quantidade de jogadores) `= 0x80094816`, e vai direto para a fase. Portanto um save de 1 jogador sempre começa uma partida de 1 jogador: o segundo jogador não entra pelo save. Prova: `8004FBCC_FUN_8004fbcc.c`, linhas 247–250.
- O nome da fase de um save é a tabela de ponteiros em `0x8007F79C`, indexada pelo byte +0 do save (o mesmo índice que `FUN_8006ba58` usa para escrever "NOME ON ... LEVEL"): 26 entradas (0–25), de `CAR PARK LEVEL` a `END SEQUENCE`, com a 5 = `HIGH STREET LEVEL`; a entrada 26 já não é ponteiro. Os nomes dos personagens (`0x800B6E90`) ficam na BSS, preenchidos em execução. Prova: `8006BA58_FUN_8006ba58.c`, linhas 27–32, e leitura da tabela no `GAME.EXE` (offset = endereço − `0x80010000` + `0x800`).
