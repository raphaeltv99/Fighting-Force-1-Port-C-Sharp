# Arquitetura do porte (decisões FIXAS)

Estas decisões já foram tomadas e testadas. **Não mude nenhuma delas.** Se achar que uma está errada,
escreva em `BLOQUEIOS.md` e continue seguindo-a.

---

## 1. Ideia central: "RAM emulada"

O código C# do jogo **não usa classes nem objetos para os dados do jogo**. Ele trabalha sobre um
vetor de bytes que imita os 2 MB de RAM do PlayStation, nos **mesmos endereços** do original.

- Uma variável global do jogo em `0x80094034` continua em `0x80094034`: o C# faz `W32(0x80094034, 0)`.
- Um ponteiro do jogo vira um `uint` com o endereço (`uint p = 0x800B4318;`).
- Na inicialização, o `GAME.EXE` original é copiado para a RAM em `0x80010000`, exatamente como o
  PS1 faz. Assim, tabelas, textos e valores iniciais do jogo já estão na RAM, nos endereços certos.

Por que assim: a tradução fica mecânica (quase linha por linha do C do Ghidra), e o C# pode ser
comparado byte a byte com o original rodando no interpretador.

## 2. Três modos de execução

| Modo | Como funciona | Quando |
|---|---|---|
| **Híbrido** (diagnóstico, `--modo hibrido`) | O interpretador MIPS roda o `GAME.EXE`. Quando ele chama uma função que já tem versão C#, a versão C# roda no lugar. É a referência MIPS pura (`--sem-csharp-do-jogo`) e a base da bisseção (`--ligar-somente`). | Fases 8 e 9; diagnóstico depois da T11.6 |
| **Verificação** | Igual ao híbrido, mas para as funções escolhidas roda as DUAS versões (MIPS e C#) a partir do mesmo estado e compara a RAM e o retorno. Diferenças vão para o log. | Fase 9, após portar cada função |
| **Nativo** (padrão desde a T11.6) | Sem interpretador: o `GAME.EXE` só é carregado como dados; começa direto no `main` em C#. Estrito: um endereço sem C# encerra a execução com o endereço PS1. | Fase 11 em diante |

As funções de biblioteca do PS1 que mexem em hardware (GPU, CD, controle, som, Memory Card,
interrupções) **sempre** são C#, em todos os modos. Elas formam a "plataforma" (fase 7).

## 3. Projetos da solução (`C#FF1/src/FF1.sln`)

```
src/
├── FF1.sln
├── Directory.Build.props          configurações comuns (fase 3)
├── FF1.Runtime/                   núcleo: memória, CPU, pilha, despacho, GTE, interpretador
├── FF1.Psx/                       plataforma PsyQ em C# (gráficos, CD, controle, som, save, libc)
├── FF1.Game/                      as funções do jogo portadas (931 arquivos ao final)
├── FF1.App/                       o executável: janela, áudio, linha de comando, boot
└── FF1.Tests/                     testes NUnit
```

Referências (quem pode usar quem). **Não crie outras.**

```
FF1.Runtime   ← não depende de nenhum
FF1.Psx       → FF1.Runtime
FF1.Game      → FF1.Runtime, FF1.Psx
FF1.App       → FF1.Runtime, FF1.Psx, FF1.Game     (+ pacote Raylib-cs 8.1.0)
FF1.Tests     → FF1.Runtime, FF1.Psx, FF1.Game     (+ NUnit, já vem no modelo)
```

Pacotes NuGet permitidos: **somente** `Raylib-cs` versão `8.1.0` (no FF1.App) e os pacotes que o
modelo `dotnet new nunit` já coloca no FF1.Tests. Nenhum outro.

## 4. Conteúdo de cada projeto

### FF1.Runtime (namespace `FF1.Runtime`)

| Arquivo | Tipo | Responsabilidade | Fase |
|---|---|---|---|
| `Log.cs` | `static class Log` | `Info`, `Aviso`, `Erro`, `AvisoUmaVez(chave, msg)`; grava em `ff1.log` e no console | 4 |
| `Mem.cs` | `static class Mem` | RAM 2 MB, scratchpad 1 KB, leitura/escrita `U8/S8/U16/S16/U32/S32`, `W8/W16/W32`, cópia, strings, ganchos de I/O | 4 |
| `Cpu.cs` | `static class Cpu` | os 32 registradores MIPS, `Hi`, `Lo`, `Pc`, constantes `SP`, `RA`… | 4 |
| `Quadro.cs` | `struct Quadro : IDisposable` | reserva espaço na pilha emulada para variáveis locais cujo endereço é usado | 4 |
| `Ghidra.cs` | `static class Ghidra` | funções auxiliares que aparecem no C do Ghidra: `CONCAT22`, `trap`, `setCopReg`… | 4 (GTE: 5) |
| `Ps1Attribute.cs` | atributo `[Ps1(endereço)]` | marca um método como implementação de uma função do PS1 | 4 |
| `Despacho.cs` | `static class Despacho` | tabela endereço → método C#; `Chamar(endereco, args)` | 4 |
| `CarregadorExe.cs` | `static class CarregadorExe` | lê um PS-X EXE e copia para a RAM | 4 |
| `SaltoLongo.cs` | `class SaltoLongoException` | `setjmp`/`longjmp` no modo nativo | 4 |
| `Gte.cs` | `static class Gte` | emulação do coprocessador de geometria (COP2) | 5 |
| `Mips.cs` | `static class Mips` | interpretador MIPS R3000 | 6 |
| `Verificador.cs` | `static class Verificador` | modo verificação (compara MIPS × C#) | 8 |

### FF1.Psx (namespace `FF1.Psx`)

Todas as funções de biblioteca ficam numa única classe parcial `public static partial class PsyQ`,
dividida em arquivos por biblioteca. O nome do método C# é **igual** ao nome PsyQ (`DrawOTag`,
`CdRead`, `memset`…), assim o código do jogo traduzido chama `DrawOTag(...)` igual ao C.

Três tratamentos (detalhes no começo de `docs/fases/FASE_7_PLATAFORMA.md`): **HLE** (reimplementado
em C#, com `[Ps1]`), **PORTAR** (traduzido do C, com `[Ps1]`) e **HARDWARE** (o código original roda no
interpretador e o C# emula os registradores — usado no som).

| Arquivo | Conteúdo | Tarefa |
|---|---|---|
| `Plataforma.cs` | interface `IJanela`, `JanelaNula`, relógio virtual | T7.1 |
| `Hardware/Roteador.cs` | encaminha acessos a `0x1F801xxx` para quem emula | T7.2 |
| `PsyQ.Libc.cs` | `memset`, `memcpy`, `strcpy`, `sprintf`… (HLE) | T7.3–T7.4 |
| `Portadas/F_<END>_<nome>.cs` | funções de biblioteca portadas do C (`rand`, `SetPolyF4`, `GetTPage`, `RotTrans`…) | T7.5, T7.24, T7.25 |
| `PsyQ.Sistema.cs` | eventos, seções críticas, callbacks, `VSync`, `InterrupcaoVBlank`, `Esperar`, RCnt (HLE) | T7.6–T7.8 |
| `Controles.cs`, `PsyQ.Controle.cs` | `InitPAD`, `StartPAD`…; buffers do controle (HLE) | T7.10 |
| `Cd/ImagemCd.cs`, `Cd/Iso9660.cs`, `Cd/MusicaCd.cs`, `PsyQ.Cd.cs` | CD: setores, arquivos, música CD-DA, API `Cd*` (HLE) | T7.11–T7.14 |
| `Gpu/Gpu.cs` (+ arquivos auxiliares em `Gpu/`), `PsyQ.Gpu.cs` | VRAM 1024×512, GP0, rasterizador, `DrawOTag`, `LoadImage`, `PutDrawEnv`… (HLE) | T7.15–T7.22 |
| `PsyQ.Gte.cs` | `InitGeom` (HLE) | T7.25 |
| `Cartao/*.cs`, `PsyQ.Cartao.cs` | Memory Card: `open/read/write/…`, `_card_*` (HLE) | T7.26–T7.27 |
| `Hardware/Spu.cs`, `Hardware/Dma4.cs`, `Spu/Voz.cs` | registradores do SPU, DMA 4, vozes ADPCM, ADSR (HARDWARE) | T7.28–T7.30 |
| `Audio.cs` | mistura vozes + CD-DA e envia à janela | T7.31 |
| `PsyQ.Float.cs` | `__addsf3`, `__divsf3`, `__fixsfsi`, `__floatsisf` (HLE) | T7.33 |
| `PsyQ.SpuPontes.cs` | `Spu*` chamando a função original pelo interpretador (sem `[Ps1]`) | T7.34 |

### FF1.Game (namespace `FF1.Game`)

- `GlobalUsings.cs` — usings globais e apelidos de tipo do Ghidra (fase 4).
- `Funcoes/Nxx/F_<ENDERECO>_<nome>.cs` — um arquivo por função portada, todas dentro de
  `public static partial class Jogo`. `xx` é o nível na fila (fase 9).

### FF1.App (namespace `FF1.App`)

| Arquivo | Conteúdo | Fase |
|---|---|---|
| `Program.cs` | lê a linha de comando, inicializa tudo, roda o jogo | 8 |
| `Opcoes.cs` | parâmetros de linha de comando | 8 |
| `JanelaRaylib.cs` | implementa `IJanela` com Raylib (janela 4:3, teclado/controle, áudio) | 7C/7D |
| `JanelaNula.cs` | implementa `IJanela` sem janela (testes e verificação em lote) | 7C |
| `Boot.cs` | carrega o GAME.EXE e começa a execução no modo escolhido | 8 |
| `ConfiguracaoUsuario.cs`, `ArmazenamentoConfiguracao.cs` | preferências versionadas e persistência atômica | 10.1 |
| `LauncherRaylib.cs` | interface pré-jogo e transição para o boot | 10.1–10.8 |

Na fase 10, o launcher e a configuração persistente também pertencem a `FF1.App`. Eles escolhem opções
da plataforma antes de chamar o `Boot`, sem guardar ou alterar estado interno do jogo. Controles, vídeo,
cartões e transporte online entram por interfaces da plataforma; lógica original continua em
`FF1.Game`/MIPS.

Linha de comando do `FF1.App` (definida na fase 8; padrão nativo desde a T11.6):

```
FF1.App.exe [--modo nativo|hibrido] [--sem-janela] [--quadros N] [--entrada arquivo.txt]
            [--verificar 8001F468,80029A40 | --verificar-feitas] [--max-verificacoes N]
            [--log-hardware] [--velocidade-maxima]
```

Sem `--modo`, o launcher e a linha de comando rodam no **nativo**. `--sem-csharp-do-jogo`,
`--ligar-somente`, `--verificar` e `--verificar-feitas` só existem no híbrido: use-as com
`--modo hibrido` (sem ele, o `FF1.App` recusa a execução e diz isso).

### Comparação de quadros

Dois scripts em `ferramentas/` comparam o hash da RAM (FNV, sem a pilha) quadro a quadro contra a
**referência MIPS pura** (`--modo hibrido --sem-csharp-do-jogo`, com `--relogio-por-quadro`). Os dois
usam o mesmo cache da referência em `%TEMP%\ff1_comparar_quadros\cache` (chave: SHA-256 das DLL menos
`FF1.Game.dll`, do `GAME.EXE`, do roteiro e da quantidade de quadros) e não comparam quadros marcados
`FORCADO` na referência.

| Script | Lado testado | Uso típico |
|---|---|---|
| `comparar_quadros.ps1` | `--modo hibrido` com o C# do jogo ligado (todo ou `-Ligar LISTA`); passa `--modo hibrido` explicitamente desde a T11.6 | fase 9; `-Lote` = `fase1.txt` 41400 + `reset.txt` 29000 em paralelo |
| `comparar_nativo.ps1` (T11.4) | `--modo nativo` (sem interpretador; endereço sem C# encerra a execução) | fase 11 |

```powershell
powershell -ExecutionPolicy Bypass -File "C#FF1\ferramentas\comparar_nativo.ps1" -Roteiro "C#FF1\roteiros\fase1.txt" -Quadros "300,3000,20000"
```

`comparar_nativo.ps1` aceita `-Roteiro` (padrão `fase1.txt`), `-Quadros` (um número ou lista separada
por vírgula; cada valor vira uma execução em paralelo) e `-SemCache`. Informa `IGUAIS` (com quantos
quadros `FORCADO` foram pulados), `DIFERENTE no quadro N` (primeiro divergente, com as duas linhas de
hash) ou a execução que falhou e sua pasta, onde ficam `saida.log` e `erro.log` (no modo nativo, o
erro diz o endereço PS1 sem C#). Sai com código 0 só quando tudo é igual. As pastas de trabalho
(`nref1`, `nat1`, …) são fixas dentro de `%TEMP%\ff1_comparar_quadros`: não rode duas instâncias ao
mesmo tempo (nem junto com `comparar_quadros.ps1`).

### FF1.Tests (namespace `FF1.Tests`)

Um arquivo de teste por arquivo testado: `MemTests.cs`, `GteTests.cs`, `MipsTests.cs`,
`GpuTests.cs`, `CdRomTests.cs`, etc.

## 5. Convenções de código (resumo — detalhes em `03_TRADUCAO_C_PARA_CSHARP.md`)

- Endereço = `uint`. Sempre.
- Funções do jogo: `public static` dentro de `public static partial class Jogo`, nome do Ghidra,
  atributo `[Ps1(0x...)]`.
- Funções PsyQ: `public static` dentro de `public static partial class PsyQ`, nome PsyQ,
  atributo `[Ps1(0x...)]` com o endereço do `GAME.EXE.hle`.
- Parâmetros e retornos: tipos inteiros C# equivalentes aos do Ghidra (tabela no documento 03).
- Todo estado do jogo fica na RAM emulada. **Proibido** guardar estado do jogo em campos `static`
  do C# (o verificador não enxerga e o jogo quebra). A plataforma (fase 7) pode ter estado próprio
  (VRAM, vozes do SPU, posição do CD), porque isso é "hardware".

## 6. Fluxo de uma chamada no modo híbrido

```
Mips (interpretador) executa "jal 0x8001F468"
   └─ Despacho.Tem(0x8001F468)?  ── não ──► interpretador continua dentro do MIPS original
                                 └─ sim ──► lê a0..a3 (+ pilha), chama Jogo.object_damage_player(...)
                                            em C#, põe o retorno em v0, continua em ra
Jogo.algumaFuncao (C#) chama Despacho.Chamar(ponteiro, args) para um ponteiro de função
   └─ Despacho.Tem(ponteiro)? ── sim ──► chama o C#
                              └─ não ──► Mips.Chamar(ponteiro, args) roda o original
```
