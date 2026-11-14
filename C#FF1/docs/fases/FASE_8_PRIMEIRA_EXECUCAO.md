# Fase 8 — Primeira execução (modo híbrido) e ferramentas de verificação

Objetivo da fase: rodar o `GAME.EXE` original inteiro pelo interpretador, com a plataforma C#,
até dar para jogar. Depois, construir as duas ferramentas que vão conferir cada função portada na
fase 9: o **verificador por função** e a **comparação de quadros**.

Esta fase é de **depuração**: o jogo vai parar em lugares que ninguém previu. O processo para cada
problema está na seção "Como depurar" (T8.4). Paciência e um problema por vez.

---

## T8.1 — Opções de linha de comando e boot

**Pré-requisitos:** T7.35.

**Passos:**
1. `src/FF1.App/Opcoes.cs`: classe `Opcoes` com propriedades e um `static Opcoes Ler(string[] args)`:

| Opção | Propriedade | Padrão | Significado |
|---|---|---|---|
| `--modo hibrido|nativo` | `Modo` | `hibrido` | fase 10 implementa o nativo |
| `--sem-janela` | `SemJanela` | false | usa `JanelaNula` |
| `--quadros N` | `Quadros` | 0 (sem limite) | para depois de N VBlanks |
| `--velocidade-maxima` | `VelocidadeMaxima` | false (true se `--sem-janela`) | não espera 1/60 s |
| `--dados CAMINHO` | `PastaDados` | procurada (abaixo) | pasta `C#FF1/dados` |
| `--entrada ARQ` | `ArquivoEntrada` | — | reproduz um roteiro de botões (T8.7) |
| `--gravar-entrada ARQ` | `GravarEntrada` | — | grava os botões apertados (T8.7) |
| `--log-hardware` | `LogHardware` | false | registra todo acesso a hardware |
| `--verificar LISTA` | `Verificar` | — | endereços separados por vírgula (T8.8) |
| `--verificar-feitas` | `VerificarFeitas` | false | verifica todas as FEITO puras (T8.8) |
| `--max-verificacoes N` | `MaxVerificacoes` | 3 | chamadas verificadas por função |
| `--sem-csharp-do-jogo` | `SemCSharpDoJogo` | false | desliga todas as funções do FF1.Game (T8.9) |
| `--ligar-somente LISTA` | `LigarSomente` | — | liga só estas funções do FF1.Game (T8.9) |
| `--hash-quadros ARQ` | `HashQuadros` | — | grava um hash da RAM a cada quadro (T8.9) |
| `--teste-janela`, `--teste-gpu`, `--teste-som` | | | modos da fase 7 |

   Procura da pasta de dados: sobe a partir de `AppContext.BaseDirectory` até achar uma pasta que
   contenha `dados/iso/GAME.EXE`.
2. `src/FF1.App/Boot.cs` com `public static int Rodar(Opcoes o)`, nesta ordem:
   1. `Log.Info` com a linha de comando;
   2. `Mem.Zerar(); Cpu.Reiniciar(); Gte.Reiniciar();`
   3. `Despacho.Registrar(typeof(FF1.Psx.PsyQ).Assembly)` e `Despacho.Registrar(typeof(FF1.Game.Jogo).Assembly)`
      — escreva no log quantos registrou de cada;
   4. aplique `--sem-csharp-do-jogo` / `--ligar-somente` (com `Despacho.Desligar` nos endereços do FF1.Game);
   5. `Mips.Instalar(); Roteador.Instalar(); PsyQ.Instalar();` (o `Instalar` do T7.7) ;
   6. abra o CD (`ImagemCd`, `Iso9660`) com a pasta de dados;
   7. janela: `Plataforma.Janela = o.SemJanela ? new JanelaNula() : new JanelaRaylib();`
      `Plataforma.VelocidadeMaxima = o.VelocidadeMaxima;`
   8. `var info = CarregadorExe.Carregar(Path.Combine(pastaDados, "iso", "GAME.EXE"));`
   9. `Cpu.R[Cpu.SP] = 0x801FFFF0; Cpu.R[Cpu.RA] = Mips.Sentinela;`
   10. `Mips.Executar(info.Pc0);` dentro de `try/catch`:
       - `FimDaExecucaoException` (crie: lançada pelo VBlank quando `Plataforma.Quadros >= o.Quadros > 0`)
         → `Log.Info("Fim: N quadros")`, retorna 0;
       - qualquer outra exceção → `Log.Erro` com a mensagem, `Cpu.Pc`, o rastro (T8.2), retorna 1.
3. `Program.Main` chama `Boot.Rodar(Opcoes.Ler(args))` (mantendo os modos de teste da fase 7).

**Verificação:** `dotnet build` com 0 erros. Ainda não precisa rodar o jogo.

---

## T8.2 — Rastro para depuração

**Pré-requisitos:** T8.1.

**Passos:** no `Mips`:
- um vetor circular com os últimos **64** PCs executados e os últimos **32** destinos de `JAL/JALR`
  (com o `ra`);
- `public static string Rastro()` que devolve esses dados formatados, um por linha, com o nome da
  função quando o Despacho conhece (`Despacho.Nome`).
Com `--log-hardware`, o `Roteador` escreve **todo** acesso a hardware (`Log.Info`), não só o primeiro.

**Verificação:** um teste que roda um programa que acaba numa instrução inválida (`0xFFFFFFFF`) e confere
que `Rastro()` contém o PC da instrução.

---

## T8.3 — Marco M1: rodar 300 quadros sem janela

**Pré-requisitos:** T8.2.

**Passos:**
```powershell
Set-Location "D:\Games\Fighting Force Collection\C#FF1\src"
dotnet run --project FF1.App -c Release -- --sem-janela --quadros 300
```
O log fica em `src/FF1.App/bin/Release/net8.0/ff1.log` (ou na pasta de onde rodou).

**Verificação:** a última linha do log é `Fim: 300 quadros` e o código de saída é 0. Copie para o
Diário: (a) as linhas de `CdSearchFile` (quais arquivos o jogo abriu); (b) quantos avisos diferentes
apareceram.

**Se der errado:** siga T8.4 até passar. Esta tarefa só fica `[x]` quando os 300 quadros rodarem.

---

## T8.4 — Como depurar (procedimento, use sempre que travar)

Não é uma tarefa com `[x]` própria: é o método para T8.3, T8.5 e T8.6.

1. **Leia o fim do log.** Classifique o problema:

| Sintoma no log | Causa provável | O que fazer |
|---|---|---|
| `Instrução MIPS desconhecida 0x... em 0x...` | falta instrução no interpretador, ou o PC foi parar em dados | `onde.py <PC>`; se o PC está fora de função, olhe o `Rastro()` para ver quem saltou para lá |
| `Leitura/Escrita de hardware não tratada em 0x1F80xxxx, PC=0x...` | uma função de biblioteca ainda roda em MIPS e mexe em hardware | `onde.py <PC>` → nome da função de biblioteca. Se não é SPU, ela (ou quem a chamou) precisa de HLE: implemente seguindo o padrão da fase 7 e registre `[Ps1]` |
| `BIOS B(xx) chamada por ra=0x...` | biblioteca chamou a BIOS | `onde.py <ra>` → implemente HLE para essa função de biblioteca |
| `Comando GTE 0x... não implementado` | comando do GTE fora da lista | registre em BLOQUEIOS.md |
| `Não existe versão C# ... e o interpretador...` | Despacho sem `Mips.Instalar()` | confira o Boot |
| o programa não termina (sem `Fim:`) | laço infinito | rode com `--quadros 5` e veja se os quadros avançam no log; se não, o jogo está esperando algo (um bit de hardware, um evento, um callback). `onde.py` no PC que mais aparece no `Rastro()` |
| exceção .NET (IndexOutOfRange, NullReference…) | bug no C# da plataforma | corrija o C#; escreva um teste que reproduz |

2. **Corrija uma coisa por vez**, rode de novo, anote no Diário o que era e o que mudou.
3. **Nunca** "conserte" escrevendo valores mágicos na RAM do jogo, nem pulando código do jogo. A causa
   está sempre na plataforma (C#), no interpretador ou no GTE.
4. Se você fez HLE de uma função de biblioteca nova e ela tem efeito fora da RAM (vídeo, CD, som,
   controle, tempo, eventos), avise o usuário em `BLOQUEIOS.md` para acrescentar o nome na lista
   `FUNCOES_COM_EFEITO` do `ferramentas/classificar_pureza.py` (você não edita `ferramentas/`).
5. Três tentativas sem progresso no mesmo problema → `BLOQUEIOS.md` e pare.

---

## T8.5 — Marco M2: primeira imagem na janela

**Pré-requisitos:** T8.3.

**Passos:**
```powershell
dotnet run --project FF1.App -c Release
```
**Verificação:** aparece alguma imagem do jogo (aviso legal, logo, tela de título). O usuário confirma.
Anote no Diário o que apareceu e em que quadro (o log diz).

**Se der errado:** tela preta mas o log mostra quadros passando → confira `PutDispEnv`/`SetDispMask`
(a exibição pode estar desligada) e se `DrawOTag` está sendo chamado (`Log.Info` temporário com contador).
Imagem com cores trocadas → confira a conversão 15 bits (T7.22). Imagem "tremida"/listrada → confira
a área exibida (x/y/w/h do DISPENV).

---

## T8.6 — Marco M3: menus, controle, fase 1 e som

**Pré-requisitos:** T8.5.

**Passos e verificação** (cada item confirmado pelo usuário e anotado no Diário):
1. "PRESS START" responde ao `Enter`.
2. Dá para navegar no menu e escolher um personagem.
3. A fase 1 carrega (o log mostra `CdSearchFile` de `STAGE11.WAD`, `CHARS11.WAD`, `MODELS11.WAD`, `SAMPS11.WAD`).
4. O personagem anda e bate; inimigos aparecem.
5. Há música (CD-DA) e efeitos sonoros.
6. Deixar o jogo parado na tela de título por ~1 minuto entra no **modo demonstração** (jogo sozinho).

Cada item que falhar: T8.4. Problemas visuais (polígonos faltando, texturas erradas) → volte aos testes
da GPU (T7.15–T7.22) e crie um teste que reproduz o caso antes de corrigir.

---

## T8.7 — Gravar e reproduzir a entrada (roteiros)

**Objetivo:** reproduzir uma partida exatamente igual, sem ninguém jogando. É a base da verificação.

**Pré-requisitos:** T8.6.

Formato do arquivo de roteiro (texto, uma linha por mudança):
```
# quadro  botões (em hexadecimal, formato PS1, 1 = pressionado)
0     0000
120   0008      <- START apertado do quadro 120…
126   0000      <- …até o 125
```
O valor vale do quadro da linha até a linha seguinte.

**Passos:**
1. `--gravar-entrada ARQ`: a `JanelaRaylib` grava uma linha toda vez que `LerBotoes(0)` muda (use
   `Plataforma.Quadros` como número do quadro).
2. `--entrada ARQ`: a janela (Raylib ou Nula) ignora o teclado da porta 0 e devolve o valor do roteiro
   para o quadro atual.
3. Crie a pasta `C#FF1/roteiros/` com:
   - `demo.txt`: só a linha `0 0000` (ninguém joga → modo demonstração);
   - `fase1.txt`: **peça ao usuário** para rodar com `--gravar-entrada roteiros\fase1.txt`, apertar START,
     escolher um personagem e jogar ~1 minuto da fase 1.

**Verificação (determinismo):** rode duas vezes
`--sem-janela --entrada ..\roteiros\fase1.txt --quadros 3000 --hash-quadros h1.txt` (e `h2.txt`).
Os dois arquivos têm que ser **idênticos** (implemente `--hash-quadros` já aqui: a cada VBlank, grave
`quadro<TAB>hash` onde hash = CRC32 ou FNV-1a de `Mem.Ram` **excluindo** `0x801E0000–0x801FFFFF`, a
região da pilha). Se não forem idênticos, algo na plataforma depende de tempo real (`Stopwatch`,
`DateTime`, `Random`): ache e troque pelo relógio virtual.

---

## T8.8 — Verificador por função (funções puras)

**Pré-requisitos:** T8.7.

**Passos:**
1. Rode `python -I "C#FF1\ferramentas\classificar_pureza.py"` (gera `C#FF1/PUREZA.tsv`).
2. `src/FF1.Runtime/Verificador.cs` (`public static class Verificador`):
   - `public static void Configurar(IEnumerable<uint> enderecos, int maxPorFuncao, string arquivoPureza)`:
     guarda os endereços a verificar **que estão marcados `SIM` no PUREZA.tsv** (os `NAO` são ignorados
     com um aviso);
   - instala-se trocando `Mips.ChamarCSharp` por um método `Interceptar(pc, args)`:
     ```
     se pc não está na lista ou já verificou maxPorFuncao vezes: return Despacho.ChamarCSharp(pc, args)
     S0 = cópia de (Mem.Ram, Mem.Scratch, Cpu.R, Cpu.Hi, Cpu.Lo, estado do Gte)
     spEntrada = Cpu.R[29]
     Despacho.Desligar(pc); rA = Mips.Chamar(pc, args); Despacho.Ligar(pc)
     A = cópia de (Ram, Scratch, Gte)
     restaura S0
     rB = Despacho.ChamarCSharp(pc, args)
     B = cópia de (Ram, Scratch, Gte)
     compara A × B, ignorando a RAM entre (spEntrada - 0x10000) e (spEntrada + 0x10)  (pilha temporária)
     compara rA × rB (se a função não é void)
     grava o resultado; restaura A (o jogo continua com o resultado ORIGINAL); return rA
     ```
     (O `Gte` precisa de métodos `Salvar()`/`Restaurar()` — acrescente.)
   - resultado: `verificacao.log` (detalhes: endereço, nome, chamada nº, até 20 bytes diferentes com
     endereço, valor original e valor C#) e `verificacao_resultado.tsv`
     (`endereco  nome  verificadas  iguais  diferentes`).
3. No Boot: `--verificar LISTA` ou `--verificar-feitas` (lê `FILA_DE_FUNCOES.tsv` e pega as FEITO) →
   `Verificador.Configurar(...)`.

**Verificação:** com `reset_game_vars` portada (T4.6): rode
`--sem-janela --entrada ..\roteiros\fase1.txt --quadros 3000 --verificar 80014498`. O
`verificacao_resultado.tsv` mostra `iguais ≥ 1` e `diferentes = 0` para `80014498`. Depois **estrague de
propósito** a versão C# (troque `0x180` por `0x181`), rode de novo: tem que aparecer `diferentes ≥ 1` e o
endereço `0x800B4360` (personagem 0 + 0x48) no `verificacao.log`. Desfaça o estrago.

---

## T8.9 — Comparação de quadros (para funções impuras)

**Pré-requisitos:** T8.8.

**Ideia:** rodar o mesmo roteiro duas vezes — com todo o C# do jogo desligado (MIPS puro) e ligado — e
comparar o hash da RAM quadro a quadro. Se forem iguais em todos os quadros, as funções C# que rodaram se
comportaram igual às originais.

**Passos:**
1. No modo de comparação o relógio não pode depender do número de instruções (o C# não executa
   instruções MIPS). Acrescente a opção `--relogio-por-quadro`: `Plataforma.Ciclos` passa a ser só
   `Quadros * 564480` e o `QuadroSemVSync` só dispara após **50 milhões** de instruções.
2. Script `ferramentas/comparar_quadros.ps1` (escreva-o — é a exceção prevista na regra 7; não
   altere os outros arquivos de `ferramentas/`):
   ```powershell
   param([string]$Roteiro = "C#FF1\roteiros\fase1.txt", [int]$Quadros = 3000, [string]$Ligar = "")
   # 1) referência: sem C# do jogo
   # 2) com C# (todas as FEITO, ou só a lista $Ligar)
   # 3) compara h_ref.txt e h_cs.txt e mostra o PRIMEIRO quadro diferente (ou "IGUAIS")
   ```
   usando `dotnet run --project ... -c Release -- --sem-janela --relogio-por-quadro --entrada $Roteiro --quadros $Quadros --hash-quadros <arq>`
   com `--sem-csharp-do-jogo` na referência e `--ligar-somente $Ligar` quando informado.
3. **Bisseção** (quando der diferente): divida a lista de funções FEITO ao meio e rode com
   `-Ligar` só a primeira metade; se continuar diferente, o culpado está nela; senão na outra. Repita
   até sobrar uma função. Anote o caminho da bisseção no Diário.

**Verificação:** com só `reset_game_vars` portada, `comparar_quadros.ps1` diz `IGUAIS` para 3000 quadros
do `fase1.txt`; com a versão estragada (T8.8) diz um quadro diferente.

---

## T8.10 — Registrar o estado da fase

**Pré-requisitos:** T8.9.

**Passos:** escreva em `docs/01_FATOS_VERIFICADOS.md` (seção "Acrescentados durante o trabalho"), com prova
(linha do log ou teste):
- quais funções de biblioteca precisaram de HLE além das 108 (se alguma);
- a ordem dos arquivos que o jogo carrega até a fase 1;
- como o jogo usa o `CdGetToc` e qual trilha de música toca no título e na fase 1;
- os endereços dos buffers de controle (`InitPAD`).

**Verificação:** a seção tem as 4 informações.
