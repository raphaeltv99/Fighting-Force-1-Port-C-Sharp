# Fase 5 — GTE (coprocessador de geometria)

Objetivo da fase: implementar em C# o GTE (COP2), que faz as contas 3D do PS1. Ele é usado:
- pelo interpretador MIPS (fase 6), nas instruções `MTC2/MFC2/CTC2/CFC2/LWC2/SWC2/COP2`;
- pelo código portado, nas funções `setCopReg/getCopReg/setCopControlWord/getCopControlWord/copFunction`.

Boa notícia: o FF1 só usa **6 comandos** do GTE (verificado no código de máquina e no C):

| Comando (palavra inteira) | Nome | sf | lm | Observação | Usos |
|---|---|---|---|---|---|
| `0x486012` | MVMVA | 1 | 0 | matriz RT × V0, **sem** translação (cv=3) | 18 |
| `0x480012` | MVMVA | 1 | 0 | matriz RT × V0 **+ TR** (cv=0) | 4 |
| `0x280030` | RTPT | 1 | 0 | projeta 3 vértices | 8 |
| `0x140006` | NCLIP | – | – | sinal da área do triângulo na tela | 3 |
| `0x178000C` | OP | 1 | 0 | produto vetorial | 2 |
| `0xA00428` | SQR | 0 | 1 | quadrado de IR | 1 |
| `0x190003D` | GPF | 0 | 0 | IR0 × IR → cor | 1 |

Campos de um comando: `cmd & 0x3F` = número do comando; `sf = (cmd >> 19) & 1` (se 1, divide o
resultado por 4096 = `>> 12`); `lm = (cmd >> 10) & 1` (se 1, IR não pode ser negativo);
para MVMVA: `mx = (cmd >> 17) & 3` (0 = matriz RT), `v = (cmd >> 15) & 3` (0 = V0),
`cv = (cmd >> 13) & 3` (0 = TR, 3 = nada).

Referência completa do hardware: https://psx-spx.consoledev.net/geometrytransformationenginegte/
(use só se este documento não for suficiente; tudo que o FF1 precisa está aqui).

---

## 1. Registradores

64 registradores de 32 bits: 32 de **dados** (0–31) e 32 de **controle** (0–31).

### 1.1 Dados

| nº | Nome | Leitura | Escrita |
|---|---|---|---|
| 0 | VXY0 | `(VY0<<16) | (VX0 & 0xFFFF)` | VX0 = s16(v), VY0 = s16(v>>16) |
| 1 | VZ0 | VZ0 com sinal (s16 estendido) | VZ0 = s16(v) |
| 2, 3 | VXY1, VZ1 | idem para V1 | idem |
| 4, 5 | VXY2, VZ2 | idem para V2 | idem |
| 6 | RGBC | 4 bytes R,G,B,CODE | idem |
| 7 | OTZ | u16 (sem sinal) | OTZ = v & 0xFFFF |
| 8 | IR0 | s16 estendido | IR0 = s16(v) |
| 9, 10, 11 | IR1, IR2, IR3 | s16 estendido | s16(v) |
| 12, 13, 14 | SXY0, SXY1, SXY2 | `(SY<<16) | (SX & 0xFFFF)` | SX = s16(v), SY = s16(v>>16) |
| 15 | SXYP | igual a SXY2 | **empurra a fila**: SXY0←SXY1, SXY1←SXY2, SXY2←v |
| 16–19 | SZ0–SZ3 | u16 | v & 0xFFFF |
| 20, 21, 22 | RGB0, RGB1, RGB2 | 32 bits | 32 bits |
| 23 | RES1 | 32 bits (sem uso) | 32 bits |
| 24 | MAC0 | 32 bits com sinal | 32 bits |
| 25, 26, 27 | MAC1, MAC2, MAC3 | 32 bits com sinal | 32 bits |
| 28 | IRGB | igual ao ORGB | IR1 = (v & 0x1F) × 0x80; IR2 = ((v>>5) & 0x1F) × 0x80; IR3 = ((v>>10) & 0x1F) × 0x80 |
| 29 | ORGB | `limite(IR1/0x80) | limite(IR2/0x80)<<5 | limite(IR3/0x80)<<10`, cada `limite` prende em 0..0x1F | ignorada |
| 30 | LZCS | valor escrito | guarda o valor |
| 31 | LZCR | quantos bits iguais ao bit 31 existem no começo do LZCS (zeros se positivo, uns se negativo; 32 se 0 ou -1) | ignorada |

### 1.2 Controle

| nº | Nome | Conteúdo |
|---|---|---|
| 0 | RT11RT12 | RT11 = s16(v), RT12 = s16(v>>16) |
| 1 | RT13RT21 | RT13, RT21 |
| 2 | RT22RT23 | RT22, RT23 |
| 3 | RT31RT32 | RT31, RT32 |
| 4 | RT33 | s16 (leitura estende o sinal) |
| 5, 6, 7 | TRX, TRY, TRZ | 32 bits com sinal |
| 8–12 | L11…L33 | matriz de luz (mesmo formato de 0–4) |
| 13, 14, 15 | RBK, GBK, BBK | 32 bits |
| 16–20 | LR1…LB3 | matriz de cor (mesmo formato de 0–4) |
| 21, 22, 23 | RFC, GFC, BFC | 32 bits |
| 24, 25 | OFX, OFY | 32 bits com sinal (ponto fixo 16.16) |
| 26 | H | escrita: u16. **Leitura: estende o sinal** (defeito do hardware, imite-o) |
| 27 | DQA | s16 |
| 28 | DQB | 32 bits |
| 29, 30 | ZSF3, ZSF4 | s16 |
| 31 | FLAG | escrita: guarda só os bits 12–30. Leitura: bits 12–30 + bit 31 calculado (ver 2.3) |

Os registradores de 16 bits com sinal (RT33, L33, LB3, DQA, ZSF3, ZSF4) são lidos com o sinal estendido.

---

## 2. Regras comuns

### 2.1 Notação
- `>> (sf*12)`: se sf=1 divide por 4096 (deslocamento aritmético); se sf=0 não muda.
- Toda conta é feita em `long` (64 bits) para não estourar.

### 2.2 Limitadores e bits do FLAG

| Limitador | Faixa | Bit do FLAG quando corta |
|---|---|---|
| `LimB1(x, lm)` → IR1 | `lm=1`: 0..0x7FFF; `lm=0`: -0x8000..0x7FFF | 24 |
| `LimB2` → IR2 | idem | 23 |
| `LimB3` → IR3 | idem | 22 |
| `LimC1/C2/C3` → cor R/G/B | 0..0xFF | 21 / 20 / 19 |
| `LimD` → SZ3 / OTZ | 0..0xFFFF | 18 |
| `LimE` → divisão | máximo 0x1FFFF | 17 |
| MAC0 > 0x7FFFFFFF / < -0x80000000 | (só flag) | 16 / 15 |
| `LimG1` → SX2 | -0x400..0x3FF | 14 |
| `LimG2` → SY2 | -0x400..0x3FF | 13 |
| `LimH` → IR0 | 0..0x1000 | 12 |
| MAC1 ≥ 2^43 / < -2^43 (antes do `>>`) | (só flag) | 30 / 27 |
| MAC2 idem | | 29 / 26 |
| MAC3 idem | | 28 / 25 |

### 2.3 FLAG
- No **início de todo comando**, FLAG = 0.
- Bit 31 = 1 se qualquer bit em `0x7F87E000` estiver ligado (bits 30–23 e 18–13).

### 2.4 Divisão (usada pelo RTPT) — algoritmo exato do hardware

Tabela `UNR` de 257 entradas: `UNR[i] = max(0, (0x40000 / (i + 0x100) + 1) / 2 - 0x101)`
(divisões inteiras). Conferência: `UNR[0]=255, UNR[1]=253, UNR[2]=251, UNR[256]=0`.

```
se (H < SZ3 * 2):
    z  = quantidade de zeros à esquerda de SZ3 em 16 bits   (0..15; SZ3=0 não acontece neste ramo)
    n  = H << z
    d  = SZ3 << z
    u  = UNR[(d - 0x7FC0) >> 7] + 0x101
    d  = (0x2000080 - d * u) >> 8
    d  = (0x0000080 + d * u) >> 8
    div = min(0x1FFFF, (n * d + 0x8000) >> 16)
senão:
    div = 0x1FFFF ; liga o bit 17 do FLAG
```
(Use `long` em todas as contas.)

---

## 3. Os comandos

### MVMVA (0x12) — só a forma usada: matriz RT, vetor V0
```
T = (cv == 0) ? (TRX, TRY, TRZ) : (0, 0, 0)
para i = 1..3:
    soma = T[i]*0x1000 + RT[i][1]*VX0 + RT[i][2]*VY0 + RT[i][3]*VZ0
    (flags de 44 bits de MACi com 'soma')
    MACi = soma >> (sf*12)
    IRi  = LimBi(MACi, lm)
```
Se `mx != 0` ou `v != 0`: registre `Log.Erro("MVMVA com mx/v não suportado: 0x...")` e lance exceção
(o FF1 não usa).

### RTPT (0x30) — projeta V0, V1, V2 (nesta ordem)
Para cada vértice `n` (0, 1, 2):
```
para i = 1..3:
    soma = TR[i]*0x1000 + RT[i][1]*VXn + RT[i][2]*VYn + RT[i][3]*VZn
    (flags de 44 bits) ; MACi = soma >> (sf*12) ; IRi = LimBi(MACi, lm)
SZ0←SZ1, SZ1←SZ2, SZ2←SZ3, SZ3 ← LimD(MAC3 >> ((1-sf)*12))
div = divisão(H, SZ3)  (seção 2.4)
mx = div * IR1 + OFX     (long)
my = div * IR2 + OFY
SXY0←SXY1, SXY1←SXY2, SXY2 ← (LimG1(mx >> 16), LimG2(my >> 16))
MAC0 = my   (com flags 16/15)
```
Só no **último** vértice (n = 2):
```
m0 = div * DQA + DQB ; MAC0 = m0 (flags 16/15) ; IR0 = LimH(m0 >> 12)
```

### NCLIP (0x06)
```
MAC0 = SX0*SY1 + SX1*SY2 + SX2*SY0 - SX0*SY2 - SX1*SY0 - SX2*SY1   (flags 16/15)
```

### OP (0x0C) — D1=RT11, D2=RT22, D3=RT33
```
MAC1 = (IR3*D2 - IR2*D3) >> (sf*12)
MAC2 = (IR1*D3 - IR3*D1) >> (sf*12)
MAC3 = (IR2*D1 - IR1*D2) >> (sf*12)
IRi = LimBi(MACi, lm)       (flags de 44 bits antes do >>)
```

### SQR (0x28)
```
MACi = (IRi * IRi) >> (sf*12) ; IRi = LimBi(MACi, lm)
```

### GPF (0x3D)
```
MACi = (IR0 * IRi) >> (sf*12) ; IRi = LimBi(MACi, lm)
RGB0←RGB1, RGB1←RGB2, RGB2 ← (LimC1(MAC1>>4), LimC2(MAC2>>4), LimC3(MAC3>>4), CODE do RGBC)
```

Qualquer outro comando: `Log.Erro("Comando GTE 0x... não implementado")` e lance exceção. Se isso
acontecer de verdade no jogo, registre em `BLOQUEIOS.md`.

---

## T5.1 — Criar a classe `Gte` (registradores)

**Pré-requisitos:** T4.5.

**Passos:**
1. Crie `src/FF1.Runtime/Gte.cs` com `public static class Gte` contendo:
   - campos internos para todos os registradores da seção 1 (use `short` para os de 16 bits,
     `int` para os de 32, vetores `short[3]` para V0/V1/V2, `int[3]` para SXY etc. — você escolhe,
     desde que a leitura/escrita siga as tabelas);
   - `public static uint LerDado(int n)`, `public static void EscreverDado(int n, uint v)`;
   - `public static uint LerControle(int n)`, `public static void EscreverControle(int n, uint v)`.
     **Atenção à numeração:** na API, os registradores de controle usam os índices **32–63**
     (controle n da tabela 1.2 = índice `n + 32`; ex.: H = controle 26 = `LerControle(58)`).
     Isso é o que o código já implementado usa; mantenha.
   - `public static void Reiniciar()` (zera tudo).
2. Comentário no topo explicando que segue `docs/fases/FASE_5_GTE.md`.

**Verificação:** crie `src/FF1.Tests/GteTests.cs` com `[NonParallelizable]` e estes testes:
- escrever `0xFFFE0003` no dado 0 → ler dado 0 devolve `0xFFFE0003`; ler dado 1 após escrever
  `0x0000FFFF` devolve `0xFFFFFFFF` (sinal estendido);
- escrever 3 valores no dado 15 (SXYP): `0x00010002`, `0x00030004`, `0x00050006` → dado 12 = `0x00010002`,
  13 = `0x00030004`, 14 = `0x00050006`, 15 = `0x00050006`;
- escrever `0x7FFF` no controle 26 (H, índice 58) → ler devolve `0x00007FFF`; escrever `0x8000` → ler devolve `0xFFFF8000`;
- escrever no dado 28 (IRGB) o valor `0x7FFF` → IR1, IR2, IR3 (dados 9, 10, 11) = `0xF80` cada;
- escrever `0x00F00000` no dado 30 (LZCS) → dado 31 = 8; escrever `0xFFFFFFFF` → 32; escrever 0 → 32.

`dotnet test` → todos aprovados.

**Pronto quando:** testes aprovados.

---

## T5.2 — Divisão e limitadores

**Pré-requisitos:** T5.1.

**Passos:** implemente dentro de `Gte` (privados ou `internal`): a tabela `UNR`, a função de divisão
(seção 2.4), os limitadores e o cálculo do FLAG (seções 2.2 e 2.3).

**Verificação (testes em GteTests.cs):** deixe a tabela acessível como `internal` e acrescente
`[assembly: InternalsVisibleTo("FF1.Tests")]` no topo do `Gte.cs` (antes do `namespace`):
- `UNR[0]=255`, `UNR[1]=253`, `UNR[4]=247`, `UNR[256]=0`.

---

## T5.3 — Comandos

**Pré-requisitos:** T5.2.

**Passos:** implemente `public static void Comando(uint cmd)` com MVMVA, RTPT, NCLIP, OP, SQR e GPF
exatamente como na seção 3. Zere o FLAG no começo e calcule o bit 31 no fim.

**Verificação:** acrescente os testes abaixo (valores calculados com um modelo de referência e
conferidos à mão). Em todos: `Gte.Reiniciar()` antes; matriz "identidade" = RT11=RT22=RT33=4096
(controle 0 = `0x00001000`, controle 2 = `0x00001000`... monte com `EscreverControle(n + 32, ...)`).

| # | Preparação | Comando | Esperado |
|---|---|---|---|
| 1 | RT identidade; V0=(100,-50,1000) | `0x486012` | MAC1..3 = 100, -50, 1000; IR1..3 iguais; FLAG = 0 |
| 2 | RT = [[0,-4096,0],[4096,0,0],[0,0,4096]]; TR=(10,20,30); V0=(100,-50,1000) | `0x480012` | MAC1..3 = 60, 120, 1030; FLAG = 0 |
| 3 | RT identidade; TR=0; H=256; OFX=160<<16; OFY=120<<16; DQA=0; DQB=0; V0=(100,50,1000), V1=(-200,0,500), V2=(0,-100,2000) | `0x280030` | SXY0=(185,132), SXY1=(57,120), SXY2=(160,107); SZ1=1000, SZ2=500, SZ3=2000; IR3=2000; FLAG=0 |
| 4 | continua do 3 | `0x140006` | MAC0 = 2900 |
| 5 | RT identidade; IR1..3 = 100, 200, 300 | `0x178000C` | MAC1..3 = 100, -200, 100 |
| 6 | IR1..3 = 10, -20, 30 | `0xA00428` | MAC1..3 = 100, 400, 900; IR1..3 = 100, 400, 900; FLAG = 0 |
| 7 | IR0=0x800; IR1..3 = 0x100, 0x200, 0x40; RGBC = 0x2C000000 | `0x190003D` | MAC1..3 = 524288, 1048576, 131072; IR1..3 = 32767 cada; RGB2 = `0x2CFFFFFF`; FLAG = `0x81F80000` |
| 8 | RT identidade; H=1000; V0=(10,10,100), V1=(0,0,100), V2=(0,0,100) | `0x280030` | SXY0=(19,19); FLAG = `0x80020000` (divisão saturou) |

Os SXY são lidos pelos dados 12/13/14 (`SY<<16 | SX & 0xFFFF`).

`dotnet test` → todos aprovados.

**Se der errado:** confira primeiro a ordem dos índices da matriz (`RT[i][j]` = linha i, coluna j) e o
`>> 16` com sinal no RTPT.

---

## T5.4 — Ponte com o C do Ghidra

**Pré-requisitos:** T5.3.

**Passos:** crie `src/FF1.Runtime/GhidraGte.cs`:
```csharp
// Funções do GTE com os nomes usados pelo C do Ghidra. O segundo argumento é o número do
// registrador deslocado 11 bits para a esquerda (campo rd da instrução): 0x800 = registrador 1,
// 0xC800 = 25 (MAC1). O primeiro argumento é sempre 2 (coprocessador 2).
namespace FF1.Runtime;

public static partial class Ghidra
{
    public static void setCopReg(int cop, uint reg, uint valor) => Gte.EscreverDado((int)(reg >> 11), valor);
    public static void setCopReg(int cop, uint reg, int valor) => Gte.EscreverDado((int)(reg >> 11), (uint)valor);
    public static uint getCopReg(int cop, uint reg) => Gte.LerDado((int)(reg >> 11));
    public static void setCopControlWord(int cop, uint reg, uint valor) => Gte.EscreverControle((int)(reg >> 11) + 32, valor);
    public static void setCopControlWord(int cop, uint reg, int valor) => Gte.EscreverControle((int)(reg >> 11) + 32, (uint)valor);
    public static uint getCopControlWord(int cop, uint reg) => Gte.LerControle((int)(reg >> 11) + 32);
    public static void copFunction(int cop, uint comando) => Gte.Comando(comando);
}
```

**Verificação:** teste em GteTests.cs: `setCopReg(2, 0x4800, 5)` e depois `getCopReg(2, 0x4800)` → `5`
(registrador 9 = IR1). `dotnet build` e `dotnet test` sem erros.

**Pronto quando:** testes aprovados.
