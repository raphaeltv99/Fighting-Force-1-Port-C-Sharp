# Fase 9 — Porte das funções do jogo

Objetivo da fase: traduzir e verificar funções do jogo quando uma tarefa posterior realmente precisar
delas. O porte sequencial das **931 funções** foi pausado por decisão do usuário em 2026-11-16; o modo
híbrido continua sendo a base executável do projeto.

Não porte funções apenas para avançar a fila. Uma tarefa de launcher, vídeo, controle, save ou online
deve primeiro demonstrar por que precisa interceptar determinada função. Confirmada a necessidade,
porte o menor conjunto possível na branch dedicada exclusivamente ao porte de funções e aplique
integralmente a receita abaixo. O
progresso histórico continua sendo consultado com `fila.py status`.

Antes de começar: leia de novo o `docs/03_TRADUCAO_C_PARA_CSHARP.md` inteiro.

---

## A receita (faça exatamente assim para cada função)

### Passo 1 — Pegar a próxima função
```powershell
Set-Location "D:\Games\Fighting Force Collection"
python -I "C#FF1\ferramentas\fila.py" proxima
```
Anote: endereço, nome, tamanho, caminho do `.c`, caminho do `.cs`.
- Se aparecer "ATENÇÃO: chama funções ainda não portadas" → `fila.py bloquear` com o motivo e pegue a próxima.
- Se o tamanho for maior que 1500 bytes → leia a seção "Funções grandes" antes.

### Passo 2 — Ler o C de referência
Abra o `.c` inteiro. Leia o cabeçalho: `chama` (funções) e `globais referenciadas` (com tamanhos).
Marque mentalmente: há `code *`? array local ou `&local`? `goto`? operador vírgula? laço de espera?
Cada um tem uma seção no documento 03.
Se o `.c` tem o aviso "Globals starting with '_' overlap smaller symbols", confira a largura de cada
escrita/leitura no assembly antes de escolher `W32/W16/W8`:
`python -I "C#FF1\ferramentas\desmontar.py" <ENDERECO> --acessos` (ver `01_FATOS`, T9.1).

### Passo 3 — Escrever o C#
**Desde 2026-11-14 (T9.1, lote 4 em diante):** gere o rascunho com o tradutor e revise-o, em vez
de copiar o modelo e digitar: `python -I "C#FF1\ferramentas\traduzir.py" <ENDERECO>`. Resolva
cada `#error REVISAR`, leia o `.cs` inteiro contra o `.c` e siga do Passo 4. Tudo sobre o tradutor
(decisão, regras, riscos, validação): `docs/05_TRADUTOR.md`. O texto abaixo continua valendo para
a revisão e para o que o tradutor marcar.
**Conferidor (2026-11-14, "modo sombra"):** depois do rascunho e antes da revisão manual, rode
`python -I "C#FF1erramentas\conferir_traducao.py" <ENDERECO>` e anote o que ele aponta. A revisão
manual completa continua obrigatória até a regra mudar (veja `docs/05_TRADUTOR.md`, seção 9).

Copie `docs/modelos/MODELO_FUNCAO.cs` para o caminho do `.cs` indicado pelo `proxima` (crie a pasta
`Nxx` se não existir). Traduza **linha por linha, na mesma ordem**. Não pule nada, não junte nada.

### Passo 4 — Compilar
```powershell
Set-Location "D:\Games\Fighting Force Collection\C#FF1\src"
dotnet build
```
Corrija até `0 Erro(s)`. Erros comuns: tabela "Erros de compilação" abaixo.

### Passo 5 — Conferência automática
```powershell
Set-Location "D:\Games\Fighting Force Collection"
python -I "C#FF1\ferramentas\fila.py" conferir <ENDERECO>
```
Tem que dar `CONFERÊNCIA OK`. Se faltar algo, **é quase sempre um erro de verdade**: confira de novo.
Só use `// conferir-ignora:` quando tiver certeza, e escreva o porquê ao lado.

### Passo 6 — Conferência manual
Faça a lista da seção 13 do documento 03.

### Passo 7 — Marcar FEITO
```powershell
python -I "C#FF1\ferramentas\fila.py" concluir <ENDERECO>
```

### Passo 8 — Verificar (a cada 10 funções concluídas, ou ao fim de cada nível)
1. Funções **puras** (`PUREZA.tsv` = SIM):
   ```powershell
   Set-Location "D:\Games\Fighting Force Collection\C#FF1\src"
   dotnet run --project FF1.App -c Release -- --modo hibrido --sem-janela --entrada ..\roteiros\fase1.txt --quadros 3000 --verificar-feitas
   ```
   Abra `verificacao_resultado.tsv`. Para cada função com `iguais ≥ 1` e `diferentes = 0`:
   `fila.py verificado <ENDERECO>`. Com `diferentes ≥ 1`: leia o `verificacao.log`, ache o erro, corrija,
   rode de novo. Com `verificadas = 0`: a função não foi chamada nesse roteiro — tente `roteiros\demo.txt`
   (modo demonstração) com `--quadros 20000`; se mesmo assim não for chamada, deixe como FEITO.
2. Funções **impuras**: `powershell -ExecutionPolicy Bypass -File "C#FF1\ferramentas\comparar_quadros.ps1"`.
   Ao fim de cada lote rode `-Lote` (desde 2026-11-14): `fase1.txt` 41400 + `reset.txt` 29000 em paralelo,
   com a referência sem C# guardada em cache (~3,5–4 min em vez de ~10). Substitui as antigas três
   comparações (3000, 41400 e reset 29000): os 3000 quadros são o começo dos 41400. Ver
   `docs/05_TRADUTOR.md`, seção 5.
   `IGUAIS` → marque as impuras novas como `verificado`. Diferente → bisseção (T8.9).

**Micro-rodadas paralelas (desde 2026-11-15):** siga `docs/06_LOTES_PARALELOS.md`. Só a coordenadora
altera a fila e roda as comparações de quadros do conjunto integrado; as trabalhadoras fazem tradução,
revisão, build e conferência em seus `.cs`. Não rode instâncias simultâneas de `comparar_quadros.ps1`,
pois elas compartilham a mesma pasta temporária.

**Importante:** verifique **logo** depois de portar, enquanto quem chama a função ainda roda em MIPS.
Quando a função que chama for portada, ela passa a chamar a C# diretamente, e o verificador por função
não a vê mais.

### Passo 9 — Registrar
Uma linha no Diário a cada sessão: quantas funções feitas/verificadas e qualquer coisa aprendida.
Nomes que você deduziu → `NOMES_DEDUZIDOS.md` (com `// ?` no código). Fatos comprovados → `01_FATOS`.

---

## Erros de compilação comuns

| Erro | Causa | Solução |
|---|---|---|
| CS0266 "Não é possível converter implicitamente 'int' em 'uint'" | mistura de tipos | cast explícito, mantendo o comportamento do C (doc 03, 7.4) |
| CS0029 "Não é possível converter 'int' em 'bool'" | `if (x)` do C | `if (x != 0)` (doc 03, 7.1) |
| CS0159 "Não existe rótulo ... no escopo" | `goto` para dentro de um bloco | doc 03, seção 8 |
| CS0163 "O controle não pode passar de um rótulo case" | `case` sem `break` | `goto case X;` ou `break;` conforme o C |
| CS0103 "O nome 'FUN_8001xxxx' não existe" | função chamada ainda não portada | não deveria acontecer na ordem da fila: `fila.py bloquear` |
| CS0103 com nome de PsyQ | falta na plataforma | registre em BLOQUEIOS.md (fase 7 incompleta) |
| CS0165 "variável local não atribuída" | o C não inicializa (o MIPS tem lixo) | inicialize com 0 e comente `// C não inicializa` |
| CS0121 "chamada ambígua" | `W32(end, valor)` com valor `long`/misto | cast para `uint` ou `int` |
| CS0019 "operador não pode ser aplicado" | `uint` com `int` negativo, `<<` com `uint` | casts; `<<` exige contagem `int` |

---

## Funções grandes (> 1500 bytes)

- Traduza em blocos de ~50 linhas do C. Depois de cada bloco: `dotnet build`.
- Mantenha os comentários de onde está: `// --- trecho 3/7 (linhas 120–170 do .c) ---`.
- Não divida a função em várias funções C#.
- Ao final, `fila.py conferir` é obrigatório (é onde mais se esquece constante).

---

## Casos especiais

### `setjmp` / `longjmp` (fazer ANTES da ordem 347 da fila)

`main` (0x80015C6C, ordem 929) usa `setjmp(&DAT_80094298)` para recomeçar o jogo. Três funções fazem
`longjmp(&DAT_80094298, 0)`: `FUN_8005f5ac` (ordem 347), `FUN_8005f23c` (ordem 475) e `FUN_80050270`
(ordem 791) — todas portadas **antes** de `main`.

Nessas três, no C#, `longjmp(&DAT_80094298, 0);` vira:
```csharp
throw new SaltoLongoException(0x80094298, 0);   // longjmp
```

Para isso funcionar no modo híbrido (main ainda em MIPS), faça **T9.0** antes de chegar na ordem 347:

#### T9.0 — longjmp atravessando o interpretador

**Passos:** no `Mips`, conte a profundidade de `Executar` (campo `static int profundidade`, `++` ao
entrar, `--` no `finally`). Só no nível **mais externo** (profundidade 1), envolva o laço num
`try/catch (SaltoLongoException e)`: ao capturar, faça `R[4] = e.Buffer; R[5] = (uint)e.Valor;`
e **continue o laço** com `pc = 0x8006DD8C` (o `longjmp` original, que restaura os registradores
salvos pelo `setjmp` e salta para dentro da `main`), `proximo = pc + 4`. Níveis internos não capturam
(a exceção desfaz as chamadas C# e MIPS do meio, como o longjmp real faz).

**Verificação:** teste com programa MIPS próprio é difícil; use o jogo: porte `FUN_8005f5ac`, rode o
`fase1.txt` até um "game over" ou volta ao menu (peça ao usuário um roteiro que perca a partida:
`roteiros\gameover.txt`) e confirme que o jogo volta ao título sem exceção no log.

### `main` (0x80015C6C)
1. Na `main`: o trecho entre o `LAB_` do setjmp e o fim do laço vira
   ```csharp
   while (true)
   {
       try
       {
           // ... corpo depois do setjmp, como no C (o retorno do setjmp aqui é 0) ...
       }
       catch (SaltoLongoException e) when (e.Buffer == 0x80094298)
       {
           // longjmp chegou: volta ao começo do laço (o setjmp "retorna" e.Valor; o C ignora o valor)
       }
   }
   ```
   Releia o C para confirmar que o retorno do setjmp é ignorado; se não for, use `e.Valor`.
2. `setjmp`/`longjmp` **não** ganham `[Ps1]` em C#: enquanto `main` for MIPS, elas rodam em MIPS.
   A chamada `setjmp(&DAT_80094298)` some do C# da `main` (o `try` faz o papel dela); escreva
   `// conferir-ignora: setjmp` com a explicação.

### Funções com `in_at`, `extraout_at`, `halt_baddata`
`fila.py bloquear <END> "artefato do Ghidra: <qual>"`. Serão resolvidas olhando o assembly
(usuário ou IA mais forte).

### Funções que o Ghidra não terminou (`// DECOMPILE FAILED`)
Bloqueie com o motivo.

---

## Estado da fase a partir de 2026-11-16

- T9.1 encerrou a etapa de porte antecipado com 97/190 funções do N00 portadas.
- T9.2–T9.5 ficam **adiadas**, não canceladas.
- A fila não define mais a próxima tarefa do projeto.
- Um porte sob demanda continua exigindo C de referência, revisão, build, `fila.py conferir`, verificador
  diferencial e comparação de quadros.
- A conclusão integral da fila será retomada apenas quando o usuário abrir uma frente específica para o
  modo nativo.

## T9.1 — Base do modo híbrido (encerrada com 97/190 funções N00)

A etapa antecipada terminou com o modo híbrido validado. As 93 funções N00 não concluídas permanecem na
fila e só serão selecionadas quando uma tarefa posterior demonstrar a necessidade.

## T9.2 — Níveis 1 a 4 (adiada)

Quando retomada, use a mesma receita até `N04` completo.

## T9.3 — Níveis 5 a 16 (concluída)

Concluída nos lotes 41–54; resultados registrados em `PROGRESSO.md`.

## T9.4 — Níveis 17 e 18 (`main` e a última; concluída)

Concluída nos lotes 55–56; resultados registrados em `PROGRESSO.md`.

## T9.5 — Fechamento do porte integral (concluída)

**Verificação:** `fila.py status` → `PENDENTE 0`, `BLOQUEADO 0` (os bloqueios precisam ter sido
resolvidos com ajuda); `comparar_quadros.ps1` com `fase1.txt` e com `demo.txt` (20000 quadros) dá `IGUAIS`.
