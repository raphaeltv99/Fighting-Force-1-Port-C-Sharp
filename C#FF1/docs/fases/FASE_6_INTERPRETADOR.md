# Fase 6 — Interpretador MIPS R3000

Objetivo da fase: um interpretador que executa o código de máquina original do `GAME.EXE` que está
na RAM emulada. Com ele, o jogo original roda desde o começo, e cada função C# pode ser comparada
com a original.

Arquivo: `src/FF1.Runtime/Mips.cs` (`public static class Mips`). Testes: `src/FF1.Tests/MipsTests.cs`.

Referência do processador (só se precisar): https://psx-spx.consoledev.net/cpuspecifications/

---

## 1. Como uma instrução é formada (32 bits)

| Campo | Bits | Como extrair |
|---|---|---|
| `op` | 31–26 | `w >> 26` |
| `rs` | 25–21 | `(w >> 21) & 31` |
| `rt` | 20–16 | `(w >> 16) & 31` |
| `rd` | 15–11 | `(w >> 11) & 31` |
| `sa` (shamt) | 10–6 | `(w >> 6) & 31` |
| `funct` | 5–0 | `w & 63` |
| `imm` (com sinal) | 15–0 | `(uint)(short)w` |
| `imm` (sem sinal) | 15–0 | `w & 0xFFFF` |
| `target` | 25–0 | `w & 0x3FFFFFF` |

Registrador 0 é **sempre 0**: depois de cada instrução, faça `R[0] = 0`.

## 2. Tabela de instruções

### op = 0 (SPECIAL), escolhido por `funct`

| funct | Nome | Efeito |
|---|---|---|
| 0x00 | SLL | `R[rd] = R[rt] << sa` |
| 0x02 | SRL | `R[rd] = R[rt] >> sa` (lógico, uint) |
| 0x03 | SRA | `R[rd] = (uint)((int)R[rt] >> sa)` |
| 0x04 | SLLV | `R[rd] = R[rt] << (int)(R[rs] & 31)` |
| 0x06 | SRLV | `R[rd] = R[rt] >> (int)(R[rs] & 31)` |
| 0x07 | SRAV | `R[rd] = (uint)((int)R[rt] >> (int)(R[rs] & 31))` |
| 0x08 | JR | salta para `R[rs]` (com delay slot) |
| 0x09 | JALR | `R[rd] = pc_da_instrução + 8`; salta para `R[rs]` |
| 0x0C | SYSCALL | ver seção 5 |
| 0x0D | BREAK | ver seção 5 |
| 0x10 | MFHI | `R[rd] = Hi` |
| 0x11 | MTHI | `Hi = R[rs]` |
| 0x12 | MFLO | `R[rd] = Lo` |
| 0x13 | MTLO | `Lo = R[rs]` |
| 0x18 | MULT | `long p = (long)(int)R[rs] * (int)R[rt]; Hi = (uint)(p >> 32); Lo = (uint)p` |
| 0x19 | MULTU | `ulong p = (ulong)R[rs] * R[rt]; Hi = (uint)(p >> 32); Lo = (uint)p` |
| 0x1A | DIV | ver seção 4 |
| 0x1B | DIVU | ver seção 4 |
| 0x20 | ADD | `R[rd] = R[rs] + R[rt]` (ignore exceção de overflow) |
| 0x21 | ADDU | `R[rd] = R[rs] + R[rt]` |
| 0x22 | SUB | `R[rd] = R[rs] - R[rt]` (ignore overflow) |
| 0x23 | SUBU | `R[rd] = R[rs] - R[rt]` |
| 0x24 | AND | `&` |
| 0x25 | OR | `|` |
| 0x26 | XOR | `^` |
| 0x27 | NOR | `~(R[rs] | R[rt])` |
| 0x2A | SLT | `R[rd] = (int)R[rs] < (int)R[rt] ? 1 : 0` |
| 0x2B | SLTU | `R[rd] = R[rs] < R[rt] ? 1 : 0` |

### op = 1 (REGIMM), escolhido por `rt`

| rt | Nome | Condição de desvio |
|---|---|---|
| 0x00 | BLTZ | `(int)R[rs] < 0` |
| 0x01 | BGEZ | `(int)R[rs] >= 0` |
| 0x10 | BLTZAL | `< 0`, e **sempre** `R[31] = pc + 8` |
| 0x11 | BGEZAL | `>= 0`, e **sempre** `R[31] = pc + 8` |
(Na dúvida com outros valores de rt: use `rt & 1` para escolher BLTZ/BGEZ e `(rt & 0x1E) == 0x10` para o "AL".)

Destino de todo desvio condicional: `pc_da_instrução + 4 + (imm_com_sinal << 2)`.

### Demais `op`

| op | Nome | Efeito |
|---|---|---|
| 0x02 | J | salta para `(pc_da_instrução + 4) & 0xF0000000 | (target << 2)` |
| 0x03 | JAL | `R[31] = pc + 8`; salta como J |
| 0x04 | BEQ | desvia se `R[rs] == R[rt]` |
| 0x05 | BNE | desvia se `!=` |
| 0x06 | BLEZ | desvia se `(int)R[rs] <= 0` |
| 0x07 | BGTZ | desvia se `(int)R[rs] > 0` |
| 0x08 | ADDI | `R[rt] = R[rs] + imm_com_sinal` (ignore overflow) |
| 0x09 | ADDIU | `R[rt] = R[rs] + imm_com_sinal` |
| 0x0A | SLTI | `(int)R[rs] < (int)imm_com_sinal ? 1 : 0` |
| 0x0B | SLTIU | `R[rs] < imm_com_sinal (comparação sem sinal!) ? 1 : 0` |
| 0x0C | ANDI | `R[rt] = R[rs] & imm_sem_sinal` |
| 0x0D | ORI | `|` imm_sem_sinal |
| 0x0E | XORI | `^` imm_sem_sinal |
| 0x0F | LUI | `R[rt] = imm_sem_sinal << 16` |
| 0x10 | COP0 | seção 5 |
| 0x12 | COP2 | seção 6 |
| 0x20 | LB | `R[rt] = (uint)Mem.S8(end)` |
| 0x21 | LH | `R[rt] = (uint)Mem.S16(end)` |
| 0x22 | LWL | seção 3 |
| 0x23 | LW | `R[rt] = Mem.U32(end)` |
| 0x24 | LBU | `R[rt] = Mem.U8(end)` |
| 0x25 | LHU | `R[rt] = Mem.U16(end)` |
| 0x26 | LWR | seção 3 |
| 0x28 | SB | `Mem.W8(end, R[rt])` |
| 0x29 | SH | `Mem.W16(end, R[rt])` |
| 0x2A | SWL | seção 3 |
| 0x2B | SW | `Mem.W32(end, R[rt])` |
| 0x2E | SWR | seção 3 |
| 0x32 | LWC2 | `Gte.EscreverDado(rt, Mem.U32(end))` |
| 0x3A | SWC2 | `Mem.W32(end, Gte.LerDado(rt))` |

`end = R[rs] + imm_com_sinal` para todas as leituras/escritas.

**Simplificação permitida:** o "load delay slot" do R3000 (o valor lido só fica disponível uma
instrução depois) **não** é emulado. O compilador do jogo não depende dele.

Instrução desconhecida: `throw new InvalidOperationException($"Instrução MIPS desconhecida 0x{w:X8} em 0x{pc:X8}")`.

## 3. Leitura/escrita desalinhada (LWL, LWR, SWL, SWR)

```
end = R[rs] + imm ; alinhado = end & ~3u ; s = (int)(end & 3) ; palavra = Mem.U32(alinhado)
LWL: R[rt] = (R[rt] & (0x00FFFFFFu >> (s * 8))) | (palavra << (24 - s * 8))
LWR: R[rt] = (R[rt] & ~(0xFFFFFFFFu >> (s * 8))) | (palavra >> (s * 8))
SWL: Mem.W32(alinhado, (palavra & ~(0xFFFFFFFFu >> (24 - s * 8))) | (R[rt] >> (24 - s * 8)))
SWR: Mem.W32(alinhado, (palavra & ~(0xFFFFFFFFu << (s * 8))) | (R[rt] << (s * 8)))
```
Atenção: em C#, `x >> 32` e `x << 32` **não** dão 0 (o deslocamento usa só 5 bits). As fórmulas acima
nunca deslocam 32, mas não as "simplifique".
Teste obrigatório (T6.2): ver a tabela de testes.

## 4. Divisão

```
DIV:  n = (int)R[rs], d = (int)R[rt]
      se d == 0:            Lo = (n >= 0) ? 0xFFFFFFFF : 1 ;  Hi = (uint)n
      se n == int.MinValue e d == -1:  Lo = 0x80000000 ; Hi = 0
      senão:                Lo = (uint)(n / d) ; Hi = (uint)(n % d)
DIVU: n = R[rs], d = R[rt]
      se d == 0:            Lo = 0xFFFFFFFF ; Hi = n
      senão:                Lo = n / d ; Hi = n % d
```

## 5. COP0, SYSCALL, BREAK

- `op = 0x10`, `rs = 0x00` MFC0: `R[rt] = Cop0[rd]`; `rs = 0x04` MTC0: `Cop0[rd] = R[rt]`;
  `rs = 0x10` e `funct = 0x10` RFE: não faz nada. Guarde `Cop0` num `uint[32]`.
- SYSCALL: `Log.AvisoUmaVez("syscall"+R[4], $"SYSCALL a0={R[4]} em 0x{pc:X8}")` e continue
  (não salta). As funções PsyQ que usam syscall (`EnterCriticalSection`…) são substituídas por C# na fase 7.
- BREAK: o compilador põe `break` depois de divisões por zero. Se acontecer:
  `Log.Erro($"BREAK em 0x{pc:X8}")` e continue.

## 6. COP2 (GTE)

- `op = 0x12` e bit 25 ligado (`(w & (1 << 25)) != 0`): comando → `Gte.Comando(w & 0x1FFFFFF)`.
- Senão, por `rs`: `0x00` MFC2 `R[rt] = Gte.LerDado(rd)`; `0x02` CFC2 `R[rt] = Gte.LerControle(rd + 32)`;
  `0x04` MTC2 `Gte.EscreverDado(rd, R[rt])`; `0x06` CTC2 `Gte.EscreverControle(rd + 32, R[rt])`.
  (Controle usa os índices 32–63 na API do `Gte`; ver FASE_5, T5.1.)

## 7. Laço principal e delay slot

Use duas variáveis: `pc` (instrução a executar agora) e `proximo` (a seguinte). Assim o delay slot
acontece sozinho:

```
pc = inicio ; proximo = inicio + 4
enquanto pc != Sentinela:
    (ver seção 8: interceptar chamadas)
    w = Mem.U32(pc) ; Cpu.Pc = pc
    atual = pc ; pc = proximo ; proximo = proximo + 4
    executa w ; um salto/desvio tomado faz:  proximo = destino
    R[0] = 0 ; Instrucoes++
```
Um salto muda só o `proximo`, então a instrução seguinte ao salto (o delay slot) ainda roda.

`Sentinela = 0xFFFFFFF0`: endereço falso colocado em `ra` quando o C# chama uma função MIPS. Quando
a função faz `jr ra`, o `pc` vira a sentinela e o laço termina.

## 8. Ligação com o Despacho (o coração do modo híbrido)

### 8.1 MIPS chamando C#

Depois de `J`, `JAL`, `JR` e `JALR`, guarde o destino em `alvoPendente`. No começo de cada volta do
laço, se `pc == alvoPendente`:
1. `alvoPendente = 0xFFFFFFFF`;
2. se `Mips.InterceptarCSharp && Despacho.Tem(pc)`:
   - `n = Despacho.QuantidadeDeParametros(pc)`; argumentos: `a0..a3` (R[4..7]) e, do 5º em diante,
     `Mem.U32(R[29] + 0x10 + 4 * (i - 4))`;
   - guarde `s0..s7` (R[16..23]), `gp` (28), `sp` (29), `fp` (30), `ra` (31);
   - `R[2] = Mips.ChamarCSharp(pc, argumentos)`  (campo `public static Func<uint, uint[], uint> ChamarCSharp = Despacho.ChamarCSharp;` — o verificador da fase 8 troca esse campo);
   - restaure os registradores guardados;
   - `pc = R[31]` ; `proximo = pc + 4` ; volte ao começo do laço.

### 8.2 C# chamando MIPS

```csharp
public static uint Chamar(uint endereco, params uint[] argumentos)
```
1. guarde `sp` e `ra`;
2. `R[29] -= 0x20 + 4 * max(0, argumentos.Length - 4)` (espaço que a função MIPS pode usar para
   guardar a0–a3, e os argumentos extras);
3. `a0..a3 = argumentos[0..3]`; argumentos 5+ em `Mem.W32(R[29] + 0x10 + 4*(i-4), ...)`;
4. `R[31] = Sentinela`; `Executar(endereco)`;
5. `uint v0 = R[2]`; restaure `sp` e `ra`; retorne `v0`.

`Executar` precisa ser **reentrante** (pode ser chamado de dentro de uma função C# que foi chamada
pelo próprio interpretador): use só variáveis locais para `pc`, `proximo` e `alvoPendente`.

### 8.3 Instalar

```csharp
public static void Instalar() => Despacho.ChamarOriginal = Chamar;
```

## 9. BIOS

Se `pc` (sem os 3 bits altos: `pc & 0x1FFFFFFF`) for `0xA0`, `0xB0` ou `0xC0`: é uma chamada da BIOS,
função número `R[9]` (t1).
```
R[2] = Mips.ChamarBios != null ? Mips.ChamarBios(tabela 'A'/'B'/'C', R[9]) : 0
se ChamarBios == null: Log.AvisoUmaVez(..., $"BIOS {tabela}({R[9]:X2}) chamada por ra=0x{R[31]:X8}")
pc = R[31] ; proximo = pc + 4
```
(`public static Func<char, uint, uint> ChamarBios;` — a fase 7 pode preencher.)

## 10. Contador de quadros

`public static long Instrucoes` conta todas as instruções. Também mantenha `InstrucoesNoQuadro`.
Quando `InstrucoesNoQuadro >= 564480` (33,8688 MHz / 60): zere-o e chame
`Mips.QuadroSemVSync?.Invoke()` (a fase 7C usa isso para simular a interrupção de vídeo).
`public static void ZerarQuadro() => InstrucoesNoQuadro = 0;` (chamado pelo `VSync` da fase 7C).

---

## T6.1 — Esqueleto, ALU e laço

**Pré-requisitos:** T5.4.

**Passos:** crie `Mips.cs` com: campos da seção 7–10 (`Sentinela`, `Instrucoes`, `InstrucoesNoQuadro`,
`InterceptarCSharp = true`, `ChamarCSharp`, `ChamarBios`, `QuadroSemVSync`, `Cop0`), o método
`Executar(uint inicio)`, `Chamar`, `Instalar`, e as instruções SPECIAL de ALU (SLL…SLTU, sem JR/JALR,
MULT/DIV), ADDI…LUI. Deixe as outras lançando a exceção de instrução desconhecida por enquanto.

**Verificação:** em `MipsTests.cs` (`[NonParallelizable]`, `Mem.Zerar(); Cpu.Reiniciar();` no SetUp),
um auxiliar que escreve um programa na RAM:
```csharp
static void Programa(uint inicio, params uint[] palavras)
{
    for (int i = 0; i < palavras.Length; i++) Mem.W32(inicio + (uint)(i * 4), palavras[i]);
}
```
Teste "retorna 6": programa em `0x80100000`:
```
0x24020005   addiu v0, zero, 5
0x03E00008   jr ra
0x24420001   addiu v0, v0, 1      <- delay slot: executa antes do retorno
```
`Mips.Chamar(0x80100000)` → `6`. (Para este teste o JR precisa existir: implemente o JR já aqui.)

Teste "aritmética": `lui t0,0x1234` (`0x3C081234`), `ori t0,t0,0x5678` (`0x35085678`),
`sra v0,t0,4` (`0x00081103`), `jr ra` (`0x03E00008`), `nop` (`0x00000000`) → `0x01234567`.

Teste "slt com sinal": `addiu t0,zero,-1` (`0x2408FFFF`), `slti v0,t0,1` (`0x29020001`), `jr ra`, `nop` → `1`;
e `sltiu v0,t0,1` (`0x2D020001`) no lugar → `0`.

---

## T6.2 — Leituras e escritas

**Pré-requisitos:** T6.1.

**Passos:** LB, LH, LW, LBU, LHU, SB, SH, SW, LWL, LWR, SWL, SWR.

**Verificação (testes):**
- Prepare `Mem.W32(0x80110000, 0x44332211); Mem.W32(0x80110004, 0x88776655)`.
- Programa: `lui a1,0x8011` (`0x3C058011`), `lwl v0,4(a1)` (`0x88A20004`), `lwr v0,1(a1)` (`0x98A20001`),
  `jr ra`, `nop`. Resultado: `0x55443322` (leitura desalinhada de 4 bytes a partir de 0x80110001).
- `lb` de um byte `0x80` dá `0xFFFFFF80`; `lbu` dá `0x00000080`.
- Escrita desalinhada: com `R[t0] = 0xAABBCCDD` (`lui t0,0xAABB` `0x3C08AABB`, `ori t0,t0,0xCCDD`
  `0x3508CCDD`), `swl t0,4(a1)` (`0xA8A80004`), `swr t0,1(a1)` (`0xB8A80001`): depois
  `Mem.U32(0x80110000) == 0xBBCCDD11` e `Mem.U32(0x80110004) == 0x887766AA`.

---

## T6.3 — Saltos e desvios

**Pré-requisitos:** T6.2.

**Passos:** J, JAL, JR, JALR, BEQ, BNE, BLEZ, BGTZ, BLTZ, BGEZ, BLTZAL, BGEZAL (com delay slot).

**Verificação:** teste de laço — soma de 1 a 10:
```
0x80100000: 0x00001021  addu v0, zero, zero
0x80100004: 0x2408000A  addiu t0, zero, 10
0x80100008: 0x00481021  addu v0, v0, t0        <- laço
0x8010000C: 0x2508FFFF  addiu t0, t0, -1
0x80100010: 0x1500FFFD  bne t0, zero, -3   (volta para 0x80100008)
0x80100014: 0x00000000  nop
0x80100018: 0x03E00008  jr ra
0x8010001C: 0x00000000  nop
```
→ `55`.
Teste de chamada: em `0x80100100`: `jal 0x80100200` (`0x0C040080`), `nop`, e para voltar ao chamador
original você precisa ter salvo `ra` — use este programa:
```
0x80100100: 0x27BDFFE8  addiu sp, sp, -24
0x80100104: 0xAFBF0010  sw ra, 16(sp)
0x80100108: 0x0C040080  jal 0x80100200
0x8010010C: 0x24040007  addiu a0, zero, 7     <- delay slot: a0 = 7
0x80100110: 0x8FBF0010  lw ra, 16(sp)
0x80100114: 0x27BD0018  addiu sp, sp, 24
0x80100118: 0x03E00008  jr ra
0x8010011C: 0x00000000  nop
0x80100200: 0x03E00008  jr ra
0x80100204: 0x00841021  addu v0, a0, a0       <- delay slot: v0 = 14
```
`Mips.Chamar(0x80100100)` → `14`.

---

## T6.4 — Multiplicação e divisão

**Pré-requisitos:** T6.3.

**Passos:** MULT, MULTU, DIV, DIVU, MFHI, MFLO, MTHI, MTLO (seção 4).

**Verificação:** monte programas com `mult`/`div` e confira: `-7 / 2` → Lo = `-3`, Hi = `-1`;
`DIVU 7 / 0` → Lo = `0xFFFFFFFF`, Hi = `7`; `MULT 0x10000 × 0x10000` → Hi = `1`, Lo = `0`.
(Codificação: `div rs,rt` = `(rs<<21)|(rt<<16)|0x1A`; `mflo rd` = `(rd<<11)|0x12`; `mfhi rd` = `(rd<<11)|0x10`.)

---

## T6.5 — COP0, COP2, SYSCALL, BREAK, BIOS

**Pré-requisitos:** T6.4.

**Passos:** seções 5, 6 e 9 (inclui LWC2/SWC2).

**Verificação:** programa: `lui t0,0x0000`... use este:
```
0x24080005  addiu t0, zero, 5
0x48884800  mtc2 t0, $9        (IR1 = 5)
0x48024800  mfc2 v0, $9
0x03E00008  jr ra
0x00000000  nop
```
→ `5`. E um teste de BIOS: com `Mips.ChamarBios = (t, n) => t == 'B' && n == 0x32 ? 42u : 0u;`
programa `addiu t2,zero,0xB0` (`0x240A00B0`), `jr t2` (`0x01400008`), `addiu t1,zero,0x32`
(`0x24090032`) → `42`.

---

## T6.6 — Interceptação do Despacho

**Pré-requisitos:** T6.5.

**Passos:** seção 8.1.

**Verificação:** registre uma função de teste C# `[Ps1(0x80100200)] public static int Dobro(int a) => a * 100;`
(numa classe de teste). Rode o programa de chamada do T6.3 com `Despacho.Registrar(...)` feito:
o resultado agora é `700` (a versão C# substituiu a MIPS). Com `Despacho.Desligar(0x80100200)` → `14`.

---

## T6.7 — Teste com o GAME.EXE real

**Pré-requisitos:** T6.6, T4.5.

**Passos:** testes que carregam `dados/iso/GAME.EXE` (use o mesmo método `CaminhoGameExe()` do
`RuntimeTests.cs`):
1. `Mem.Zerar(); Cpu.Reiniciar(); Gte.Reiniciar(); Despacho.Limpar(); CarregadorExe.Carregar(...)`.
2. `Mips.Chamar(0x8006D378, 1)` (srand(1)); depois três `Mips.Chamar(0x8006D348)` (rand) →
   `16838`, `5758`, `10113`.
3. `reset_game_vars` original: escreva `Mem.W16(0x800B4318 + 0x34, 0)` (personagem 0 ativo) e
   `Mem.W16(0x800B4318 + 0xF4 + 0x34, 0xFFFF)` (personagem 1 inativo); `Mips.Chamar(0x80014498)`;
   confira `Mem.U32(0x800941B0) == 50000`, `Mem.U16(0x800B4318 + 0x42) == 0x17C`,
   `Mem.U16(0x800B4318 + 0x48) == 0x180`, `Mem.U16(0x800B4318 + 0xF4 + 0x42) == 0`.
4. **Comparação MIPS × C#** (prévia do verificador): se o T4.6 foi feito, registre
   `typeof(FF1.Game.Jogo).Assembly`; faça uma cópia de `Mem.Ram`; rode o original com
   `Despacho.Desligar(0x80014498)`; guarde a RAM; restaure a cópia; `Despacho.Ligar(...)`; rode
   `Despacho.Chamar(0x80014498)`; compare as duas RAMs **byte a byte** → iguais.

**Verificação:** `dotnet test` → todos aprovados.

---

## T6.8 — Medir a velocidade

**Pré-requisitos:** T6.7.

**Passos:** teste marcado `[Explicit]` que roda o laço do T6.3 com `t0 = 10.000.000` (troque o
`addiu t0,zero,10` por `lui t0,0x0098` `0x3C080098` + `ori t0,t0,0x9680` `0x35089680`) e mede com
`Stopwatch`. Escreva o resultado (milhões de instruções por segundo) no Diário.

**Verificação:** pelo menos **30 milhões** de instruções/s em Release
(`dotnet test -c Release --filter "Name~Velocidade"`). Se for menos: tire `Log`/`Dictionary` de dentro
do laço, leia a RAM direto do vetor quando o endereço estiver na RAM, evite `params`/alocações no laço.
