# Fighting Force 1 → C#: documentação técnica

Esta pasta guarda todo o porte: o código C#, as ferramentas de descompilação, a documentação do método e o
histórico das tarefas. O resumo para quem só quer jogar está no [README da raiz](../README.md); o servidor do
jogo online tem o seu próprio [README](../servidor/README.md).

## Sumário

- [Estado do projeto](#estado-do-projeto)
- [Como compilar e rodar](#como-compilar-e-rodar)
- [Dados que você precisa fornecer](#dados-que-você-precisa-fornecer)
- [Testes](#testes)
- [Gerar o pacote do jogador](#gerar-o-pacote-do-jogador)
- [Como o jogo funciona](#como-o-jogo-funciona)
- [Jogo online](#jogo-online)
- [Mapa da pasta](#mapa-da-pasta)
- [Como o trabalho é organizado](#como-o-trabalho-é-organizado)

## Estado do projeto

| Parte | Estado |
|---|---|
| Porte das 931 funções do `GAME.EXE` | Concluído (fases 0 a 9) |
| Launcher, configurações de PC e controles | Concluído (fase 10) |
| Modo nativo, sem interpretador (padrão) | Concluído (fase 11) |
| Melhorias visuais (GPU, 8x, widescreen, 60 FPS, texturas HD) | Concluído (fase 12) |
| Distribuição: o jogador só fornece a imagem do disco | Concluído (fase 13) |
| Jogo online com salas | Concluído (fase 14), falta o teste real entre duas redes (T14.6) |
| Modernização gráfica opcional (HUD HD, FXAA, perfil MODERNO) | Concluído (fase 15) |
| Versão definitiva: online só Clássico, campanhas com saves no servidor, painel | Concluído (fase 18) |
| Remaster da rua inicial | Em andamento, fora da `main` (branch `feature/fase-17-remaster-rua-inicial`) |

O andamento tarefa por tarefa fica em [`PROGRESSO.md`](PROGRESSO.md).

## Como compilar e rodar

### Ferramentas

| Ferramenta | Para quê |
|---|---|
| [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) | compilar e rodar o jogo, o servidor e os testes |
| Windows + PowerShell 5.1 | os scripts do projeto (`.ps1`) foram escritos para ele |
| Python 3.9+ | só para desenvolvimento: extração do CD, fila de funções, tradutor |
| Java 21 + Ghidra 12 | só para desenvolvimento: gerar o C de referência (fase 2) |

Para só compilar e jogar, basta o .NET 8.

### Compilar e abrir o jogo

```powershell
git clone https://github.com/raphaeltv99/Fighting-Force-1-Port-C-Sharp.git
cd Fighting-Force-1-Port-C-Sharp
dotnet build "C#FF1\src\FF1.sln" -c Release
dotnet run --project "C#FF1\src\FF1.App" -c Release
```

O launcher abre. Em **DISCO**, escolha o `.cue` do seu jogo e depois **JOGAR**. Também dá para pular o
launcher e indicar a imagem pela linha de comando:

```powershell
dotnet run --project "C#FF1\src\FF1.App" -c Release -- --disco "D:\Jogos\Fighting Force (USA)\Fighting Force (USA).cue"
```

Algumas opções úteis de linha de comando (a lista completa está em [`src/FF1.App/Opcoes.cs`](src/FF1.App/Opcoes.cs)):

| Opção | O que faz |
|---|---|
| `--disco CAMINHO` | imagem do jogo (`.cue` ou `.bin`) |
| `--sem-launcher` | vai direto para o jogo |
| `--renderizador-gpu` / `--renderizador-cpu` | escolhe quem desenha |
| `--escala-interna N` | resolução interna (1 a 8; acima de 4 só com GPU) |
| `--widescreen`, `--60fps`, `--geometria-precisa`, `--texturas-perspectiva` | melhorias de PC |
| `--sem-janela --quadros N --entrada roteiro.txt` | roda sem janela com um roteiro de botões (testes) |
| `--online-criar classico` / `--online-entrar CODIGO` | partida online sem o launcher (`--online-servidor` troca o servidor) |
| `--modo hibrido` | roda o `GAME.EXE` original no interpretador MIPS (só diagnóstico) |

Teclas padrão no jogo: setas movem; `Enter` ou `ESC` é o START. Com save states ligados (seção SAVES), `F5` salva,
`F8` carrega e `F6`/`F7` trocam o espaço. Fechar a janela volta ao launcher.

Configurações e saves ficam em `%LOCALAPPDATA%\FightingForce1\` (`configuracao.json`, `salas.txt` e
`saves\<perfil>\`). O `ff1.log`, na pasta onde o programa foi aberto, registra o que aconteceu.

## Dados que você precisa fornecer

O Git guarda só o porte (código, documentação e ferramentas). Os arquivos do jogo comercial ficam **fora** dele
(ver o `.gitignore` da raiz):

| O quê | Onde | Quem precisa |
|---|---|---|
| Imagem do disco (`.cue` + `.bin`, EUA, SLUS-00433) | em qualquer pasta, escolhida no launcher ou com `--disco` | quem só quer jogar |
| `C#FF1/dados/` | CD decifrado e extraído (`DISC.cue`, `DISC01.bin`, `audio/`, `iso/`, `MANIFESTO.tsv`...) | desenvolvimento: comparação de quadros, testes com o disco real, conferência do pacote |
| `C#FF1/referencia/GAME/` | um arquivo C do Ghidra por função do `GAME.EXE` | desenvolvimento: é a fonte de verdade de toda tradução |

As duas pastas de desenvolvimento são geradas de novo a partir de uma cópia própria do jogo. A extração parte da
versão Steam (**Fighting Force Collection**): o repositório fica clonado dentro da pasta de instalação do jogo,
que precisa ter `data.key` e `game\ff1_v3\DISC*.cd` (28 arquivos) na raiz, ao lado de `C#FF1`. Depois:

```powershell
python -I "C#FF1\ferramentas\extrair_disco.py"          # fase 1: gera C#FF1\dados (termina com "RESULTADO: SUCESSO")
powershell -ExecutionPolicy Bypass -File "C#FF1\ferramentas\descompilar.ps1"   # fase 2: gera C#FF1\referencia (Ghidra headless)
```

Os caminhos esperados e as conferências (tamanhos e MD5) estão em
[`docs/fases/FASE_0_AMBIENTE.md`](docs/fases/FASE_0_AMBIENTE.md),
[`FASE_1_EXTRACAO.md`](docs/fases/FASE_1_EXTRACAO.md) e
[`FASE_2_REFERENCIA.md`](docs/fases/FASE_2_REFERENCIA.md). Sem `--disco` e sem imagem escolhida no
launcher, as execuções de teste usam `C#FF1/dados` automaticamente.

## Testes

```powershell
dotnet test "C#FF1\src\FF1.sln" -c Release
```

São mais de 8600 testes NUnit. Parte deles usa o disco real e espera encontrar `C#FF1/dados`; sem essa pasta,
esses testes falham.

Para conferir que o jogo continua idêntico ao original, há a comparação de hash da RAM quadro a quadro contra a
referência MIPS (precisa de `C#FF1/dados`):

```powershell
powershell -ExecutionPolicy Bypass -File "C#FF1\ferramentas\comparar_nativo.ps1"
```

O critério do projeto é `IGUAIS` nos três roteiros de [`roteiros/`](roteiros): `fase1` (41400 quadros), `reset`
(29000) e `demo` (20000).

## Gerar o pacote do jogador

```powershell
powershell -ExecutionPolicy Bypass -File "C#FF1\distribuicao\gerar_pacote.ps1"
```

Gera `C#FF1\distribuicao\saida\FightingForce1-PC-win-x64\` e o `.zip` (fora do Git): Windows x64 com o .NET
embutido e o [`LEIA-ME_JOGADOR.txt`](distribuicao/LEIA-ME_JOGADOR.txt). O script recusa o pacote se qualquer
arquivo do jogo entrar nele (por extensão, nome ou MD5).

## Como o jogo funciona

### A ideia: RAM emulada

O código C# do jogo **não usa classes para os dados do jogo**. Ele trabalha sobre um vetor de bytes que imita os
2 MB de RAM do PlayStation, nos **mesmos endereços** do original. Uma variável que no PS1 fica em `0x80094034`
continua lá: o C# faz `W32(0x80094034, 0)`. Ponteiros são `uint` com o endereço. No boot, o `GAME.EXE` é lido
de dentro da imagem do disco e copiado para `0x80010000`, como o console faz, e assim tabelas, textos e valores
iniciais já estão nos lugares certos.

Isso deixa a tradução quase linha por linha do C do Ghidra e permite comparar o C# com o original byte a byte.
O preço é que a maioria das funções ainda tem o nome que o Ghidra deu (`FUN_8001a068`): dar nomes reais é
trabalho futuro, registrado em [`NOMES_DEDUZIDOS.md`](NOMES_DEDUZIDOS.md).

### Três modos de execução

| Modo | Como funciona | Uso |
|---|---|---|
| **Nativo** (padrão) | Começa direto no `main` em C#; o `GAME.EXE` é só dados | jogar |
| **Híbrido** (`--modo hibrido`) | Um interpretador MIPS R3000 roda o `GAME.EXE` original; funções que já têm C# rodam no lugar | diagnóstico e referência |
| **Verificação** | Roda MIPS e C# a partir do mesmo estado e compara RAM e retorno | validar cada função portada |

A estratégia foi construir primeiro o interpretador e a plataforma, para o jogo rodar cedo, e depois portar as
931 funções uma a uma, cada uma verificada contra o original. Com todas portadas, o modo nativo virou o padrão.

### A plataforma PlayStation em C#

As bibliotecas PsyQ que mexem no hardware são sempre C#, com os mesmos nomes do SDK (`DrawOTag`, `CdRead`,
`VSync`...): GPU (VRAM 1024×512, rasterizador por CPU ou renderizador por placa de vídeo), GTE (coprocessador
de geometria), CD (ISO9660, `.cue`/`.bin`, faixas CD-DA), controles, Memory Card virtual e SPU (vozes ADPCM,
ADSR) com mistura do áudio do CD. A janela, a entrada e o som usam [Raylib-cs](https://github.com/ChrisDill/Raylib-cs) 8.1.0.

As melhorias de PC (resolução interna, geometria precisa, perspectiva, filtros, 60 FPS interpolado) só mudam a
apresentação: a RAM do jogo fica idêntica. O widescreen é a exceção e está catalogado como opção que altera a RAM.

### Projetos da solução (`src/FF1.sln`)

```text
FF1.Runtime   memória, registradores, pilha, despacho de funções, GTE, interpretador MIPS
FF1.Psx       plataforma PsyQ em C#: GPU, CD, controle, som, Memory Card, libc
FF1.Game      as 931 funções do jogo portadas (Funcoes/Nxx/F_<ENDERECO>_<nome>.cs)
FF1.App       o executável: launcher, janela Raylib, linha de comando, boot
FF1.Rede      protocolo do jogo online (mensagens, identidade, códigos de sala, lockstep)
FF1.Servidor  servidor de salas do jogo online (ASP.NET Core), documentado em servidor/README.md
FF1.Tests     testes NUnit
```

Detalhes e decisões fixas em [`docs/02_ARQUITETURA.md`](docs/02_ARQUITETURA.md).

## Jogo online

Duas pessoas jogam juntas pela internet sem configurar IP, porta ou roteador.

```text
 Jogador 1 (FF1.App)            wss://ff1.raphaeldev.tech/sala             Jogador 2 (FF1.App)
 jogo determinístico ── entradas, hashes ──▶ FF1.Servidor ──▶ jogo determinístico
 lockstep (FF1.Rede)  ◀── entradas do outro ── salas + repasse ◀── lockstep (FF1.Rede)
```

- **Só os botões viajam.** O jogo é determinístico (mesmas entradas, mesma RAM a cada quadro), então cada PC roda
  a simulação inteira. O servidor só repassa entradas e confere hashes de 32 bits da RAM.
- **Lockstep com atraso de entrada:** a entrada local vale para o quadro atual + atraso (4 quadros por padrão);
  o quadro só roda quando as entradas dos dois chegaram.
- **Mesma versão nos dois lados:** versão do protocolo, do programa e SHA-256 do `GAME.EXE` são conferidos antes
  de parear; qualquer diferença é recusada com mensagem em português.
- **Só salas Clássicas** nesta versão (nenhuma opção que altera a RAM, então sem widescreen). O protocolo
  guarda o campo "modo" para o Modificado voltar no futuro.
- **Campanhas:** o código da sala (8 caracteres, `K7P2-XM4Q`) é a chave dos saves guardados no servidor.
- **Dessincronia nunca passa em silêncio:** se os hashes do mesmo quadro diferirem, a partida para e os dois veem o
  quadro.

O protocolo, os endpoints, a configuração e a publicação do servidor estão em
[`servidor/README.md`](../servidor/README.md). Os planos completos: [`FASE_14_ONLINE.md`](docs/fases/FASE_14_ONLINE.md)
e [`FASE_18_VERSAO_DEFINITIVA.md`](docs/fases/FASE_18_VERSAO_DEFINITIVA.md).

## Mapa da pasta

| Caminho | Conteúdo |
|---|---|
| [`LEIA-ME.md`](LEIA-ME.md) | ponto de partida de quem vai continuar o trabalho (ciclo de tarefas) |
| [`PROGRESSO.md`](PROGRESSO.md) | checklist de todas as tarefas, por fase, e o diário |
| `FILA_DE_FUNCOES.tsv`, `PUREZA.tsv` | as 931 funções do jogo e o estado de cada uma |
| `BLOQUEIOS.md`, `NOMES_DEDUZIDOS.md` | registros do trabalho |
| [`docs/`](docs) | regras, fatos verificados, arquitetura, guia de tradução C → C#, glossário do PS1, fases |
| `docs/imagens/` | as imagens de apresentação usadas nos READMEs |
| [`ferramentas/`](ferramentas) | extração do disco, descompilação com Ghidra, fila de funções, desmontador MIPS, tradutor C → C#, comparação de quadros ([lista](ferramentas/README.md)) |
| [`roteiros/`](roteiros) | roteiros de botões usados nas comparações (`demo`, `fase1`, `reset`) |
| [`src/`](src) | o código C# |
| [`distribuicao/`](distribuicao) | geração do pacote do jogador e o LEIA-ME dele |

## Como o trabalho é organizado

O porte é feito em fases e tarefas pequenas, cada uma com passos e uma verificação obrigatória. As regras
principais ([`docs/00_REGRAS.md`](docs/00_REGRAS.md)):

- Nunca inventar comportamento, endereços, constantes ou nomes: tudo vem do C do Ghidra
  (`referencia/GAME/*.c`) ou de [`01_FATOS_VERIFICADOS.md`](docs/01_FATOS_VERIFICADOS.md).
- Nenhuma tarefa é marcada como feita sem rodar a verificação, e nenhum teste é enfraquecido para passar.
- Fora de uma mudança pedida, o jogo tem que continuar idêntico ao original nos roteiros de comparação.

As instruções para agentes de IA que trabalham no projeto estão em [`AGENTS.md`](../AGENTS.md).
Para continuar o trabalho, leia [`LEIA-ME.md`](LEIA-ME.md) e pegue a primeira tarefa `[ ]` do [`PROGRESSO.md`](PROGRESSO.md).
