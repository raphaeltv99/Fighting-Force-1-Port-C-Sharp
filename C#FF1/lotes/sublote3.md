# Sub-lote 3 — ordens 90–98 (rodada 1, 2026-11-14)

Branch `claude/sublote-3-f0d5f7`. 9 funções do N00, 5912 bytes, todas puras (`PUREZA.tsv` = SIM).

| endereço | status final | conferidor no rascunho | achado só da revisão manual | achado só da verificação | decisões (REVISAR etc.) |
|---|---|---|---|---|---|
| `8004348C` | FEITO (não chamada) | OK | — | — | — |
| `80044D88` | FEITO (não chamada) | OK | — | — | função vazia (`return`) |
| `80044D90` | FEITO (não chamada) | LER (divisão, C:83) | **erro de compilação** do rascunho (CS0221): `S16((uint)(unchecked((int)0x800802D0u)) + uVar5)` — constante negativa convertida para `uint` em contexto constante. Trocado por `S16(0x800802D0u + uVar5)` (mesmo valor); idem `0x800806D0`. Não é erro de lógica, o compilador pega | — | divisão `/ 0x30000`: divisor constante (assembly: multiplicação mágica `0x2AAAAAAB`, `sra 15`), nunca 0 nem −1; o produto `(short)x * (iVar4 + 0x30000)` pode passar de 32 bits, mas o MIPS também usa só o `mflo` (32 bits) antes da divisão e o C# é `unchecked` (sem `CheckForOverflowUnderflow`): mesmo resultado. Não bloqueia |
| `800456CC` | **VERIFICADO** | OK | — | — | 108 atribuições conferidas por script contra o `.c` (destino, valor, ordem) e contra o assembly (`sw`/`sh`: os 3 `W16` são `sh`) |
| `80045BE4` | **VERIFICADO** | ERRO `revisar` (`uRam800af310` desconhecido) | — | — | `uRam800af310` = `U32(0x800AF310)`: o assembly faz `lw v0, 0(a2)` com `a2 = t0 = 0x800AF310` logo depois do laço de cópia (`0x800AEE90 + 0x48 × 16`); 4 bytes. 205 atribuições diretas e os 5 laços conferidos por script/leitura. **Depois da revisão o conferidor dá ERRO falso** (ver abaixo) |
| `80046244` | **VERIFICADO** | OK | — | — | 199 atribuições conferidas por script: destino, valor, largura do cabeçalho e do `sw`/`sh` do assembly (nenhuma junção de `sh` pelo Ghidra) |
| `800472A8` | FEITO (não chamada) | OK | — | — | retorno `bool` (o `Despacho` já converte `bool` ↔ 1/0); comparações com sinal conferidas (`slt`, `lh`, `blez`) |
| `8004732C` | FEITO (não chamada) | OK | — | — | idem |
| `800473B0` | **VERIFICADO** | OK | — | — | idem |

## Verificação
- build: `dotnet build -c Release` 0 avisos, 0 erros; `fila.py conferir` CONFERÊNCIA OK nas 9.
- conferidor depois da revisão: 0 ERRO em 8 funções; `80045BE4` com 2 ERRO `acesso` **falsos** (leitura
  `U32(0x800AF310)` que o C escreve como `uRam800af310`; ver proposta 2). `80044D90`: 1 LER (divisão, revisada).
- verificador, `fase1.txt` 41400, até 10 chamadas: `800456CC` 1/1/0, `80045BE4` 1/1/0, `80046244` 1/1/0,
  `800473B0` 10/10/0 (verificadas/iguais/diferentes) → VERIFICADO. Não chamadas (0/0/0): `8004348C`,
  `80044D88`, `80044D90`, `800472A8`, `8004732C`; de novo com `demo.txt` 20000: também 0/0/0 → ficam FEITO.
- `comparar_quadros.ps1 -Lote` (com tudo ligado): `fase1.txt` 41400 **IGUAIS**, `reset.txt` 29000 **IGUAIS**.
- Nenhum achado só da verificação.

## Achados para o tradutor/conferidor (proposta de regra)

1. **Tradutor — `(uint)(unchecked((int)0x8xxxxxxxu))` não compila** (CS0221) quando o `.c` tem
   `*(short *)((int)&DAT_x + uVar)` com `uVar` `uint`: o tradutor converte o endereço para `int` e de
   volta para `uint` numa expressão constante. Proposta: quando o outro operando é `uint`, emitir
   `0x8xxxxxxxu + uVar` direto (ou `unchecked((uint)(int)...)`). Achado pelo compilador (CS0221), não por
   erro de lógica (`80044D90`, linhas 90–91).
2. **Conferidor — falso positivo com `uRam8xxxxxxx`**: o Ghidra escreve uma leitura de endereço fixo
   como identificador `uRam800af310` (sem `DAT_`). O tradutor já marca `REVISAR`; resolvido como
   `U32(0x800AF310)`, o conferidor acusa `ERRO [acesso] ... 1 leitura(s) de memória do C# sem par no C`
   (C:493/C#:209 e C:510/C#:227). Proposta: tratar `[a-z]*Ram8xxxxxxx` do C como leitura de endereço fixo
   com a largura do tipo (`u`/`i` = 4, `us`/`s` = 2, `b`/`c` = 1 — conferir com o assembly), e no tradutor
   gerar `U32(0x8xxxxxxx)` já conferido pelo `lw` do assembly. O mesmo padrão aparece em `800593FC`,
   `80067BAC` (sub-lote 5) e `80074848`. Sem mecanismo de ignorar no conferidor, o ERRO ficou: **a função
   está correta** (lê o mesmo endereço e largura que o `lw`), por isso foi concluída mesmo assim.
3. Funções grandes "de tabela" (`800456CC`, `80045BE4`, `80046244`: 100–200 atribuições de constante a
   global) foram revisadas com um script descartável (no scratchpad, não em `ferramentas/`) que pareia
   cada `DAT_x = v` do `.c` com o `Wn(0x…, v)` do `.cs` e com o `sw/sh/sb` do assembly. Proposta: o
   conferidor fazer essa conferência de valor+largura+ordem por atribuição de constante (hoje ele não
   confere o valor das constantes, só o `fila.py conferir` confere a presença).

## Nomes deduzidos e fatos (para NOMES_DEDUZIDOS / 01_FATOS)

Só suposições (`// ?`), não colocadas no código:
- `FUN_800456cc` ? preenche a tabela de nomes de arquivos do CD (`\STGFILES\STAGE22.WAD;1`,
  `\CHAR\CHARS11.WAD;1`, `\DEMOS\000.DEM;1`, `\AID\LEV11.MVS;1`, `\AII\LEV11.INT;1`, `LOGO.PDT`...) e
  zera `0x800943AC/0x800943F4/0x8009431C`.
- `FUN_80045be4` ? inicializa tabelas de ponteiros de função de 0x121 entradas (`0x800AEE90`, copiada para
  `0x8009CD48` e `0x80099F40`; `0x800B3E90`; `0x8009E3D0`) com padrões e substituições.
- `FUN_80046244` ? inicializa constantes de 16 bits (tabelas em `0x8009EA38…`, `0x8009EB1C…`, `0x800944E0…`).
- `FUN_800472a8`/`8004732c`/`800473b0` ? testes de limite de uma coordenada contra `0x800B4340`/`0x800B4348`
  (dentro de `g_chars` = `0x800B4318`, deslocamentos +0x28/+0x30) e `0x800B4434`/`0x800B443C`
  (`g_chars` + 0xF4 + 0x28/+0x30, ou seja o 2º personagem), com `0x800B435A`/`0x800B444E` (+0x42 de cada:
  a vida, pelo `01_FATOS`) > 0 e `0x800940B0 == 1` (? 1 jogador).
- `FUN_8004348c` ? avança uma posição (+4, +0xC) pelo seno/cosseno da tabela `0x800802D0` com o ângulo
  em +0x10 (e soma 0x20 ao ângulo).

## Bloqueios

Nenhum.
