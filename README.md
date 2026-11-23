# Fighting Force 1 → C#

Porte para PC, em C#, do **Fighting Force** (PlayStation, Core Design, 1997, versão americana **SLUS-00433**),
o beat 'em up 3D para até dois jogadores com Hawk, Mace, Smasher e Alana.

O jogo foi descompilado do `GAME.EXE` original e reescrito em C#, função por função, sem inventar
comportamento: cada função portada foi comparada com o original rodando num interpretador MIPS. Hoje o jogo
roda inteiro em C# (modo **nativo**) e é igual ao original quadro a quadro nos roteiros de teste, com melhorias
opcionais de PC (placa de vídeo, resolução interna até 8x, widescreen, 60 FPS, geometria precisa, save states,
texturas HD e controles configuráveis).

![Launcher](C%23FF1/docs/capturas/launcher-final-1280x720.png)

> **Nenhum arquivo do jogo está neste repositório.** Para jogar você precisa da imagem do **seu** disco do
> Fighting Force (EUA, SLUS-00433).

## Sumário

- [Estado do projeto](#estado-do-projeto)
- [Como jogar (pacote pronto)](#como-jogar-pacote-pronto)
- [Como compilar e rodar a partir do código](#como-compilar-e-rodar-a-partir-do-código)
- [Como o jogo funciona](#como-o-jogo-funciona)
- [Jogo online](#jogo-online)
- [Mapa do repositório](#mapa-do-repositório)
- [Como o trabalho é organizado](#como-o-trabalho-é-organizado)

## Estado do projeto

| Parte | Estado |
|---|---|
| Porte das 931 funções do `GAME.EXE` | Concluído (fases 0 a 9) |
| Launcher, configurações de PC e controles | Concluído (fase 10) |
| Modo nativo, sem interpretador (padrão) | Concluído (fase 11) |
| Melhorias visuais (GPU, 8x, widescreen, 60 FPS, texturas HD) | Concluído (fase 12) |
| Distribuição: o jogador só fornece a imagem do disco | Concluído (fase 13) |
| Jogo online com salas | Em andamento (fase 14): o [servidor](C%23FF1/src/FF1.Servidor/README.md) está publicado em `ff1.signa-app.net`, e o jogo e a tela ONLINE do launcher já criam e entram nas salas; falta o teste real entre duas redes (T14.6) |

O andamento tarefa por tarefa fica em [`C#FF1/PROGRESSO.md`](C%23FF1/PROGRESSO.md).

## Como jogar (pacote pronto)

1. Gere o pacote (ou use um já gerado): veja [Gerar o pacote do jogador](#gerar-o-pacote-do-jogador).
2. Descompacte a pasta em qualquer lugar e abra `FF1.App.exe`. Não é preciso instalar o .NET.
3. No launcher, entre em **DISCO** e arraste o `.cue` do jogo para a janela (ou copie o caminho e aperte
   `CTRL+V`). A tela confirma se a imagem foi reconhecida.
4. Volte com `ESC` e escolha **JOGAR**.

**Requisitos:** Windows 10 ou 11 (64 bits), placa de vídeo com OpenGL 3.3 e a imagem do disco em `.cue` + `.bin`.
O formato Redump (um `.bin` por faixa) e o `.bin` único funcionam. Uma `.iso` não serve, porque não guarda os
setores completos do PlayStation nem as faixas de música.

**Teclas padrão:** setas movem; `Enter` ou `ESC` é o START. Com save states ligados (seção SAVES), `F5` salva,
`F8` carrega e `F6`/`F7` trocam o espaço. Fechar a janela volta ao launcher. O resto se configura em
**CONTROLES**.

Configurações e saves ficam em `%LOCALAPPDATA%\FightingForce1\` (`configuracao.json` e `saves\<perfil>\`).
O `ff1.log`, na pasta onde o programa foi aberto, registra o que aconteceu. O texto completo para o jogador
está em [`C#FF1/distribuicao/LEIA-ME_JOGADOR.txt`](C%23FF1/distribuicao/LEIA-ME_JOGADOR.txt).

## Como compilar e rodar a partir do código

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

Algumas opções úteis de linha de comando (a lista completa está em `C#FF1/src/FF1.App/Opcoes.cs`):

| Opção | O que faz |
|---|---|
| `--disco CAMINHO` | imagem do jogo (`.cue` ou `.bin`) |
| `--sem-launcher` | vai direto para o jogo |
| `--renderizador-gpu` / `--renderizador-cpu` | escolhe quem desenha |
| `--escala-interna N` | resolução interna (1 a 8; acima de 4 só com GPU) |
| `--widescreen`, `--60fps`, `--geometria-precisa`, `--texturas-perspectiva` | melhorias de PC |
| `--sem-janela --quadros N --entrada roteiro.txt` | roda sem janela com um roteiro de botões (testes) |
| `--modo hibrido` | roda o `GAME.EXE` original no interpretador MIPS (só diagnóstico) |

### Dados que você precisa fornecer

O Git guarda só o porte (código, documentação e ferramentas). Os arquivos do jogo comercial ficam **fora** dele
(ver `.gitignore`):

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
[`docs/fases/FASE_0_AMBIENTE.md`](C%23FF1/docs/fases/FASE_0_AMBIENTE.md),
[`FASE_1_EXTRACAO.md`](C%23FF1/docs/fases/FASE_1_EXTRACAO.md) e
[`FASE_2_REFERENCIA.md`](C%23FF1/docs/fases/FASE_2_REFERENCIA.md). Sem `--disco` e sem imagem escolhida no
launcher, as execuções de teste usam `C#FF1/dados` automaticamente.

### Testes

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

O critério do projeto é `IGUAIS` nos três roteiros de `C#FF1/roteiros/`: `fase1` (41400 quadros), `reset`
(29000) e `demo` (20000).

### Gerar o pacote do jogador

```powershell
powershell -ExecutionPolicy Bypass -File "C#FF1\distribuicao\gerar_pacote.ps1"
```

Gera `C#FF1\distribuicao\saida\FightingForce1-PC-win-x64\` e o `.zip` (fora do Git): Windows x64 com o .NET
embutido. O script recusa o pacote se qualquer arquivo do jogo entrar nele (por extensão, nome ou MD5).

## Como o jogo funciona

### A ideia: RAM emulada

O código C# do jogo **não usa classes para os dados do jogo**. Ele trabalha sobre um vetor de bytes que imita os
2 MB de RAM do PlayStation, nos **mesmos endereços** do original. Uma variável que no PS1 fica em `0x80094034`
continua lá: o C# faz `W32(0x80094034, 0)`. Ponteiros são `uint` com o endereço. No boot, o `GAME.EXE` é lido
de dentro da imagem do disco e copiado para `0x80010000`, como o console faz, e assim tabelas, textos e valores
iniciais já estão nos lugares certos.

Isso deixa a tradução quase linha por linha do C do Ghidra e permite comparar o C# com o original byte a byte.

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

### Projetos da solução (`C#FF1/src/FF1.sln`)

```text
FF1.Runtime   memória, registradores, pilha, despacho de funções, GTE, interpretador MIPS
FF1.Psx       plataforma PsyQ em C#: GPU, CD, controle, som, Memory Card, libc
FF1.Game      as 931 funções do jogo portadas (Funcoes/Nxx/F_<ENDERECO>_<nome>.cs)
FF1.App       o executável: launcher, janela Raylib, linha de comando, boot
FF1.Rede      protocolo do jogo online (mensagens, identidade, códigos de sala, lockstep)
FF1.Servidor  servidor de salas do jogo online (ASP.NET Core)
FF1.Tests     testes NUnit
```

Detalhes e decisões fixas em [`C#FF1/docs/02_ARQUITETURA.md`](C%23FF1/docs/02_ARQUITETURA.md).

## Jogo online

Duas pessoas jogam juntas pela internet sem configurar IP, porta ou roteador: uma cria a sala e recebe um código
curto (5 letras), a outra digita o código e o jogo começa.

```text
 Jogador 1 (FF1.App)            wss://ff1.signa-app.net/sala             Jogador 2 (FF1.App)
 jogo determinístico ── entradas, hashes ──▶ FF1.Servidor ──▶ jogo determinístico
 lockstep (FF1.Rede)  ◀── entradas do outro ── salas + repasse ◀── lockstep (FF1.Rede)
```

- **Só os botões viajam.** O jogo é determinístico (mesmas entradas, mesma RAM a cada quadro, provado em dezenas
  de milhares de quadros), então cada PC roda a simulação inteira. O servidor só repassa entradas e confere
  hashes de 32 bits da RAM. Usa poucos bytes por quadro.
- **Lockstep com atraso de entrada:** a entrada local vale para o quadro atual + atraso (4 quadros por padrão);
  o quadro só roda quando as entradas dos dois chegaram.
- **Mesma versão nos dois lados:** versão do protocolo, do programa e SHA-256 do `GAME.EXE` são conferidos antes
  de parear; qualquer diferença é recusada com mensagem em português.
- **Modos de sala:** **Clássico** (nenhuma opção que altera a RAM) e **Modificado** (essas opções ligadas iguais nos
  dois; hoje só o widescreen). Opções de apresentação são livres para cada um.
- **Dessincronia nunca passa em silêncio:** se os hashes do mesmo quadro diferirem, a partida para e os dois veem o
  quadro.

**Como jogar:** no launcher, seção ONLINE. Quem cria escolhe o modo na aba **CRIAR SALA** e clica em CRIAR SALA;
aparece o código grande (C copia) e o tempo até a sala expirar. O outro jogador digita ou cola o código na aba
**ENTRAR NA SALA** e clica em ENTRAR. Os dois jogos abrem juntos; cada um joga com o próprio controle (o jogador 1 da seção CONTROLES). Quem criou
é o jogador 1 no jogo e quem entrou é o jogador 2 (aperte START na hora de entrar na partida). Os dois precisam do
mesmo pacote do programa e do mesmo disco. Na linha de comando: `--online-criar classico|modificado` e
`--online-entrar CODIGO` (com `--online-servidor` para outro servidor).

O servidor está documentado em [`C#FF1/src/FF1.Servidor/README.md`](C%23FF1/src/FF1.Servidor/README.md) e o
plano completo em [`C#FF1/docs/fases/FASE_14_ONLINE.md`](C%23FF1/docs/fases/FASE_14_ONLINE.md).

## Mapa do repositório

| Caminho | Conteúdo |
|---|---|
| `AGENTS.md` | instruções para agentes de IA que trabalham no projeto |
| `C#FF1/LEIA-ME.md` | ponto de partida do trabalho (ciclo de tarefas) |
| `C#FF1/PROGRESSO.md` | checklist de todas as tarefas, por fase, e o diário |
| `C#FF1/docs/` | regras, fatos verificados, arquitetura, guia de tradução C → C#, glossário do PS1, fases |
| `C#FF1/ferramentas/` | extração do disco, descompilação com Ghidra, fila de funções, desmontador MIPS, tradutor C → C#, comparação de quadros |
| `C#FF1/roteiros/` | roteiros de botões usados nas comparações (`demo`, `fase1`, `reset`) |
| `C#FF1/src/` | o código C# |
| `C#FF1/distribuicao/` | geração do pacote do jogador e o LEIA-ME dele |
| `servidor/Dockerfile` | imagem do servidor com contexto na raiz (usada pelo Coolify) |

## Como o trabalho é organizado

O porte é feito em fases e tarefas pequenas, cada uma com passos e uma verificação obrigatória. As regras
principais ([`C#FF1/docs/00_REGRAS.md`](C%23FF1/docs/00_REGRAS.md)):

- Nunca inventar comportamento, endereços, constantes ou nomes: tudo vem do C do Ghidra
  (`C#FF1/referencia/GAME/*.c`) ou de [`01_FATOS_VERIFICADOS.md`](C%23FF1/docs/01_FATOS_VERIFICADOS.md).
- Nenhuma tarefa é marcada como feita sem rodar a verificação, e nenhum teste é enfraquecido para passar.
- Fora de uma mudança pedida, o jogo tem que continuar idêntico ao original nos roteiros de comparação.

Para continuar o trabalho, leia [`C#FF1/LEIA-ME.md`](C%23FF1/LEIA-ME.md) e pegue a primeira tarefa `[ ]` do
[`PROGRESSO.md`](C%23FF1/PROGRESSO.md).

## Aviso legal

Fighting Force é marca e propriedade dos seus detentores. Este projeto não distribui nenhum arquivo do jogo:
ele exige uma cópia própria do disco original.
