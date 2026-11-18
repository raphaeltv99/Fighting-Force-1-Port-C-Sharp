# O tradutor automático (`ferramentas/traduzir.py`)

Gera o **rascunho** em C# de uma função do jogo a partir do C do Ghidra. Criado em 2026-11-14 a
pedido do usuário, durante a T9.1, para acelerar a fase 9 sem baixar a qualidade.

Resumo para quem só quer usar: veja **Como usar** e **O que continua obrigatório**.

---

## 1. Por que existe (a decisão)

A fase 9 tem 931 funções. A tradução segue regras fixas (doc 03): os mesmos padrões se repetem em
quase toda função (`DAT_x` → `U32/W16` pelo tamanho do cabeçalho, `p[n]` → `p + n*4`, `(char)` → `S8`,
o mesmo bloco de 8 `setCopControlWord`...). Escrever isso à mão é lento e propenso a erro de digitação.

### Alternativas pesquisadas (2026-11-14) — nenhuma serve pronta

| Ferramenta | O que faz | Por que não serve |
|---|---|---|
| [RecompOne](https://github.com/flafmg/RecompOne) | recompilador estático PS1 → C# | traduz **instrução por instrução** (`c.T0 = c.T0 + 0x10u;`): é o interpretador "congelado", não código por função; o autor recusa contribuições feitas com IA |
| [PSXRecomp](https://github.com/mstan/psxrecomp) | recompilador estático PS1 → C | idem, e o código gerado "nunca é editado à mão"; licença não comercial |
| [Hebron](https://github.com/rds1983/Hebron), [SeaSharpener](https://github.com/Cryru/SeaSharpener), [ClangSharp](https://github.com/xoofx/clangsharp) | C → C# genérico (Clang) | exigem C que compila (o do Ghidra não compila sozinho) e geram ponteiros nativos (`unsafe`); o porte usa `U32/W32` sobre a RAM emulada |
| exportadores de C do Ghidra | C do Ghidra para arquivo | continua sendo C do Ghidra |

Os recompiladores estáticos são uma boa opção para **rodar** o jogo nativo, mas não produzem o código
C# legível, função por função, que é o objetivo deste projeto (opção escolhida pelo usuário: portar tudo).

### Escolha

Um tradutor próprio, em Python, sobre um **analisador de C de verdade** (`pycparser`), e não por
substituição de texto. Com a árvore sintática o tradutor sabe o tipo de cada variável e de cada
ponteiro, e faz sozinho a escala da aritmética de ponteiros (doc 03, seção 5.3), que é onde mais se erra.

- Dependência nova: **pycparser** (`python -m pip install pycparser`, versão 3.12 instalada em
  2026-11-14 com autorização do usuário). É Python puro, sem outras dependências.
- Teste de leitura: o pycparser lê **1249 dos 1250** `.c` da `referencia/GAME` com o prelúdio de
  `typedef`s do tradutor (a exceção é `start`, de biblioteca).

---

## 2. Riscos e as condições para não perder qualidade

| Risco | Como é tratado |
|---|---|
| **Erro sistemático**: um erro do tradutor se repete em muitas funções | toda função continua passando por compilação, `fila.py conferir`, verificador e comparação de quadros; erro achado → corrige o tradutor e gera de novo |
| **Revisão no automático** | o rascunho é lido inteiro contra o `.c` (lista da seção 13 do doc 03), como antes |
| **Copiar com confiança um erro do Ghidra** | o tradutor confere larguras no assembly (via `desmontar.py`) e marca divergências |
| **Funções que nenhum roteiro chama** (ficam só FEITO) | mesmo risco da tradução manual; reduzido gravando mais roteiros |
| **Chutar quando não sabe** | proibido: vira `#error REVISAR: motivo` (o projeto **não compila** até alguém resolver) |

---

## 3. Como funciona

1. Lê o `.c`, tira os comentários, troca a sintaxe de "pedaço" do Ghidra (`x._2_2_`, que não é C) por
   uma chamada marcada, acrescenta o prelúdio de `typedef`s (`undefined4`, `uint`, `code`...) e
   analisa com o pycparser.
2. Lê o cabeçalho do `.c`: tamanho/tipo de cada global e a lista `chama` (resolve nomes repetidos,
   ex.: os dois `memset`, pelo endereço `[Ps1]` do C#).
3. Lê as assinaturas C# já existentes (`FF1.Game`, `FF1.Psx`, `Ghidra*.cs`) para converter os
   argumentos ao tipo de cada parâmetro e saber o tipo de retorno.
4. Desmonta a função (até o `jr ra` real; funções "de entrada" de poucos bytes caem na seguinte) e
   anota a largura e o sinal de cada acesso a endereço fixo.
5. Antes de traduzir (pré-passada):
   - globais declarados como número mas usados como ponteiro (`*DAT_x`, `DAT_x[n]`): o tipo do
     elemento vem da variável local que recebe o valor (`puVar1 = DAT_x`, `puVar1` é `uint*`) ou dos
     deslocamentos que existem no assembly; se nenhum dos dois decidir → `REVISAR`;
   - globais sem tipo / com `_DAT_`: largura = a do valor que o C atribui; o sinal vem do cast.
6. Traduz linha por linha seguindo o doc 03: tipos do C (promoção inteira e conversão usual),
   casts que o C# exige (`int` com `uint` vira `long` no C#: o tradutor converte o lado `int`),
   constantes no tipo certo (`-1` em `uint` vira `0xFFFFFFFFu`), comparações como `bool`, `switch`
   com `goto case` onde o C "cai" para o próximo, `longjmp` → `throw new SaltoLongoException`,
   `Quadro` para arrays locais e `&local`.

### Regra de largura dos globais `_DAT_` (aprendida na validação)

O Ghidra às vezes **junta** duas escritas de 2 bytes do assembly numa de 4 (`_DAT_1f8003ec = x << 16`
= `sh` em `+0xC` e `sh` em `+0xE`) e às vezes **escreve 4 onde o código escreve 2**
(`_DAT_1f8003e4 = 0` = só `sh` em `+0x4`, porque o `+0x6` é escrito por outra linha). A regra:
**vale a largura do C, a não ser que outra atribuição do mesmo C caia dentro do intervalo; nesse caso
vale a largura da instrução do assembly.** Leituras usam a largura do C.

### O que sempre vira `REVISAR`

- operador vírgula (doc 03, 7.2);
- "pedaço" de variável do Ghidra (`x._2_2_`);
- artefatos `in_*`, `unaff_*`, `extraout_*` → normalmente `fila.py bloquear`;
- global usado como ponteiro sem tipo de elemento dedutível;
- global sem tipo e sem acesso no assembly;
- float, `sizeof`, texto literal, atribuição em memória dentro de expressão, `++/--` em memória;
- identificador desconhecido ou função sem assinatura C#.

Não vira `REVISAR`, mas o **compilador** acusa: `goto` para dentro de bloco (CS0159), variável lida
antes de ser atribuída (CS0165). Resolva como manda o doc 03.

---

## 4. Como usar (substitui o "Passo 3" da receita da fase 9)

```powershell
Set-Location "D:\Games\Fighting Force Collection"
python -I "C#FF1\ferramentas\fila.py" proxima
python -I "C#FF1\ferramentas\traduzir.py" <ENDERECO>             # grava no caminho da fila
python -I "C#FF1\ferramentas\traduzir.py" <ENDERECO> --mostrar   # só mostra
```
Opções: `--forcar` (sobrescreve um `.cs` existente), `--saida PASTA` (testes).

Depois:
1. Resolva cada `#error REVISAR` (use `desmontar.py <ENDERECO> --acessos` para larguras e
   deslocamentos) e **apague a linha**. Ao resolver, deixe um comentário dizendo o que decidiu e por quê.
2. Leia o `.cs` inteiro contra o `.c` (lista da seção 13 do doc 03).
3. Siga a receita a partir do Passo 4 (compilar, `fila.py conferir`, concluir, verificar).

O cabeçalho do `.cs` gerado diz `Rascunho gerado por ferramentas/traduzir.py`. Mantenha a linha: ela
registra a origem do arquivo.

---

## 5. O que continua obrigatório

Nada da verificação muda. Toda função: compila sem avisos, `CONFERÊNCIA OK`, lista da seção 13,
verificador (puras) ou comparação de quadros (impuras).

**Comparação de quadros mais longa (aprendido na validação):** os 3000 primeiros quadros de
`fase1.txt` cobrem só a tela de título (o START é apertado no quadro 14339). Ao fim de cada lote rode
também:
```powershell
powershell -ExecutionPolicy Bypass -File "C#FF1\ferramentas\comparar_quadros.ps1" -Lote
```
`-Lote` (2026-11-14, a pedido do usuário) roda `fase1.txt` 41400 e `reset.txt` 29000 **em paralelo** (cada
execução na sua pasta; o `ff1.log` é gravado na pasta atual) e guarda os hashes da **referência** (sem C#)
em `%TEMP%\ff1_comparar_quadros\cache`. A chave do cache é o SHA-256 de todas as DLL da saída menos
`FF1.Game.dll` (com `--sem-csharp-do-jogo` todas as funções do jogo ficam desligadas, e o `FF1.Game` só tem
essas funções e `Enderecos.cs`), do `GAME.EXE`, do roteiro e da quantidade de quadros: mudou o
interpretador, a plataforma ou o roteiro, a referência roda de novo. `-SemCache` força rodar.

Nas micro-rodadas, só a coordenadora executa `comparar_quadros.ps1`, depois de integrar as entregas
(ver `06_LOTES_PARALELOS`). O script usa nomes fixos sob `%TEMP%\ff1_comparar_quadros`; portanto não
rode duas instâncias simultâneas.

Tempo medido: ~10–11 min antes (3000 + 41400 + 29000 em sequência); 237 s sem cache e 203 s com cache.
Teste: o erro de `&g_chars` (seção 7) plantado de novo dá `DIFERENTE no quadro 7894` usando a referência
do cache; desfeito, `IGUAIS`. Os roteiros atuais só leem o cartão de memória (não há save); um roteiro que
grave no cartão não pode rodar em paralelo nem ter a referência em cache sem cuidado (a pasta `saves` fica
junto do executável).

---

## 6. Validação (2026-11-14)

O tradutor foi rodado nas **33 funções já portadas à mão** (lotes 1–3 da T9.1, T9.0 e
`reset_game_vars`), por cima das versões manuais:

- 30 compilaram direto; 3 ficaram com `REVISAR` — exatamente as 3 que também exigiram decisão manual
  (o ponteiro de `80010040` e os dois operadores vírgula de `800120BC` e `8005F5AC`);
- acertou sozinho a armadilha do `_DAT_1f8003e4` (gravou `W16`, como o `sh` do assembly);
- a primeira versão errou o `_DAT_1f8003ec` (usou 2 bytes; o C junta duas escritas): o **verificador
  acusou** (`800101E0`: diferentes = 3) e a regra de largura acima foi corrigida;
- resultado final: `CONFERÊNCIA OK` nas 33; verificador com até 20 chamadas por função:
  **535 iguais, 0 diferentes**; comparação de quadros `IGUAIS` em 3000 e 41400 quadros de
  `fase1.txt` e em 29000 de `reset.txt`; 167 testes aprovados.

As versões manuais ficaram no repositório (são equivalentes e têm comentários explicativos); o
tradutor é usado a partir do lote 4.

A validação também achou um problema do **método** de comparação (não do código portado): veja
`01_FATOS`, "VBlank forçado no carregamento da fase". Os quadros com VBlank forçado agora aparecem
como `FORCADO` no `--hash-quadros`. **Atualização (T9.2, 2026-11-17):** com o porte avançando, o número
de VBlanks forçados passou a depender da cobertura (cada um incrementa `0x8008CAE8`), então o limite do
`--relogio-por-quadro` subiu para 1 bilhão e nenhum lado força VBlank; a comparação volta a ser estrita e
`FORCADO` não deve mais aparecer nos roteiros de validação (01_FATOS registra a prova).

## 7. Correções feitas durante o uso

| Lote | Problema achado | Correção no tradutor |
|---|---|---|
| T9.1 lote 4 | índice de 64 bits do Ghidra (`pbVar1[-0xffffffff00000073]`) | deslocamento constante reduzido a 32 bits com sinal (`pbVar1 - 0x73`) |
| T9.1 lote 4 | `(int)DAT_800b434c != -1` com cabeçalho `undefined2` saía `U16` (nunca -1) | global `undefinedN` lido com o sinal da instrução do assembly (`lh` → `S16`) |
| T9.1 lote 4 | `(uint)bVar1` (bool) não compila em C# | bool em contexto numérico vira `(b ? 1 : 0)` |
| T9.1 lote 4 | `(int)&DAT_8009439c + p` saía `-0x7FF6BC64 + p` (endereço escondido; `fila.py conferir` acusou) | `unchecked((int)0x8009439Cu)` |
| T9.1 lote 5 | **estrutura na pilha**: o Ghidra divide uma estrutura local em `local_18`, `local_14`, `local_10` e só mostra `&local_18`; o tradutor deixava `local_14`/`local_10` como variáveis C# e a função chamada lia lixo (`8001A3F8`, `8001F004`; assembly: `sw` em sp+0x10/0x14/0x18 e `a2 = sp+16`) | as variáveis com nome de pilha **acima** de uma com endereço (até a próxima com endereço) que o C só escreve vão para o `Quadro`, e o `Quadro` copia a disposição da pilha (`deslocamento = maior − N`). Achou o mesmo em `80013848` (já VERIFICADO): `local_28`/`local_10` são o 5º elemento de `local_38[4]`/`local_20[4]`; corrigido |
| T9.1 lote 5 | `&DAT_8009ec70 + p * 0xc` com o global **fora do cabeçalho** saía com escala 1 (12·p); o assembly soma 24·p (elemento de 2 bytes) (`8001F004`) | global fora do cabeçalho em aritmética com índice → `REVISAR` (confira a escala no assembly). Com "(sem tipo definido)" no cabeçalho continua 1 byte |
| T9.1 lote 5 | `&g_chars + param_1 * 0x3d` (`8001F230`): nomes de `Enderecos.cs` também não têm tipo no cabeçalho, e o tradutor usava escala 1; `g_chars` é `undefined4` (0xF4 bytes por personagem; assembly: `0x800B4318 + p * 0xF4`). Passou na revisão manual e no verificador (10 primeiras chamadas); achado pela `comparar_quadros` 41400 (diferente no quadro 7894) e bisseção | global com nome também vira `REVISAR` em aritmética com índice; o conferidor dá AVISO |
| T9.1 lote 5 | **argumento escondido em registrador**: `8001A3F8` chama `(code *)` com 3 argumentos no C, mas o assembly põe `param_2` em `a3` (`addu a3, a1, zero`) e as funções da tabela `0x80094040` leem `a3` (`brk_handler_car`: `lh 0x38(a3)`). `Mips.Chamar` só preenche os registradores passados, então o C# deixava em `a3` um valor velho. Achado pela verificação (leituras de hardware estranhas e `comparar_quadros` 41400: diferente no quadro 1742), não pela revisão | chamada por ponteiro com N argumentos e assembly que escreve `aK` (K ≥ N) na função → `REVISAR`; o conferidor dá AVISO `despacho`. Em `8001A3F8` o 4º argumento passou a ser `param_2` |
| T9.2 lote 9 | **moldura de pilha ausente**: `8001A4D0` não tem local com endereço, mas o handler que ela dispara via `8001A3F8` lê `param_3[3]` = `sp+0x1C` da moldura de `8001A3F8` — slot que o original nunca inicializa. Sem a moldura real (`addiu sp,sp,-184`) a pilha ficava deslocada, o slot caía em outro lugar e som/estado da colisão divergiam (quadro 1742, e só com o par `8001B2C4`+`8001A4D0`; cada uma sozinha IGUAIS) | função sem local com endereço cuja pilha pode ser lida por calee acima da moldura → reservar o tamanho REAL da moldura com `Quadro(N)`. Achado pela comparação de quadros + hash de estado a cada chamada + vigia de escrita nas globais afetadas |
| T9.4 lotes 55–56 | **molduras e bytes altos**: chamadas aninhadas também exigiram as molduras completas de `8001A3F8`, `8001D640`, `80058634`, `800532B8` e `80014A34`; em `80050D98`, traduzir `lbu` do byte alto como deslocamento aritmético de `S32` transformava `0xFF` em `0xFFFFFFFF` | sempre usar o `addiu sp,sp,-N` real quando a pilha puder escapar para callees; conferir `lb/lbu` no assembly e usar leitura/deslocamento unsigned para `lbu` |

## 8. Risco conhecido: divisão inteira

O C# lança exceção em divisão por zero e em `int.MinValue / -1`; o MIPS não (o resultado só fica
indefinido, e o compilador do jogo põe um `break`, que aqui é o `trap(0x1C00)`/`trap(0x1800)`). Nas
funções vistas até agora (`8001614C`, `8001627C`, `800164CC`, `80012594`) esses casos não ocorrem
pela lógica da própria função ou nos roteiros. Ao revisar uma divisão, confira se o divisor pode ser 0.
Se puder, registre em `BLOQUEIOS.md` (não invente o resultado).

## 9. Plano combinado com o usuário (2026-11-14): conferidor em "modo sombra"

**Situação:** as 53 funções feitas até o lote 4 são quase todas do N00 (pequenas, sem chamar outras
funções do jogo). Ainda não apareceram, ou apareceram uma vez só: `switch` (e `case` que cai no
seguinte), `goto` para dentro de bloco, arrays locais (`Quadro`, só `80013848`), chamadas a funções do
jogo com argumentos/retornos variados (inclusive argumentos pela pilha), funções grandes, float,
"pedaços" (`x._2_2_`) e ponteiros de função variados. Por isso o tradutor ainda não está maduro o
bastante para dispensar a revisão manual.

**Passo combinado (feito em 2026-11-14, ver 9.1):** criar `ferramentas/conferir_traducao.py`, um
conferidor automático que compara o `.c` com o `.cs` e aponta o que é suspeito. No mínimo:
- quantidade de `if`, `while`, `do`, `for`, `switch`, `goto` e `return` no C e no C# (com tolerância
  só para os casos documentados: operador vírgula e `goto` para dentro de bloco trocados por `bool`);
- largura de cada leitura/escrita de global contra o cabeçalho e contra o assembly (`desmontar.py`);
- escala de toda aritmética de ponteiro com tipo de 2 ou 4 bytes;
- `Quadro` para todo array local e `&local`; `Despacho.Chamar` para todo `code *`;
- presença de divisão (`/`, `%`) → sempre marcar para leitura (seção 8);
- casts entre `int`/`uint`/`short`/`ushort` que mudam o valor (sinal).

**Como usar nos próximos 2 ou 3 lotes ("modo sombra"):**
1. o tradutor gera; 2. o conferidor aponta; 3. a revisão manual completa continua igual (seção 4);
4. no fim do lote, compare: **tudo o que a revisão manual achou, o conferidor também achou?** Cada
achado só da revisão manual vira uma regra nova no conferidor (registre na seção 7 ou numa seção nova).

**Critério para automatizar a revisão:** dois lotes seguidos em que a revisão manual não ache nada
além do que o conferidor apontou. A partir daí a leitura completa contra o `.c` fica para: funções que
o conferidor marcar, funções com divisão, funções com mais de 300 bytes e uma amostra das demais
(ex.: 1 em cada 5). **Verificador e comparação de quadros continuam obrigatórios para todas.**
Antes de mudar a regra, confirme com o usuário e registre a mudança aqui e na FASE_9.

### 9.1 O conferidor (`ferramentas/conferir_traducao.py`, criado em 2026-11-14)

```powershell
python -I "C#FF1\ferramentas\conferir_traducao.py" <ENDERECO> [<ENDERECO>...]   # uma ou mais funções
python -I "C#FF1\ferramentas\conferir_traducao.py" --feitas                    # todas FEITO/VERIFICADO
python -I "C#FF1\ferramentas\conferir_traducao.py" <ENDERECO> --detalhes       # mostra também INFO
```
Saída 0 = nenhum ERRO. Só lê; não muda nada. Usa o analisador de `traduzir.py` só para ler o C, os
tipos e o cabeçalho; as regras são próprias (não repete a lógica de tradução).

**Como funciona:** os comandos do C (árvore do pycparser) e do C# (texto, sem comentários) são
achatados na ordem e **alinhados** (tipo do comando + destino da atribuição / função chamada). Cada par
é comparado; trechos sem par um a um são comparados pelos totais do trecho.

| Regra | O que confere | Nível |
|---|---|---|
| `controle` | quantidade de `if`/`while`/`do`/`for`/`switch`/`goto`/`return` e de `longjmp` × `throw`. Tolerância só para operador vírgula (até +1 `if` por vírgula) e `goto` para dentro de bloco trocado por `bool` declarado no C# | ERRO |
| `acesso`/`largura` | por comando: cada leitura/escrita de memória do C tem par no C# com a mesma largura (cast estreito logo após a leitura aceita as duas larguras) | ERRO |
| `largura` (endereço fixo) | `U/S/W(0x8…)` e `Enderecos.x` contra o assembly (`desmontar.listar`); acessos menores que cobrem o intervalo só valem se o próprio C dá aquela largura (o Ghidra junta dois `sh`); sem acesso no assembly, contra o cabeçalho | ERRO / AVISO |
| `sinal` | leituras de 1/2 bytes: `S`/`U` igual ao tipo do C; `undefinedN` comparado com constante negativa exige `S`; em endereço fixo contra `lh/lb` × `lhu/lbu` (ERRO se o C não diz o sinal e alarga a leitura com cast ou compara com negativo; senão AVISO) | ERRO / AVISO |
| `escala` | todo deslocamento constante de ponteiro (`k × tamanho do elemento`) aparece no C#; todo índice variável de elemento de 2/4 bytes tem `* N`; global usado como ponteiro sem tipo: mesma escala em todos os índices do mesmo global, confirmada no assembly; índice variável sobre global sem tipo (fora do cabeçalho): AVISO | ERRO / AVISO |
| `quadro` | array local, `&local` e as variáveis da mesma estrutura na pilha (só escritas, acima de uma com endereço; seção 7, lote 5) ficam no `Quadro` (o nome não aparece como variável C#); nada de `&` no C# | ERRO |
| `despacho` | uma `Despacho.Chamar` para cada chamada por ponteiro (`code *`); registrador `aK` escrito no assembly além dos N argumentos do C e não passado (AVISO) | ERRO / AVISO |
| `chamada`, `operador` | por comando: mesmas funções chamadas; mesmos `<`, `>`, `<=`, `>=`; mesma quantidade de `<<`/`>>`; `* constante` do C presente | ERRO |
| `cast` | cast que estreita (byte/short) ou muda o sinal (int↔uint) no C sem par no C#, ou cast estreito a mais no C# | AVISO |
| `divisão` | todo `/` e `%` do C (seção 8); `div` no assembly sem `/` no C | LER / AVISO |
| `revisar` | linha `#error REVISAR` esquecida | ERRO |

**Validação (2026-11-14):**
- nas **53 funções FEITO/VERIFICADO**: 0 ERRO; 7 AVISO, todos legítimos (6 leituras de 1/2 bytes cujo
  sinal difere do `lh/lhu` do assembly mas só os bits baixos são usados, e a vírgula de `8005F5AC` cuja
  atribuição repetida foi tirada à mão); 10 LER (as divisões de `80012594`, `8001614C`, `8001627C`, `800164CC`);
- **18 erros plantados** em cópias dos `.cs` (os originais não foram tocados), todos acusados como ERRO
  (ou AVISO no caso do cast): `W16`→`W32` (ponteiro e endereço fixo), `W8`→`W16`, escala `* 4` tirada
  (índice constante de global-ponteiro, ponteiro local e índice variável), `S16`→`U16` (tipo `short*`
  e global `undefined2` alargado: o erro real do lote 4), `<`→`<=`, `>>` tirado e a mais, chamada
  apagada, chamada direta trocada por `Despacho.Chamar`, array local sem `Quadro`, `if` apagado,
  escrita apagada, `(int)` tirado antes de `>>`; e a divisão de `8001614C` sai como LER.

### 9.2 Modo sombra — resultados por lote

**Lote 5 (2026-11-14, `80018670`–`8002C454`, 20 funções).** O conferidor rodou nos rascunhos antes da
revisão manual.
- Achados **só da revisão manual** (viraram regra nova no conferidor e correção no tradutor, seção 7):
  1. estrutura na pilha fora do `Quadro` (`8001A3F8`, `8001F004`; e `80013848`, antigo) → regra `quadro`
     agora exige no `Quadro` as variáveis da mesma estrutura;
  2. escala de global fora do cabeçalho (`8001F004`) → AVISO `escala` ("global sem tipo de elemento"),
     um por função;
  3. (na reescrita manual de `800196A4`) `undefinedN` comparado com constante negativa precisa de leitura
     com sinal → regra `sinal`.
- Achados **só da verificação** (nem a revisão nem o conferidor viram): o 4º argumento em `a3` de
  `8001A3F8` → regra `despacho` nova (AVISO) e `REVISAR` no tradutor; a escala de `&g_chars` em
  `8001F230` → o AVISO de escala vale também para nomes de `Enderecos.cs` (seção 7). Os dois passaram no
  verificador (que só olha as primeiras chamadas e não vê funções impuras): a comparação longa de quadros
  é indispensável.
- Achados do conferidor que a revisão confirmou: as 5 linhas `REVISAR` (operador vírgula) e a divisão de
  `80023C80` (o divisor é ≥ 1 pela própria condição do `if`).
- **Falsos positivos do conferidor** (padrões novos, corrigidos): cast da mesma largura logo depois da
  leitura no C# (`(short)U16(x)` = leitura com sinal), multiplicação por constante negativa (`* -0x80`),
  cast que pega uma expressão inteira (`(ushort)(S16(x) + 1)` não é leitura com sinal), byte de
  `PTR_DAT_x` (sinal desconhecido), e funções com `goto` trocado por `bool` (a reescrita pode mudar a
  ordem dos blocos: agora conferidas pelos totais da função inteira; largura diferente com a mesma
  quantidade de acessos continua ERRO).
- Depois das correções: 0 ERRO nas 73 funções feitas; 24/24 erros plantados acusados (os 18 da 9.1 e:
  5º elemento da pilha fora do `Quadro`, `U16 != -1`, escala de global fora do cabeçalho (AVISO), `W16`→`W32`
  em função com `goto` trocado por `bool`, `a3` do assembly não passado ao `Despacho.Chamar` (AVISO), escala de `&g_chars` tirada (AVISO; o AVISO
  aparece também com o código certo: só pede leitura do assembly)).
- **Critério da seção 9 não cumprido** (houve achado exclusivo da revisão manual): a revisão manual
  completa continua. Próximo lote também em modo sombra.

**Limites conhecidos:** não confere o valor das constantes (isso é do `fila.py conferir`) nem a lógica
(`&` × `|`, `+` × `-`); trechos reescritos à mão (vírgula/`goto`) só são conferidos pelos totais e
viram AVISO; o tipo de `&DAT_x` sem tipo no cabeçalho é assumido de 1 byte (como no Ghidra).

**Sessões:** abrir uma sessão nova a cada 2 ou 3 lotes (o histórico longo encarece cada passo). Tudo
para retomar está em `PROGRESSO.md` (Diário), neste documento e na `FASE_9`.
