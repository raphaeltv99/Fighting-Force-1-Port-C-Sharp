# Como traduzir o C do Ghidra para C#

Este é o documento mais usado na fase 9 (e nas partes "portar do C" da fase 7). Releia a seção
correspondente sempre que encontrar um padrão. Todos os exemplos são **funções reais** do GAME.EXE.

Pré-requisito: a fase 4 pronta (`Mem`, `Quadro`, `Despacho`, `Ghidra`, apelidos de tipo).

---

## 1. Anatomia do arquivo `.c` de referência

```c
// PS1 0x80014498  reset_game_vars  tamanho=164          <- endereço, nome, tamanho em bytes
// chama: (nada)                                          <- funções chamadas (endereços)
// globais referenciadas: 24                              <- variáveis globais usadas
//   0x80093D64  undefined4 (4 bytes)                     <- TAMANHO de cada global: use para escolher U32/U16/U8
//   0x800B434C  undefined2 (2 bytes)
//   0x800B44A9  undefined1 (1 bytes)

void reset_game_vars(void)                                <- assinatura
{ ... }                                                   <- corpo
```

A lista "globais referenciadas" é a sua tabela de tamanhos. `undefined4`/`int`/`uint`/ponteiro =
4 bytes; `undefined2`/`short`/`ushort` = 2 bytes; `undefined1`/`char`/`byte` = 1 byte.

## 2. Modelo do arquivo `.cs`

Copie `docs/modelos/MODELO_FUNCAO.cs` e preencha. Formato:

```csharp
// PS1 0x80014498  reset_game_vars
// Traduzido de: referencia/GAME/80014498_reset_game_vars.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80014498)]
    public static void reset_game_vars()
    {
        // corpo traduzido
    }
}
```

## 3. Tipos

| Ghidra (C) | C# | Observação |
|---|---|---|
| `void` (retorno) | `void` | |
| `int` | `int` | |
| `uint` | `uint` | |
| `short` | `short` | |
| `ushort` | `ushort` | |
| `char` | **`sbyte`** | `char` do C é 1 byte. O `char` do C# é 2 bytes: NUNCA use. |
| `byte`, `uchar` | `byte` | |
| `undefined1`, `undefined2`, `undefined4`, `undefined8` | iguais (são apelidos: byte, ushort, uint, ulong) | já definidos em `GlobalUsings.cs` |
| `longlong`, `ulonglong` | `long`, `ulong` (ou os apelidos) | |
| `bool` | `bool` | |
| **qualquer ponteiro** (`int *`, `short *`, `undefined1 *`, `char *`, `code *`…) | **`uint`** | o valor é o endereço. Anote o tipo apontado num comentário: você precisa dele (seção 5). |
| `float` | `float` | raro (1 função) |

Parâmetros: mesmos tipos da assinatura do Ghidra, com ponteiros virando `uint`.
`void f(int *param_1)` → `public static void f(uint param_1)  // param_1: int*`.

## 4. Variáveis globais (`DAT_8xxxxxxx`)

Leia o tamanho na lista do cabeçalho. Leitura → função de leitura; escrita → `W8/W16/W32`.

| Tamanho / tipo | Ler (com sinal) | Ler (sem sinal) | Escrever |
|---|---|---|---|
| 1 byte | `S8(end)` | `U8(end)` | `W8(end, valor)` |
| 2 bytes | `S16(end)` | `U16(end)` | `W16(end, valor)` |
| 4 bytes | `S32(end)` | `U32(end)` | `W32(end, valor)` |

Com sinal ou sem? Use o tipo que o Ghidra mostra na expressão: `short`/`int`/`char` → com sinal;
`ushort`/`uint`/`byte`/`undefinedN` → sem sinal. Na dúvida, olhe a comparação: `!= -1` precisa de
leitura com sinal.

```c
DAT_80094034 = 0;            // 0x80094034 é undefined4 (4 bytes)
DAT_800941b4 = 50000;
if (DAT_800b434c != -1)      // 0x800B434C é undefined2; comparação com -1 → com sinal
```
```csharp
W32(0x80094034, 0);
W32(0x800941B4, 50000);
if (S16(0x800B434C) != -1)
```

Nomes de dados conhecidos (ex.: `g_level`, `pad_ids`) aparecem no C no lugar de `DAT_...`. Eles
são constantes em `FF1.Game/Enderecos.cs` (fase 4): `g_level` vira `S32(Enderecos.g_level)` ou
`U32(...)`, conforme o tipo.

## 5. Ponteiros — a parte em que mais se erra

### 5.1 Endereço de global: `&DAT_x` → número

```c
puVar1 = &DAT_800b43b5;        // puVar1 é undefined1*
```
```csharp
uint puVar1 = 0x800B43B5;      // undefined1*
```

### 5.2 Desreferência com cast: `*(TIPO *)(expressão)`

`*(short *)(p + -0x69)` = "lê um short no endereço p - 0x69". O deslocamento já está em **bytes**
quando `p` é ponteiro de 1 byte (`undefined1*`, `char*`, `byte*`) ou um inteiro.

```c
if (*(short *)(puVar1 + -0x69) != -1) {
    *(undefined2 *)(puVar1 + -0x59) = 0x17c;
```
```csharp
if (S16(puVar1 - 0x69) != -1) {
    W16(puVar1 - 0x59, 0x17C);
```

### 5.3 ⚠️ ESCALA: aritmética com ponteiro de tipo maior que 1 byte

Em C, `p + 1` avança **o tamanho do tipo apontado**. No C# `p` é um `uint` (bytes), então você
multiplica:

| Tipo de `p` | `p + n` no C | no C# |
|---|---|---|
| `char*`, `byte*`, `undefined1*`, inteiro (`int iVar` usado como endereço) | +n bytes | `p + n` |
| `short*`, `ushort*`, `undefined2*` | +2n bytes | `p + n*2` |
| `int*`, `uint*`, `undefined4*`, ponteiro de ponteiro | +4n bytes | `p + n*4` |

O mesmo vale para **índice** `p[n]` e para `(&DAT_x)[n]`:

```c
// int *param_1
param_1[7] = uVar1 >> 0x10;            // escreve 4 bytes em param_1 + 7*4
piVar3 = (int *)(iVar2 + (uVar1 & 0xffff));   // iVar2 é int: soma em bytes
param_1[4] = *piVar3;
param_1[6] = piVar3[2];                 // lê em piVar3 + 2*4
```
```csharp
// param_1: int*
W32(param_1 + 7 * 4, uVar1 >> 0x10);
piVar3 = (uint)(iVar2 + (int)(uVar1 & 0xFFFF));   // int*
W32(param_1 + 4 * 4, S32(piVar3));
W32(param_1 + 6 * 4, S32(piVar3 + 2 * 4));
```

Exemplo real com `short` (FUN_80029a40): o cabeçalho diz que `0x800B434C` é `undefined2`, então a
"tabela" tem elementos de 2 bytes:

```c
sVar1 = (&DAT_800b434c)[param_1 * 0x7a];   // elemento de 2 bytes!
```
```csharp
sVar1 = S16(0x800B434C + (uint)(param_1 * 0x7A * 2));   // 0x7A*2 = 0xF4 = tamanho de um personagem
```

`puVar1 = puVar1 + 1;` quando `puVar1` é `undefined4*` → `puVar1 = puVar1 + 4;` (e escreva o
comentário `// +1 elemento de 4 bytes`). Repita a conta em voz alta toda vez.

### 5.4 Elemento de ponteiro de 1 byte: `puVar1[2] = 0`

```c
puVar1[2] = 0;  puVar1[1] = 0;  *puVar1 = 0;      // undefined1*
```
```csharp
W8(puVar1 + 2, 0);  W8(puVar1 + 1, 0);  W8(puVar1, 0);
```

### 5.5 Ler um ponteiro guardado na memória

```c
iVar2 = *param_1;                 // param_1 é int*: lê 4 bytes
uVar1 = *(uint *)(iVar2 + 4);
```
```csharp
iVar2 = S32(param_1);
uVar1 = U32((uint)(iVar2 + 4));
```

## 6. Chamadas de função

### 6.1 Função do jogo ou da biblioteca

Mesmo nome, mesmos argumentos. Como `Jogo` e `PsyQ` estão com `using static`, a chamada fica igual
ao C. Converta os tipos quando o compilador reclamar.

```c
FUN_80056670(iVar3, 0xff, iVar4 - (uVar2 & 0xff));
uVar2 = rand();
memset(&DAT_8009e858, 0, 0x414);
```
```csharp
FUN_80056670(iVar3, 0xFF, iVar4 - (int)(uVar2 & 0xFF));
uVar2 = (uint)rand();
memset(0x8009E858, 0, 0x414);
```

### 6.2 Ponteiro de função (`code *`) → `Despacho.Chamar`

`Despacho.Chamar(endereço, argumentos...)` aceita até 8 argumentos `uint` e devolve `uint`
(o valor de v0). Nunca chame um método C# diretamente no lugar de um ponteiro.

Exemplo real (FUN_8001440c). `PTR_FUN_8007a0cc` é uma tabela de ponteiros (4 bytes cada):

```c
if (DAT_800b434c != -1) {
    (*(code *)(&PTR_FUN_8007a0cc)[DAT_800b434c])();
}
```
```csharp
if (S16(0x800B434C) != -1) {
    Despacho.Chamar(U32(0x8007A0CC + (uint)(S16(0x800B434C) * 4)));
}
```

Com argumentos e retorno:

```c
iVar1 = (*(code *)(&DAT_8009cc98)[sVar1])(psVar9, param_1);
```
```csharp
iVar1 = (int)Despacho.Chamar(U32(0x8009CC98 + (uint)(sVar1 * 4)), psVar9, (uint)param_1);
```

### 6.3 Endereço de variável local passado para outra função → `Quadro`

Se o C tem um **array local** (`auStack_18[16]`, `local_20[4]`) ou usa `&local_x`, essa variável
precisa morar na **pilha emulada** (a função chamada vai ler/escrever nela pela RAM).

Exemplo real (FUN_8001ced0):

```c
void FUN_8001ced0(undefined4 param_1, undefined4 param_2)
{
  undefined1 auStack_18 [16];
  FUN_8001b9f4(param_1, param_2, auStack_18);
  do_detect_sub(param_1, auStack_18);
  return;
}
```
```csharp
[Ps1(0x8001CED0)]
public static void FUN_8001ced0(uint param_1, uint param_2)
{
    using var quadro = new Quadro(16);          // reserva 16 bytes na pilha emulada
    uint auStack_18 = quadro.Endereco;          // endereço do array local
    FUN_8001b9f4(param_1, param_2, auStack_18);
    do_detect_sub(param_1, auStack_18);
    return;
}
```

Regras do `Quadro`:
- um único `Quadro` por função, criado na primeira linha do corpo, com `using var`;
- tamanho = soma dos tamanhos de **todas** as variáveis locais que precisam de endereço;
  use `quadro.Endereco + deslocamento` para cada uma (ex.: `local_20` em +0, `local_10` em +0x10);
- variáveis locais comuns (sem `&` e sem array) continuam sendo variáveis C# normais.

`&local_x` de uma variável simples:

```c
undefined4 local_10;
FUN_8001b9f4(&local_10);
if (local_10 == 3) ...
```
```csharp
using var quadro = new Quadro(4);
uint local_10 = quadro.Endereco;       // agora "local_10" é o ENDEREÇO
FUN_8001b9f4(local_10);
if (U32(local_10) == 3) ...            // leia pela RAM
```

## 7. Operadores e expressões

### 7.1 Inteiro como condição

C aceita `if (x)`. C# não.

| C | C# |
|---|---|
| `if (iVar1)` | `if (iVar1 != 0)` |
| `if (!iVar1)` | `if (iVar1 == 0)` |
| `while (p)` | `while (p != 0)` |
| `a && b` (inteiros) | `(a != 0) && (b != 0)` |
| `x = (a < b);` | `x = (a < b) ? 1 : 0;` |

### 7.2 Operador vírgula (aparece em ~48 funções)

C# não tem operador vírgula. Reescreva **mantendo a ordem e o curto-circuito**.

Exemplo real (`get_pad_data_nt`):

```c
uVar1 = DAT_80093a10;
if ((param_1 == pad_ids) || (uVar2 = 0, uVar1 = DAT_80093a14, param_1 == DAT_8009428c)) {
    uVar2 = uVar1 & 0xffff;
    DAT_80094114 = (undefined1)(uVar1 >> 0x10);
}
return uVar2;
```
(`pad_ids` é um nome conhecido = `0x80094288`, 4 bytes, ver `Enderecos.cs`.)
```csharp
uVar1 = U32(0x80093A10);
bool cond = param_1 == S32(Enderecos.pad_ids);
if (!cond)
{
    // a parte depois do || só roda se a primeira for falsa
    uVar2 = 0;
    uVar1 = U32(0x80093A14);
    cond = param_1 == S32(0x8009428C);
}
if (cond)
{
    uVar2 = uVar1 & 0xFFFF;
    W8(0x80094114, (byte)(uVar1 >> 0x10));
}
return uVar2;
```
Repare: no C original, se a primeira condição for verdadeira, `uVar2` **não** recebe 0. O C# acima
mantém isso. (Declare `uVar2` com valor inicial 0 para o compilador aceitar, e escreva um comentário.)

### 7.3 Casts

`(int)x`, `(uint)x`, `(short)x`, `(ushort)x`, `(byte)x` → mesmo cast em C#. `(char)x` → `(sbyte)x`.
`(undefined1)x` → `(byte)x`. `(undefined2)x` → `(ushort)x`.

### 7.4 Misturar `int` e `uint`

O compilador C# vai reclamar (erro CS0266 / CS0019). Coloque o cast que deixa a operação igual ao C:
- comparação `<`, `>`, `<=`, `>=`: o Ghidra já escreve `(uint)` quando a comparação é sem sinal.
  Mantenha os dois lados com o mesmo tipo do C;
- `>>` em `int` é aritmético (copia o sinal); em `uint` é lógico. **Não troque o tipo** da variável
  antes do `>>`;
- somar `uint` com `int` negativo: `(uint)(a + b)` fazendo a conta em `int`, ou `a + (uint)b`
  (dá o mesmo resultado em 32 bits).

### 7.5 Overflow, divisão, deslocamento

- Overflow: C# não verifica por padrão (igual ao MIPS). Não use `checked`.
- `/` e `%` em C# truncam para zero, igual ao C. ✔
- `x << n` com `n ≥ 32`: C# e MIPS usam só os 5 bits de baixo. ✔
- Multiplicação 64 bits `(longlong)a * (longlong)b` → `(long)a * (long)b`.

## 8. Controle de fluxo

- `if/else`, `while`, `do { } while`, `for`, `switch`, `break`, `continue`, `return`: iguais.
- `switch` em C# **exige** `break`/`return`/`goto` no fim de cada `case`. Se o C "cai" de um case
  para o próximo, escreva `goto case X;`.
- `goto LAB_80029ac0;` e o rótulo `LAB_80029ac0:` funcionam em C#, com uma limitação:
  **não dá para pular para dentro de um bloco `{ }`** (erro CS0159). Soluções, nesta ordem:
  1. se o rótulo está dentro de um `if` que só é alcançado pelo goto, mova o rótulo para fora e
     ajuste a condição;
  2. use uma variável `bool` de controle;
  3. se não conseguir manter o comportamento exato: **BLOQUEIE** a função (`fila.py bloquear`).
- Rótulos do tipo `switchD_8006d764_caseD_4d:` são rótulos normais: copie o nome igual.

Exemplo com goto que compila direto (FUN_80029a40): todos os `goto LAB_80029ac0` estão em blocos
**internos** e o rótulo está no bloco externo — pular para fora de blocos é permitido.

## 9. Funções auxiliares do Ghidra (já existem na classe `Ghidra`)

| No C | O que significa | No C# |
|---|---|---|
| `CONCAT11(a,b)` | junta 1 byte + 1 byte | `CONCAT11(a,b)` (mesmo nome) |
| `CONCAT22`, `CONCAT21`, `CONCAT12`, `CONCAT13`, `CONCAT31` | idem com outros tamanhos | mesmo nome |
| `trap(0x1c00)` / `trap(0x1800)` | verificação de divisão por zero/overflow do compilador | `trap(0x1C00);` (não faz nada) |
| `halt_baddata()` | código que o Ghidra não entendeu | **BLOQUEIE** a função |
| `setCopReg(2, r, v)`, `getCopReg(2, r)`, `setCopControlWord(2, r, v)`, `getCopControlWord(2, r)`, `copFunction(2, cmd)` | instruções do GTE | mesmo nome (classe `Ghidra` repassa ao `Gte`) |
| `in_zero`, `in_at`, `extraout_at` | lixo de registrador | `in_zero` = 0; `in_at`/`extraout_at` → BLOQUEIE |

## 10. Textos (`s_..._8xxxxxxx`)

`s_VAMP_ACH_8008d660` é o texto "VAMP.ACH" guardado em `0x8008D660` (o Ghidra troca `.` por `_` no
nome). Como o GAME.EXE inteiro está na RAM, passe o **endereço**:

```c
FUN_80060110(s_VAMP_ACH_8008d660, 0xc, 0x2c);
```
```csharp
FUN_80060110(0x8008D660, 0xC, 0x2C);   // "VAMP.ACH"
```
Nunca crie uma `string` C# para isso.

## 11. Laços que só esperam uma variável mudar

Se um laço não chama nenhuma função e só fica lendo uma global (esperando um callback ou interrupção
mudá-la), no C# ele trava para sempre. Coloque `PsyQ.Esperar();` dentro do laço:

```c
while (DAT_800cdc84 == 0) { }
```
```csharp
while (U32(0x800CDC84) == 0) { PsyQ.Esperar(); }   // laço de espera: precisa de Esperar()
```

## 12. `setjmp` / `longjmp`

Só `main` usa `setjmp` (`setjmp(&DAT_80094298)`). Ela é a última função da fila; as instruções
para ela estão na FASE_9, seção "main". Não use `setjmp`/`longjmp` em nenhuma outra função.

## 13. Lista de conferência (faça para TODA função)

- [ ] O número de `if`, `while`, `for`, `do`, `switch`, `goto` e `return` no C# é igual ao do C.
- [ ] Toda global foi lida/escrita com o **tamanho** do cabeçalho.
- [ ] Toda aritmética de ponteiro com tipo de 2 ou 4 bytes foi multiplicada (seção 5.3).
- [ ] Todo array local ou `&local` usa `Quadro` (seção 6.3).
- [ ] Todo `code *` virou `Despacho.Chamar` (seção 6.2).
- [ ] Nenhum `string`, `List`, `class`, `new` (exceto `new Quadro`) foi criado.
- [ ] `python -I "C#FF1\ferramentas\fila.py" conferir <ENDERECO>` deu **CONFERÊNCIA OK**.
- [ ] `dotnet build` deu 0 erros.
