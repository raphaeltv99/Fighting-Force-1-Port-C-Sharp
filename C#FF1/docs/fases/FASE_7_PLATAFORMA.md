# Fase 7 — Plataforma (bibliotecas do PS1 em C#)

Objetivo da fase: substituir, em C#, tudo que o jogo usa do "hardware" do PS1: tempo/vídeo,
controle, CD, gráficos (GPU), Memory Card, som (SPU) e ponto flutuante. Ao fim desta fase o
interpretador consegue rodar o `GAME.EXE` original (fase 8).

## Como esta fase funciona

O `GAME.EXE` contém as bibliotecas PsyQ. Há três tratamentos, e cada função tem o seu:

| Tratamento | O que é | Onde | Quem roda no modo híbrido |
|---|---|---|---|
| **HLE** (reimplementar) | escrever em C# o que a função faz, sem usar o código original. Registrada com `[Ps1(endereço)]` → o interpretador chama a versão C# no lugar da original. | `FF1.Psx/PsyQ.*.cs` | C# |
| **PORTAR** | traduzir o C de referência, igual a uma função do jogo (documento 03). Só lida com RAM. | `FF1.Psx/Portadas/F_<END>_<nome>.cs` (classe `PsyQ`) | C# |
| **HARDWARE** | não mexer na função: o código original roda no interpretador e escreve nos registradores de hardware; o C# emula esses **registradores**. | `FF1.Psx/Hardware/*.cs` | MIPS original + C# do hardware |

O SPU (som) usa **HARDWARE** (os registradores do SPU são bem documentados; os parâmetros das
funções `Spu*` não). Todo o resto usa HLE ou PORTAR.

O endereço de cada função PsyQ está em `game/ff1_v3/GAME.EXE.hle` e no nome do arquivo em
`referencia/GAME/` (ex.: `8006F7B4_DrawOTag.c` → `[Ps1(0x8006F7B4)]`). **Leia o `.c` de referência
de toda função HLE antes de reimplementá-la**: ele mostra os parâmetros e o que é retornado.

### Funções com o mesmo nome em dois endereços

O `.hle` tem `memcpy` em `0x8006D27C` e `0x80075320`, `memset` em `0x8006D31C` e `0x80071B4C`,
`memclr` em `0x800762F8`, `0x80076470` e `0x80076718`. Faça **um método por endereço**: o primeiro com
o nome normal (`memcpy`), os outros com o endereço no nome (`memcpy_80075320`) chamando o primeiro.

### Tabela das 108 funções PsyQ que o jogo chama diretamente

Todas precisam existir em C# (com estes nomes) antes da fase 9, porque o código portado as chama.

| Tarefa | Funções | Tratamento |
|---|---|---|
| T7.3 | `memset memcpy memmove memcmp strcpy strcat strlen` | HLE |
| T7.4 | `sprintf` | HLE |
| T7.5 | `rand srand __main` | PORTAR |
| T7.6 | `ResetCallback EnterCriticalSection ExitCriticalSection OpenEvent EnableEvent TestEvent PCcreat PCwrite PCclose` | HLE |
| T7.7 | `VSync VSyncCallback` | HLE |
| T7.8 | `SetRCnt GetRCnt StartRCnt StopRCnt ResetRCnt` | HLE |
| T7.10 | `InitPAD StartPAD ChangeClearPAD StopPAD2` | HLE |
| T7.13 | `CdInit CdControl CdControlB CdSync CdGetToc CdMix CdRead CdReadSync CdSearchFile CdSetDebug` | HLE |
| T7.17–T7.23 | `ResetGraph SetGraphDebug SetDispMask DrawSync DrawSyncCallback DrawOTag DrawOTagEnv DrawPrim LoadImage StoreImage PutDrawEnv PutDispEnv` | HLE |
| T7.24 | `SetDefDrawEnv SetDefDispEnv GetTPage SetDrawMode SetPolyF3 SetPolyF4 SetPolyG4 SetPolyGT4 SetSprt SetSemiTrans SetShadeTex SetBlockFill LoadClut LoadClut2` | PORTAR |
| T7.25 | `InitGeom` | HLE · `SetGeomOffset SetGeomScreen RotTrans VectorNormalS` PORTAR |
| T7.26–T7.27 | `InitCARD StartCARD StopCARD _bu_init _card_info _card_load _card_clear open read write close erase format firstfile2 nextfile` | HLE |
| T7.28–T7.32 | `SpuInit SpuInitMalloc SpuMalloc SpuSetCommonAttr SpuSetVoiceAttr SpuSetKey SpuSetKeyOnWithAttr SpuSetReverb SpuSetReverbModeParam SpuSetReverbVoice SpuReserveReverbWorkArea SpuSetTransferMode SpuSetTransferStartAddr SpuWrite SpuIsTransferCompleted` | HARDWARE (agora) · PORTAR (fase 10) |
| T7.33 | `__addsf3 __divsf3 __fixsfsi __floatsisf` | HLE |
| — | `setjmp longjmp` | ficam em MIPS; tratados na fase 9 (`main`) |

---

# 7A — Base da plataforma

## T7.1 — Interface com a janela e relógio virtual

**Pré-requisitos:** T6.7.

**Passos:** crie `src/FF1.Psx/Plataforma.cs`:

```csharp
// Ponte entre a plataforma (FF1.Psx) e o programa (FF1.App): janela, entrada, áudio, tempo.
namespace FF1.Psx;

public interface IJanela
{
    /// <summary>true quando o usuário fechou a janela.</summary>
    bool DeveFechar { get; }
    /// <summary>Processa eventos do sistema (teclado, fechar janela). Chamado uma vez por quadro.</summary>
    void ProcessarEventos();
    /// <summary>Mostra a área da VRAM indicada. vram tem 1024*512 pixels de 16 bits.</summary>
    void ApresentarQuadro(ushort[] vram, int x, int y, int largura, int altura, bool cor24Bits, bool exibicaoLigada);
    /// <summary>Botões do controle 'porta' (0 ou 1) no formato PS1, 1 = pressionado (bit 0 SELECT ... bit 15 QUADRADO).</summary>
    ushort LerBotoes(int porta);
    /// <summary>Envia áudio estéreo 44100 Hz: 'quadros' pares (esquerda, direita).</summary>
    void EnviarAudio(short[] amostras, int quadros);
}

/// <summary>Implementação sem janela (testes e verificação em lote).</summary>
public sealed class JanelaNula : IJanela
{
    public bool DeveFechar => false;
    public void ProcessarEventos() { }
    public void ApresentarQuadro(ushort[] vram, int x, int y, int largura, int altura, bool cor24Bits, bool exibicaoLigada) { }
    public ushort LerBotoes(int porta) => Roteiro?.Invoke(porta) ?? 0;
    public void EnviarAudio(short[] amostras, int quadros) { }
    /// <summary>Entrada simulada (fase 8, arquivo de roteiro).</summary>
    public Func<int, ushort> Roteiro;
}

public static class Plataforma
{
    public static IJanela Janela = new JanelaNula();
    /// <summary>Se true, não espera 1/60 s entre quadros (verificação em lote).</summary>
    public static bool VelocidadeMaxima;
    /// <summary>Quantos quadros (VBlanks) já passaram.</summary>
    public static long Quadros;
    /// <summary>Relógio virtual em ciclos de CPU (33,8688 MHz). Avança 564480 por quadro.
    /// Usado pelos contadores (RCnt) — determinístico, igual em toda execução.</summary>
    public static long Ciclos => Quadros * 564480L + Runtime.Mips.InstrucoesNoQuadro;
}
```
(Se o seu `Mips` deu outro nome ao contador do quadro, use o seu.)

**Verificação:** `dotnet build` → 0 erros.

---

## T7.2 — Roteador de hardware

**Objetivo:** encaminhar leituras/escritas em `0x1F801000`–`0x1F802FFF` para quem emula aquele
registrador (por enquanto, só registra no log; o SPU entra no T7.28).

**Pré-requisitos:** T7.1.

**Passos:** crie `src/FF1.Psx/Hardware/Roteador.cs` com `public static class Roteador`:
- `public static void Instalar()` que troca `Mem.LerHardware` e `Mem.EscreverHardware` por métodos
  próprios;
- dentro deles: `if (end >= 0x1F801C00 && end < 0x1F802000) → Spu` (T7.28),
  `if (end >= 0x1F8010C0 && end < 0x1F8010D0) → Dma4` (T7.28),
  `0x1F8010F0`/`0x1F8010F4` (DPCR/DICR) → guarde e devolva o último valor escrito,
  `0x1F801070`/`0x1F801074` (I_STAT/I_MASK) → guarde e devolva,
  senão → o mesmo aviso de antes (`Log.AvisoUmaVez`, com `Cpu.Pc`).
- Enquanto o SPU não existe, os ramos do SPU/DMA4 só guardam o valor num `Dictionary<uint,uint>` e
  devolvem o último valor escrito.

**Verificação:** teste: depois de `Roteador.Instalar()`, `Mem.W16(0x1F801DAA, 0xC000)` e
`Mem.U16(0x1F801DAA)` → `0xC000`.

---

# 7B — Biblioteca C

## T7.3 — Memória e textos (HLE)

**Pré-requisitos:** T7.2.

**Passos:** crie `src/FF1.Psx/PsyQ.Libc.cs` (`public static partial class PsyQ`). Para cada função:
abra o `.c` de referência para confirmar parâmetros e retorno, e implemente usando `Mem`:

| Função | Endereço | Assinatura C# | Retorno |
|---|---|---|---|
| `memset` | `0x8006D31C` | `uint memset(uint dst, int valor, int n)` | `dst` |
| `memset_80071B4C` | `0x80071B4C` | igual | `dst` |
| `memcpy` | `0x8006D27C` | `uint memcpy(uint dst, uint src, int n)` | `dst` |
| `memcpy_80075320` | `0x80075320` | igual | `dst` |
| `memmove` | ver `.hle` | `uint memmove(uint dst, uint src, int n)` (cuidado com sobreposição) | `dst` |
| `memcmp` | ver `.hle` | `int memcmp(uint a, uint b, int n)` | <0, 0, >0 (diferença dos bytes sem sinal) |
| `strcpy` | ver `.hle` | `uint strcpy(uint dst, uint src)` | `dst` |
| `strcat` | ver `.hle` | `uint strcat(uint dst, uint src)` | `dst` |
| `strlen` | ver `.hle` | `int strlen(uint s)` | tamanho |
| `memchr`, `strcmp`, `strncmp` | ver `.hle` | (não chamados pelo jogo, mas por bibliotecas) | — |

`n <= 0` não faz nada. Para achar o endereço: `Select-String -Path "game\ff1_v3\GAME.EXE.hle" -Pattern "=memmove"`.

**Verificação:** testes em `src/FF1.Tests/LibcTests.cs` cobrindo: memset preenche e retorna dst;
memcpy; memmove com sobreposição para frente e para trás; memcmp igual/menor/maior; strcpy+strcat+strlen
("ABC"+"DE" → "ABCDE", 5).

---

## T7.4 — sprintf (HLE)

**Pré-requisitos:** T7.3.

**Passos:** em `PsyQ.Libc.cs`:
```csharp
[Ps1(0x________)]  // endereço de sprintf no .hle
public static int sprintf(uint destino, uint formato, uint a1 = 0, uint a2 = 0, uint a3 = 0,
                          uint a4 = 0, uint a5 = 0, uint a6 = 0)
```
Interprete o texto de formato da RAM e escreva o resultado (ASCII + 0) em `destino`. Retorne o número
de caracteres escritos (sem o 0). Formatos que aparecem no GAME.EXE (todos devem funcionar):
`%d %u %x %c %s %p %%`, com bandeira `0` ou `-`, largura e precisão: `%02x %04x %08x %3d %8d %2.2x %0d`.
`%s` lê um texto da RAM no endereço do argumento. `%x` em minúsculas. Formato desconhecido:
copie o texto como está e `Log.AvisoUmaVez`.

**Atenção:** quando o interpretador chama `sprintf`, o `Despacho` lê até `a3` dos registradores e o
resto da pilha (fase 6, seção 8.1) — por isso os parâmetros extras existem.

**Verificação:** testes: `"%d"` com -5 → `"-5"`; `"%04x"` com 0xAB → `"00ab"`; `"%3d|"` com 7 → `"  7|"`;
`"%s-%c"` com texto "HAWK" e 0x41 → `"HAWK-A"`; `"%2.2x"` com 5 → `"05"`; retorno = tamanho.

---

## T7.5 — rand, srand, __main (PORTAR)

**Objetivo:** primeira experiência de "portar do C" uma função de biblioteca.

**Pré-requisitos:** T7.4.

**Passos:** traduza `referencia/GAME/8006D348_rand.c`, `8006D378_srand.c` e `8006CD5C___main.c`
seguindo o documento 03, em `src/FF1.Psx/Portadas/F_8006D348_rand.cs` etc. Use o
`docs/modelos/MODELO_FUNCAO.cs`, trocando `namespace FF1.Game;` por `namespace FF1.Psx;` e
`partial class Jogo` por `partial class PsyQ`. `rand` usa a semente guardada na RAM em `0x80094E88`
— **não** use `System.Random`.

**Verificação:** teste: `srand(1)`, três `rand()` → `16838, 5758, 10113`. E o mesmo teste do T6.7
com o Despacho registrado para `FF1.Psx`: o interpretador chamando rand agora usa o C# e dá os mesmos números.

---

# 7C — Sistema: eventos, callbacks, VSync, contadores

## T7.6 — Eventos, seções críticas, callbacks, debug (HLE)

**Pré-requisitos:** T7.5.

**Passos:** crie `src/FF1.Psx/PsyQ.Sistema.cs`:
- `EnterCriticalSection()` → retorna 1; `ExitCriticalSection()` → nada.
- Tabela de até 16 eventos: `classe, spec, modo, funcao, estado` (0 = desligado, 1 = ligado,
  2 = disparado).
  - `OpenEvent(uint classe, int spec, int modo, uint funcao)` → cria e retorna `0xF1000000 | índice`.
    Registre `Log.Info($"OpenEvent classe=0x{classe:X8} spec=0x{spec:X} modo=0x{modo:X} func=0x{funcao:X8}")`.
  - `EnableEvent(uint ev)` → estado 1, retorna 1. (`DisableEvent`, `CloseEvent` se existirem no .hle: estado 0.)
  - `TestEvent(uint ev)` → se estado 2: volta para 1 e retorna 1; senão 0.
  - `public static void DispararEvento(uint classe, int spec)` (não é PsyQ, é para uso interno): todo
    evento ligado com mesma classe e spec vira estado 2; se `modo == 0x1000` e `funcao != 0`,
    chama `Despacho.Chamar(funcao)`.
- `ResetCallback()` → limpa callbacks guardados (VSync, DrawSync), retorna 0.
- `PCcreat`, `PCwrite`, `PCclose` (arquivos no PC de desenvolvimento, não existem) → retornam -1.
- `printf(uint formato, ...)` e `puts(uint texto)`: escreva no log com `Log.Info("[PS1] " + texto)`
  (use o formatador do sprintf). Endereços no `.hle`.
- `FlushCache()` → nada.

**Verificação:** teste: abrir um evento, `TestEvent` → 0; `DispararEvento` → `TestEvent` → 1 e depois 0.

---

## T7.7 — VSync e o "fim de quadro" (HLE)

**Objetivo:** o coração do tempo do jogo.

**Pré-requisitos:** T7.6.

Leia `referencia/GAME/80075A20_VSync.c`. Comportamento do VSync(modo) do PsyQ:
| modo | Efeito | Retorno |
|---|---|---|
| `< 0` (ex. -1) | não espera | número total de VBlanks desde o início |
| `0` | espera o próximo VBlank | linhas horizontais desde a última chamada (use 263 por quadro; pode ser aproximado) |
| `1` | não espera | linhas desde a última chamada |
| `n > 1` | espera até completar n VBlanks desde a **última chamada** de VSync | como modo 0 |

O contador de VBlanks do PsyQ fica na RAM em `0x8008CAE8` (no C: `DAT_8008cae8`). Mantenha-o
atualizado na RAM também (`W32(0x8008CAE8, ...)`), porque outras funções da biblioteca o leem.

**Passos:** em `PsyQ.Sistema.cs`:
1. `public static void InterrupcaoVBlank()` — simula UM VBlank do hardware, nesta ordem:
   1. se `!Plataforma.VelocidadeMaxima`: espere até completar 1/60 s desde o VBlank anterior
      (`Stopwatch`; use `Thread.Sleep(1)` no laço de espera, nunca espera ocupada sem Sleep);
   2. `Plataforma.Janela.ProcessarEventos()`; se `Plataforma.Janela.DeveFechar` → `Environment.Exit(0)`;
   3. apresente a tela: chame `Gpu.Apresentar()` (crie o método vazio agora; T7.22 o implementa);
   4. atualize os controles: `Controles.AtualizarBuffers()` (método vazio agora; T7.10);
   5. produza o áudio do quadro: `Audio.ProduzirQuadro()` (método vazio agora; T7.31);
   6. `Plataforma.Quadros++`; `W32(0x8008CAE8, U32(0x8008CAE8) + 1)`; `Mips.ZerarQuadro()`;
   7. se houver callback de VSync (guardado pelo `VSyncCallback`): `Despacho.Chamar(callback)`.
2. `[Ps1(0x80075A20)] public static int VSync(int modo)` — conforme a tabela, usando `InterrupcaoVBlank()`.
3. `[Ps1(0x80075CA4)] public static int VSyncCallback(uint funcao)` → guarda, retorna 0.
4. `public static void Esperar() => InterrupcaoVBlank();` — usado por laços de espera no código portado
   (documento 03, seção 11).
5. Ligue `Mips.QuadroSemVSync = InterrupcaoVBlank;` num método `public static void Instalar()` desta
   classe (o Boot da fase 8 chama).

**Verificação:** testes com `Plataforma.VelocidadeMaxima = true`: `VSync(-1)` → 0; `VSync(0)` duas vezes →
`VSync(-1)` → 2; `U32(0x8008CAE8)` → 2; um callback de teste registrado no Despacho é chamado 1 vez por VSync(0).

---

## T7.8 — Contadores (RCnt) (HLE)

**Pré-requisitos:** T7.7.

`spec` = `0xF2000000 + n` (n = 0, 1, 2) ou `0xF2000003` (VBlank).
| Função | Efeito |
|---|---|
| `SetRCnt(uint spec, ushort alvo, int modo)` | guarda alvo e modo; retorna 1 |
| `GetRCnt(uint spec)` | valor atual do contador (16 bits) |
| `StartRCnt(uint spec)` / `StopRCnt(uint spec)` | liga/desliga; retorna 1 |
| `ResetRCnt(uint spec)` | zera; retorna 1 |

Valor dos contadores a partir de `Plataforma.Ciclos` (o relógio virtual, determinístico):
contador 0 = ciclos; contador 1 = ciclos / 2152 (linhas); contador 2 = ciclos / 8 (se o bit 9 do
modo estiver ligado) senão ciclos; contador 3 = `Plataforma.Quadros`. Desconte o valor do momento do
último `ResetRCnt` e faça `% (alvo + 1)` se o alvo for diferente de 0, senão `% 0x10000`.
Registre `Log.Info` em cada `SetRCnt` (para sabermos como o jogo usa).

**Verificação:** teste: `ResetRCnt(0xF2000003)`, 3 × `VSync(0)` → `GetRCnt(0xF2000003)` = 3.

---

# 7D — Janela e controle

## T7.9 — Janela com Raylib

**Pré-requisitos:** T7.8.

**Passos:** crie `src/FF1.App/JanelaRaylib.cs` implementando `IJanela` (namespace `FF1.App`,
`using Raylib_cs;` e `using static Raylib_cs.Raylib;`):
- construtor: `SetConfigFlags(ConfigFlags.ResizableWindow)`; `InitWindow(960, 720, "Fighting Force 1 - C#")`;
  `InitAudioDevice()`; crie uma `Image`/`Texture2D` de 640×512 RGBA para o quadro;
- `ProcessarEventos()`: nada extra (a Raylib processa no `EndDrawing`); `DeveFechar` = `WindowShouldClose()`;
- `ApresentarQuadro(...)`: converta a área da VRAM para RGBA (seção 7F, T7.22), atualize a textura
  (`UpdateTexture`), e desenhe com `BeginDrawing / ClearBackground(Color.Black) / DrawTexturePro`
  esticando para caber na janela em 4:3, centralizado; `EndDrawing`. Se `exibicaoLigada` for false,
  desenhe só preto;
- `LerBotoes` → T7.10; `EnviarAudio` → T7.31 (por enquanto vazio).

Acrescente ao `Program.cs` do App um modo de teste: se `args` contém `--teste-janela`, crie a janela,
preencha uma VRAM falsa com faixas coloridas (vermelho `0x001F`, verde `0x03E0`, azul `0x7C00`) e
apresente em laço até fechar.

**Verificação:** `dotnet run --project FF1.App -- --teste-janela` abre a janela com 3 faixas de cor.
(Peça ao usuário para confirmar visualmente, e anote no Diário.)

---

## T7.10 — Controle (HLE)

**Pré-requisitos:** T7.9.

Como o PS1 entrega o controle: o jogo chama `InitPAD(buf1, tam1, buf2, tam2)` com dois buffers na RAM.
A cada VBlank, a BIOS escreve em cada buffer:
| byte | valor |
|---|---|
| 0 | `0x00` controle conectado (`0xFF` = desconectado) |
| 1 | `0x41` = controle digital (tipo 4, 1 meia-palavra de dados) |
| 2 | botões, byte baixo, **invertido** (bit 0 = pressionado) |
| 3 | botões, byte alto, invertido |

Bits dos botões: 0 SELECT, 1 L3, 2 R3, 3 START, 4 CIMA, 5 DIREITA, 6 BAIXO, 7 ESQUERDA, 8 L2, 9 R2,
10 L1, 11 R1, 12 TRIÂNGULO, 13 CÍRCULO, 14 XIS, 15 QUADRADO.

**Passos:**
1. `src/FF1.Psx/Controles.cs` (`public static class Controles`): guarda os endereços/tamanhos dos dois
   buffers e se está ligado (`StartPAD`); `AtualizarBuffers()` (chamado no VBlank, T7.7): se ligado,
   para cada porta escreve os 4 bytes acima com `~Plataforma.Janela.LerBotoes(porta)`.
   Porta 1 sem controle: escreva `0xFF` no byte 0.
2. `src/FF1.Psx/PsyQ.Controle.cs`: `InitPAD(uint b1, int t1, uint b2, int t2)` (guarda; retorna 1?
   confira no `.c`), `StartPAD()`, `StopPAD2()`, `ChangeClearPAD(int x)` (nada). Endereços no `.hle`.
   Registre `Log.Info` com os endereços dos buffers.
3. Em `JanelaRaylib.LerBotoes(porta)`: porta 0 = teclado **e** controle 0; porta 1 = controle 1.
   Teclado: setas = direcionais, `Z` = XIS, `X` = CÍRCULO, `A` = QUADRADO, `S` = TRIÂNGULO,
   `Q` = L1, `W` = R1, `1` = L2, `2` = R2, `Enter` = START, `Backspace` = SELECT.
   Controle: use `IsGamepadButtonDown` com os botões equivalentes da Raylib.

**Verificação:** teste com `JanelaNula` cujo `Roteiro` devolve START (bit 3) para a porta 0: depois de
`InitPAD(0x80100000, 0x22, 0x80100100, 0x22)`, `StartPAD()`, `VSync(0)`: `U8(0x80100000) == 0`,
`U8(0x80100001) == 0x41`, `U16(0x80100002) == 0xFFF7`, `U8(0x80100100) == 0xFF`.

---

# 7E — CD-ROM

## T7.11 — Imagem do CD e tabela de trilhas

**Pré-requisitos:** T7.10.

**Passos:** `src/FF1.Psx/Cd/ImagemCd.cs`:
- abre `C#FF1/dados/DISC01.bin` (caminho recebido no construtor; o Boot passa o caminho);
- `byte[] LerSetor(int lba)` → 2048 bytes a partir do byte 24 do setor (`lba * 2352 + 24`);
- `byte[] LerSetorBruto(int lba)` → os 2352 bytes;
- tabela de trilhas a partir de `dados/DISC.cue` e dos tamanhos dos arquivos:
  trilha 1 = DISC01.bin, começa no LBA 0; trilha n (2..27) = `audio/TRACKnn.raw`, cujo arquivo começa
  no LBA = soma dos setores (tamanho/2352) de todos os arquivos anteriores; o **início da trilha**
  (INDEX 01) é 150 setores depois do início do arquivo.
- `static (int m, int s, int f) LbaParaMsf(int lba)` = `lba + 150` → m = /4500, s = (/75) % 60, f = % 75;
  e o inverso. Funções para BCD (`0x23` ↔ 23).

**Verificação:** testes: LBA 16 contém `CD001` nos bytes 1–5; a trilha 1 tem 98592 setores
(231888384 / 2352); a trilha 2 começa no LBA 98742; `LbaParaMsf(0)` = (0, 2, 0).

---

## T7.12 — Sistema de arquivos ISO9660

**Pré-requisitos:** T7.11.

**Passos:** `src/FF1.Psx/Cd/Iso9660.cs`: lê o PVD (setor 16), a raiz (registro no byte 156 do PVD) e as
pastas, montando um dicionário `"\CHAR\HAWK.WAD;1" → (lba, tamanho)` (chaves em maiúsculas, com `\` e
`;1`). O algoritmo é o mesmo do `ferramentas/extrair_disco.py` (função `listar_iso`): leia-o.

**Verificação:** teste: 217 arquivos; `\GAME.EXE;1` → lba 1085, tamanho 727040; compare 5 entradas
com `dados/MANIFESTO.tsv`.

---

## T7.13 — API do CD (HLE)

**Pré-requisitos:** T7.12.

Estruturas (na RAM):
- `CdlLOC` (4 bytes): minuto, segundo, setor, trilha — todos em **BCD**.
- `CdlFILE` (24 bytes): `CdlLOC pos` (+0), `uint size` (+4), `char name[16]` (+8).

Comandos (`CdControl(com, param, result)`), números do PsyQ:
| com | Nome | Efeito |
|---|---|---|
| 0x01 | CdlNop | só status |
| 0x02 | CdlSetloc | `param` → posição atual = LBA do CdlLOC |
| 0x03 | CdlPlay | toca CD-DA a partir de `param` (se ≠ 0) ou da posição atual (T7.14) |
| 0x06 | CdlReadN | começa leitura na posição atual (para `CdRead` / callbacks) |
| 0x08 | CdlStop | para a música |
| 0x09 | CdlPause | pausa a música |
| 0x0B / 0x0C | CdlMute / CdlDemute | mudo / som |
| 0x0E | CdlSetmode | `U8(param)` = modo (bit 0 CDDA, bit 1 AutoPause, bit 7 velocidade dupla) |
| 0x11 | CdlGetlocP | escreve em `result` 8 bytes: trilha, índice, mm, ss, ff (relativos à trilha), amm, ass, aff (absolutos) — BCD |
| 0x13 | CdlGetTN | `result`: primeira trilha (1), última (27), BCD |
| 0x14 | CdlGetTD | posição da trilha `U8(param)` (BCD) em `result` |
| 0x15 / 0x16 | CdlSeekL / CdlSeekP | nada (posição já setada) |
| 0x1B | CdlReadS | igual ao 0x06 |

Funções:
| Função | Comportamento |
|---|---|
| `CdInit()` | inicializa; retorna 1 |
| `CdControl(byte com, uint param, uint result)` | executa o comando; se `result != 0` escreve o status (`0x02` = motor ligado; `| 0x80` se tocando) no 1º byte; retorna 1 |
| `CdControlB(...)` | igual ao CdControl (já é síncrono) |
| `CdSync(int modo, uint result)` | retorna `2` (CdlComplete); escreve status em `result` se ≠ 0 |
| `CdRead(int setores, uint buffer, int modo)` | copia `setores × 2048` bytes (ou 2340 se `modo & 0x20`) a partir da posição atual para `buffer`; avança a posição; retorna 1 |
| `CdReadSync(int modo, uint result)` | retorna 0 (nada pendente) |
| `CdSearchFile(uint fp, uint nome)` | procura `LerTexto(nome)` (maiúsculas) na tabela ISO; se achar, preenche o `CdlFILE` (pos em BCD = LbaParaMsf, trilha 1; size; name) e retorna `fp`; senão retorna 0 e `Log.Aviso` |
| `CdGetToc(uint loc)` | igual ao `CdGetToc2` original: `loc[0]` = **fim do disco** (lead-out); `loc[n]` = início da trilha n (n = 1..27). Só minuto e segundo em BCD, 3º byte = 0, 4º byte não é escrito. Retorna 27 (ver `01_FATOS`, T7.13) |
| `CdMix(uint atv)` | 4 bytes de volume (esq→esq, esq→dir, dir→dir, dir→esq; 0x80 = 100%); guarde para o mixer |
| `CdSetDebug(int nivel)` | retorna o nível anterior (0) |

Registre `Log.Info` de todo `CdSearchFile` (nome e resultado) e de todo `CdControl` com comando de
música (0x03, 0x08, 0x09): isso ajuda muito na fase 8.

**Verificação:** testes: `CdSearchFile` de `\CHAR\HAWK.WAD;1` preenche tamanho 226700 e posição
igual a `LbaParaMsf(lba do MANIFESTO)`; `CdControl(0x02, loc)` + `CdRead(1, buf, 0)` copia o setor
certo (compare com `ImagemCd.LerSetor`).

---

## T7.14 — Música (CD-DA)

**Pré-requisitos:** T7.13.

**Passos:** `src/FF1.Psx/Cd/MusicaCd.cs`: estado tocando/pausado, LBA atual, fração de setor.
`LerAmostras(short[] destino, int quadros)`: se tocando, lê do `TRACKnn.raw` correto (2352 bytes por
setor = 588 quadros estéreo de 16 bits), aplica o volume do `CdMix`, avança. No fim da trilha: se o
modo tem AutoPause (bit 1) → pausa; senão continua na próxima trilha. Se parado, preenche zeros.
`CdlGetlocP` (T7.13) usa a posição desta classe.

**Verificação:** teste: tocar a trilha 2 e ler 588 quadros → os valores são iguais aos bytes do
`TRACK02.raw` a partir do byte `150 * 2352` (com volume 100%). O som de verdade é conferido no T7.31.

---

# 7F — GPU (gráficos)

Referência completa: https://psx-spx.consoledev.net/graphicsprocessingunitgpu/
O que está aqui é o necessário para o FF1.

## Formato das primitivas na RAM

Uma **lista de ordenação (OT)** é uma lista ligada. Cada pacote começa com uma palavra de cabeçalho:
`(tamanho << 24) | (endereço do próximo & 0xFFFFFF)`. Depois vêm `tamanho` palavras de comando GP0.
O fim é o endereço `0xFFFFFF`. `DrawOTag(p)`: enquanto `(p & 0xFFFFFF) != 0xFFFFFF`: lê o cabeçalho,
envia as `tamanho` palavras seguintes ao interpretador GP0, `p = 0x80000000 | (cabeçalho & 0xFFFFFF)`.
Pacotes com tamanho 0 são comuns (entradas vazias da OT): só pule.

## Comandos GP0 (o 1º byte da 1ª palavra é o comando)

| Comando | Palavras | Conteúdo |
|---|---|---|
| `0x00` | 1 | nada |
| `0x01` | 1 | limpar cache (nada) |
| `0x02` | 3 | preencher retângulo: cor, `y<<16|x`, `h<<16|w` (ignora área de desenho e offset; x arredondado para múltiplo de 16) |
| `0x20–0x23` | 4 | triângulo de cor única: cor, v0, v1, v2 |
| `0x24–0x27` | 7 | triângulo texturizado: cor, v0, uv0+clut, v1, uv1+tpage, v2, uv2 |
| `0x28–0x2B` | 5 | quadrilátero de cor única |
| `0x2C–0x2F` | 9 | quadrilátero texturizado: cor, v0, uv0+clut, v1, uv1+tpage, v2, uv2, v3, uv3 |
| `0x30–0x33` | 6 | triângulo degradê (Gouraud): c0, v0, c1, v1, c2, v2 |
| `0x34–0x37` | 9 | triângulo degradê texturizado: c0, v0, uv0+clut, c1, v1, uv1+tpage, c2, v2, uv2 |
| `0x38–0x3B` | 8 | quadrilátero degradê |
| `0x3C–0x3F` | 12 | quadrilátero degradê texturizado |
| `0x40–0x43` | 3 | linha: cor, v0, v1 |
| `0x48–0x4B` | variável | polilinha: cor, v0, v1, … até uma palavra com `(w & 0xF000F000) == 0x50005000` |
| `0x50–0x53` | 4 | linha degradê: c0, v0, c1, v1 |
| `0x58–0x5B` | variável | polilinha degradê |
| `0x60–0x63` | 3 | retângulo de cor única de tamanho livre: cor, xy, `h<<16|w` |
| `0x64–0x67` | 4 | retângulo texturizado (sprite): cor, xy, uv+clut, `h<<16|w` |
| `0x68–0x6B` / `0x70–0x73` / `0x78–0x7B` | 2 | retângulo cor única 1×1 / 8×8 / 16×16 |
| `0x6C–0x6F` / `0x74–0x77` / `0x7C–0x7F` | 3 | sprite 1×1 / 8×8 / 16×16 |
| `0x80` | 4 | copiar VRAM→VRAM: cmd, origem xy, destino xy, `h<<16|w` |
| `0xA0` | 3 + dados | CPU→VRAM: cmd, xy, `h<<16|w`, depois `(w*h+1)/2` palavras de pixels |
| `0xC0` | 3 | VRAM→CPU (o `StoreImage` faz isso direto; via GP0 pode ignorar com aviso) |
| `0xE1` | 1 | modo de desenho / texpage (abaixo) |
| `0xE2` | 1 | janela de textura: máscara X (bits 0–4), máscara Y (5–9), deslocamento X (10–14), deslocamento Y (15–19), em unidades de 8 pixels |
| `0xE3` | 1 | canto superior esquerdo da área de desenho: x = bits 0–9, y = bits 10–19 |
| `0xE4` | 1 | canto inferior direito (inclusivo) |
| `0xE5` | 1 | deslocamento (offset) de desenho: x = bits 0–10 com sinal (11 bits), y = bits 11–21 com sinal |
| `0xE6` | 1 | bit 0: gravar bit de máscara; bit 1: não desenhar sobre pixel com bit de máscara |

Bits do comando de polígono/retângulo: `0x02` = semitransparente; `0x01` (só texturizados) = textura
"crua" (sem multiplicar pela cor).

Campos:
- **cor**: `0xBBGGRR` (8 bits cada).
- **vértice**: x = bits 0–10 com sinal, y = bits 16–26 com sinal. Some o offset de desenho.
- **uv+clut**: u = bits 0–7, v = 8–15; clut = bits 16–31 → x da paleta = `(clut & 0x3F) * 16`, y = `(clut >> 6) & 0x1FF`.
- **uv+tpage**: tpage = bits 16–31, mesmo formato dos bits 0–8 do `0xE1`; polígonos texturizados
  **atualizam** o texpage atual com ele.
- **texpage (0xE1)**: x base = `(bits 0–3) * 64`; y base = `(bit 4) * 256`; semitransparência = bits 5–6;
  profundidade de cor = bits 7–8 (0 = 4 bits, 1 = 8 bits, 2 = 15 bits); bit 9 dither; bit 10 desenhar
  na área exibida; bit 11 desligar textura.

## Regras de desenho

- **Recorte**: só desenhe pixels dentro da área de desenho (`E3`/`E4`, inclusivo).
- **Leitura da textura** em (u, v) já com a janela aplicada:
  `u = (u & ~(mascaraX*8)) | ((desvioX & mascaraX)*8)` (idem v).
  - 4 bits: `p = VRAM[baseX + u/4, baseY + v]`; índice = `(p >> ((u & 3) * 4)) & 0xF`; cor = `VRAM[clutX + índice, clutY]`;
  - 8 bits: `p = VRAM[baseX + u/2, baseY + v]`; índice = `(p >> ((u & 1) * 8)) & 0xFF`; cor = `VRAM[clutX + índice, clutY]`;
  - 15 bits: cor = `VRAM[baseX + u, baseY + v]`.
  - Cor de textura `0x0000` = **transparente** (não desenha o pixel).
- **Modulação** (se não for "crua"): para cada canal de 5 bits, `c = min(31, (texel_c * cor_8bits) >> 7)`.
- **Sem textura**: converta a cor de 8 para 5 bits (`>> 3`).
- **Semitransparência** (se o bit 0x02 do comando estiver ligado; em texturizados, só se o bit 15 do texel
  for 1). B = pixel que já está na VRAM, F = novo; por canal, preso em 0..31:
  modo 0: `B/2 + F/2`; modo 1: `B + F`; modo 2: `B - F`; modo 3: `B + F/4`.
- **Máscara**: se `E6` bit 1 e o pixel de destino tem bit 15 = 1 → não desenha; se `E6` bit 0 → o
  pixel gravado recebe bit 15 = 1.
- **Triângulos**: preencha os pixels cujo centro está dentro do triângulo (regra "topo-esquerda":
  pixels exatamente na borda direita/inferior não são desenhados). Interpole cor (Gouraud) e uv
  linearmente (sem correção de perspectiva — o PS1 não tem). Quadriláteros = triângulos (v0,v1,v2) e (v1,v2,v3).
  Polígonos com largura > 1023 ou altura > 511 não são desenhados.
- **Retângulos**: sem rotação; uv avança 1 por pixel.
- Ignore dithering nesta fase.

## T7.15 — VRAM, estado e leitor de OT

**Pré-requisitos:** T7.14.

**Passos:** `src/FF1.Psx/Gpu/Gpu.cs` (`public static class Gpu`; se você criou um `Gpu` vazio no T7.7,
mova-o para cá e complete — não deixe duas classes `Gpu`): `ushort[] Vram = new ushort[1024*512]`
(índice `y * 1024 + x`, com x `& 1023` e y `& 511`), todo o estado (texpage, janela, área, offset,
máscara, área de exibição, 24 bits, exibição ligada), `ExecutarGp0(uint[] palavras)` e
`ExecutarLista(uint enderecoOt)` que percorre a OT como descrito. Comandos ainda não implementados:
`Log.AvisoUmaVez` com o número do comando. Implemente já: `0x00`, `0x01`, `0x02`, `0xE1`–`0xE6`.

**Verificação:** teste: um pacote na RAM com `0x02` (cor `0x0000FF`, xy (16,0), wh (16,2)) via
`ExecutarLista` → `Vram[0*1024+16] == 0x001F` e `Vram[1*1024+31] == 0x001F`, `Vram[2*1024+16] == 0`.

## T7.16 — Retângulos e sprites

**Pré-requisitos:** T7.15.

**Passos:** comandos `0x60–0x7F` (cor única e texturizados, incluindo leitura de textura 4/8/15 bits,
CLUT, janela, transparência do 0x0000, modulação).

**Verificação (testes):**
- retângulo `0x60`, cor `0xFF0000` (azul), em (10,10) 4×4 com offset 0 e área total → pixels = `0x7C00`;
- sprite 15 bits: escreva na VRAM em (512,0) os pixels 1,2,3,4; texpage base (512,0) 15 bits; sprite
  `0x65` (cru) em (0,0) 4×1 uv (0,0) → VRAM(0..3,0) = 1,2,3,4;
- sprite 4 bits: CLUT em (0,500) com cores `0x1111..`; textura 4 bits em (640,0) com a palavra `0x3210`;
  sprite cru 4×1 → cores CLUT[0], CLUT[1], CLUT[2], CLUT[3].

## T7.17 — Triângulos e quadriláteros de cor única e degradê

**Pré-requisitos:** T7.16.

**Passos:** `0x20–0x23`, `0x28–0x2B`, `0x30–0x33`, `0x38–0x3B`.

**Verificação:** triângulo `0x20` vermelho com vértices (0,0), (8,0), (0,8): o pixel (1,1) é pintado;
(7,7) não; quantidade de pixels pintados entre 28 e 36. Quadrilátero 0x28 (0,0),(4,0),(0,4),(4,4) →
exatamente 16 pixels pintados. Degradê: triângulo grande com c0 preto e c1/c2 brancos → o pixel perto de
v0 é mais escuro que o pixel perto de v1.

## T7.18 — Polígonos texturizados

**Pré-requisitos:** T7.17.

**Passos:** `0x24–0x27`, `0x2C–0x2F`, `0x34–0x37`, `0x3C–0x3F` (texpage do uv1 atualiza o estado).

**Verificação:** quadrilátero texturizado cru 15 bits cobrindo 4×4 em (0,0) com uv (0,0)…(4,4) sobre uma
textura 4×4 conhecida → a VRAM de destino é igual à textura.

## T7.19 — Semitransparência e máscara

**Pré-requisitos:** T7.18.

**Verificação:** fundo `0x7FFF` (branco) e retângulo semitransparente `0x62` preto modo 0 → resultado
`0x3DEF` (15/31 em cada canal); modo 1 com fundo `0x0421` e cor `0x080808` (5 bits = 1) → `0x0842`;
com `E6 = 2` e destino com bit 15, nada muda.

## T7.20 — Linhas

**Pré-requisitos:** T7.19.

**Passos:** `0x40–0x5B`, incluindo polilinhas. Algoritmo de Bresenham; inclua os dois extremos.

**Verificação:** linha (0,0)–(3,3) pinta (0,0),(1,1),(2,2),(3,3).

## T7.21 — Transferências de imagem (HLE)

**Pré-requisitos:** T7.20.

`RECT` na RAM: `short x, y, w, h` (8 bytes).
| Função | Efeito | Retorno |
|---|---|---|
| `LoadImage(uint rect, uint dados)` | copia `w*h` meias-palavras da RAM para a VRAM | 0 |
| `StoreImage(uint rect, uint dados)` | VRAM → RAM | 0 |
| `MoveImage(uint rect, int x, int y)` | VRAM → VRAM | 0 |
| `ClearImage(uint rect, byte r, byte g, byte b)` | preenche | 0 |
Também `0x80` e `0xA0` no GP0. Endereços no `.hle`.

**Verificação:** `LoadImage` de 4×2 pixels e `StoreImage` do mesmo retângulo para outro lugar da RAM
devolvem os mesmos bytes.

## T7.22 — Ambientes, sincronização e exibição (HLE)

**Pré-requisitos:** T7.21.

Estruturas PsyQ (confira lendo `referencia/GAME/8006E310_SetDefDrawEnv.c` e `8006E3E0_SetDefDispEnv.c`,
que preenchem exatamente estes campos; se a ordem não bater, **o C vence** e você anota no Diário):

```
DRAWENV (0x5C bytes):              DISPENV (0x14 bytes):
 +0x00 RECT clip (x,y,w,h)           +0x00 RECT disp (x,y,w,h)  área da VRAM exibida
 +0x08 short ofs[2]                  +0x08 RECT screen          (ignorar)
 +0x0C RECT tw (janela de textura)   +0x10 byte isinter
 +0x14 ushort tpage                  +0x11 byte isrgb24
 +0x16 byte dtd (dither)
 +0x17 byte dfe
 +0x18 byte isbg (limpar ao aplicar)
 +0x19 byte r0, g0, b0 (cor de fundo)
```

| Função | Efeito | Retorno |
|---|---|---|
| `PutDrawEnv(uint env)` | aplica: área = clip (x1=x, y1=y, x2=x+w-1, y2=y+h-1); offset = ofs; texpage = tpage; janela = tw (em pixels → /8); se `isbg`: preenche o clip com (r0,g0,b0) | `env` |
| `PutDispEnv(uint env)` | área exibida = disp; 24 bits = isrgb24 | `env` |
| `DrawOTag(uint ot)` | `Gpu.ExecutarLista(ot)`; depois chama o callback de DrawSync, se houver | nada |
| `DrawOTagEnv(uint ot, uint env)` | `PutDrawEnv(env)` + `DrawOTag(ot)` | nada |
| `DrawPrim(uint p)` | executa um único pacote (`tamanho` = `U8(p+3)`) | nada |
| `DrawSync(int modo)` | 0 (tudo já foi desenhado) | 0 |
| `DrawSyncCallback(uint f)` | guarda; retorna o anterior | anterior |
| `ResetGraph(int modo)` | modo 0: zera estado e VRAM; 1/3: só estado | 0 |
| `SetGraphDebug(int n)` | retorna o anterior | anterior |
| `SetDispMask(int ligado)` | exibição ligada/desligada | nada |

`Gpu.Apresentar()` (chamado no VBlank): `Plataforma.Janela.ApresentarQuadro(Vram, dispX, dispY, dispW, dispH, rgb24, exibicaoLigada)`.
Conversão para RGBA na `JanelaRaylib`: 15 bits → `r = (p & 31) << 3`, `g = ((p >> 5) & 31) << 3`,
`b = ((p >> 10) & 31) << 3`, alfa 255. 24 bits: os bytes da área são lidos em sequência (3 bytes por
pixel: R, G, B), a largura em bytes é `dispW * 3`.

**Verificação:** teste: `PutDrawEnv` com `isbg = 1` e cor (255,0,0) num clip 8×8 → VRAM vermelha nessa área.

## T7.23 — Conferência visual com primitivas reais

**Pré-requisitos:** T7.22.

**Passos:** acrescente ao App o modo `--teste-gpu`: monta na RAM uma OT com um quadrilátero degradê, um
sprite e uma linha, chama `PutDrawEnv`/`PutDispEnv`/`DrawOTag` e apresenta na janela.

**Verificação:** peça ao usuário para olhar e confirmar; anote no Diário.

## T7.24 — Funções de primitivas (PORTAR)

**Pré-requisitos:** T7.22 e leitura do documento 03.

**Passos:** porte do C de referência, em `src/FF1.Psx/Portadas/`, na ordem (as chamadas de cada uma
vêm antes dela):
`GetGraphType (0x8006F09C)`, `GetVideoMode (0x8007675C)`, `get_mode (0x80070344)`, `get_tw (0x80070580)`,
`GetClut (0x8006E4E4)`, `SetDefDrawEnv (0x8006E310)`, `SetDefDispEnv (0x8006E3E0)`, `GetTPage (0x8006E41C)`,
`SetDrawMode (0x80070048)`, `SetSemiTrans (0x8006E6F8)`, `SetShadeTex (0x8006E720)`, `SetPolyF3 (0x8006E748)`,
`SetPolyF4 (0x8006E798)`, `SetPolyG4 (0x8006E7C0)`, `SetPolyGT4 (0x8006E7D4)`, `SetSprt (0x8006E810)`,
`SetBlockFill (0x8006E91C)`, `LoadClut (0x8006E240)`, `LoadClut2 (0x8006E2A8)`.
Rode `python -I "C#FF1\ferramentas\fila.py" conferir` não funciona para bibliotecas (não estão na fila):
faça a lista de conferência do documento 03 (seção 13) manualmente.

**Verificação:** para cada uma, um teste que roda a versão MIPS (`Despacho.Desligar` + `Mips.Chamar`)
e a C# a partir da mesma RAM e compara RAM e retorno (mesmo método do T6.7, item 4).
Faça um método auxiliar de teste `CompararComOriginal(uint endereco, params uint[] args)` e reutilize.

## T7.25 — GTE: InitGeom (HLE) e funções de geometria (PORTAR)

**Pré-requisitos:** T7.24.

**Passos:**
- `InitGeom()` (HLE, `0x8007236C`): `Gte.Reiniciar()` e depois os mesmos valores do C original:
  (índices da API = controle + 32, ver FASE_5 T5.1) controle 29 (ZSF3) = `0x155`, 30 (ZSF4) = `0x100`, 26 (H) = `1000`, 27 (DQA) = `0xFFFFEF9E`,
  28 (DQB) = `0x01400000`, 24 (OFX) = 0, 25 (OFY) = 0.
- PORTAR: `SetGeomOffset (0x80072694)`, `SetGeomScreen (0x800726B4)`, `RotTrans (0x800726C4)`,
  `FUN_800724f0 (0x800724F0)`, `VectorNormalS (0x80072480)`.

**Verificação:** `CompararComOriginal` para as 5 portadas (para RotTrans/VectorNormalS prepare vetores e
matriz na RAM antes).

---

# 7G — Memory Card

## T7.26 — Arquivos do cartão (HLE)

**Pré-requisitos:** T7.25.

O jogo usa as funções de arquivo da BIOS com o dispositivo `bu00:` (porta 1) / `bu10:` (porta 2).
Guarde cada "arquivo do cartão" como um arquivo comum em `saves/bu00/<nome>` (pasta ao lado do
executável).

| Função | Comportamento |
|---|---|
| `open(uint nome, int modo)` | `modo & 0x200` = criar (blocos = `modo >> 16`, cada bloco 8192 bytes: crie o arquivo com esse tamanho, zerado); `&1` leitura, `&2` escrita. Retorna um descritor ≥ 0 ou -1 se não existe. Depois **dispare** `DispararEvento(0xF4000001, 0x0004)` (fim de operação). |
| `read(int fd, uint buf, int n)` | lê n bytes da posição atual do descritor para a RAM; retorna n; dispara o evento |
| `write(int fd, uint buf, int n)` | grava; retorna n; dispara o evento |
| `close(int fd)` | fecha; retorna fd |
| `erase(uint nome)` | apaga; retorna 1 se apagou, 0 se não existia |
| `format(uint dispositivo)` | apaga todos os arquivos da pasta; retorna 1 |
| `firstfile2(uint padrao, uint dir)` / `nextfile(uint dir)` | lista os arquivos: preenche `DIRENTRY` (`char name[20]` +0, `int attr` +0x14 = 0x50, `int size` +0x18, `uint next` +0x1C = 0, `int head` +0x20 = 0, `char system[4]` +0x24); retorna `dir` ou 0 quando acabou |

Os nomes chegam como `"bu00:BESLES-...."` — separe o dispositivo do nome. Registre tudo com `Log.Info`.

**Verificação:** testes: `open` com criação de 1 bloco, `write` de 128 bytes, `close`, `open` leitura,
`read` → mesmos bytes; `firstfile2("bu00:*")` lista o arquivo com size 8192.

## T7.27 — Funções do cartão (HLE)

**Pré-requisitos:** T7.26.

| Função | Comportamento |
|---|---|
| `InitCARD(int x)`, `StartCARD()`, `StopCARD()`, `_bu_init()` | nada; retornam 1 |
| `_card_info(int canal)` | dispara `DispararEvento(0xF4000001, 0x0004)` (cartão presente e pronto); retorna 1 |
| `_card_load(int canal)` | dispara o mesmo evento; retorna 1 |
| `_card_clear(int canal)` | idem |

Canal `0x00` = porta 1, `0x10` = porta 2. Para a porta 2, dispare `0x8000` (erro / sem cartão) em vez de `0x0004`.
**Leia o C das funções do jogo que chamam essas** (procure `_card_info` em `referencia/GAME/*.c`) para
confirmar quais eventos ele espera; se esperar outro, ajuste e anote no Diário.

**Verificação:** teste: abrir os 4 eventos de cartão (classe `0xF4000001`, specs `0x0004`, `0x8000`,
`0x0100`, `0x2000`), `_card_info(0)` → `TestEvent` do `0x0004` = 1, os outros = 0.

---

# 7H — Som (SPU) por hardware

Aqui **não** reimplementamos as funções `Spu*`: o código original delas roda no interpretador e
escreve nos registradores do SPU; nós emulamos os registradores.
Referência: https://psx-spx.consoledev.net/soundprocessingunitspu/

## Registradores (16 bits cada)

| Endereço | Nome | Uso |
|---|---|---|
| `0x1F801C00 + v*0x10 + 0x0` | VolL da voz v (0–23) | se bit 15 = 0: volume = `(valor & 0x7FFF) * 2` com sinal de 15 bits; se bit 15 = 1 (varredura): use o último volume |
| `+0x2` | VolR | idem |
| `+0x4` | Pitch | passo de amostra; `0x1000` = 44100 Hz; máximo `0x4000` |
| `+0x6` | Início | endereço na RAM do SPU / 8 |
| `+0x8` | ADSR1 | ver ADSR |
| `+0xA` | ADSR2 | |
| `+0xC` | volume ADSR atual | leitura |
| `+0xE` | Repetição | endereço de loop / 8 |
| `0x1F801D80/82` | volume principal E/D | |
| `0x1F801D84/86` | volume do reverb | guardar |
| `0x1F801D88/8A` | KON (key on), vozes 0–15 / 16–23 | escrita: inicia as vozes marcadas |
| `0x1F801D8C/8E` | KOFF | escrita: solta (release) as vozes |
| `0x1F801D90/92` | PMON | guardar (modulação; ignorar) |
| `0x1F801D94/96` | NON (ruído) | guardar (ignorar com aviso) |
| `0x1F801D98/9A` | EON (reverb) | guardar |
| `0x1F801D9C/9E` | ENDX | leitura: bit v = voz v chegou a um fim de bloco com "loop end" |
| `0x1F801DA2` | início da área de reverb | guardar |
| `0x1F801DA6` | endereço de transferência / 8 | escrita: posição atual de transferência = valor × 8 |
| `0x1F801DA8` | FIFO de dados | escrita: grava 16 bits na RAM do SPU na posição atual e avança 2 |
| `0x1F801DAA` | SPUCNT | guardar; bits 5–4 = modo de transferência |
| `0x1F801DAC` | controle de transferência | guardar (normalmente 4) |
| `0x1F801DAE` | SPUSTAT | leitura: bits 0–5 = bits 0–5 do SPUCNT; bit 10 (ocupado) = 0 |
| `0x1F801DB0/B2` | volume do CD E/D | usar na mistura do CD-DA |
| `0x1F801DB8/BA` | volume principal atual | leitura: devolva o volume principal |
| `0x1F801DC0–0x1F801DFF` | configuração do reverb | guardar |
| `0x1F801E00–0x1F801E5F` | volumes atuais das vozes | leitura: devolva o volume da voz |
| outros | | guardar e devolver |

DMA do SPU (canal 4): `0x1F8010C0` endereço na RAM, `0x1F8010C4` tamanho (`blocos << 16 | palavras_por_bloco`),
`0x1F8010C8` controle. Ao escrever o controle com o bit 24 ligado: se o bit 0 = 1 (da RAM para o SPU),
copie `palavras_por_bloco × blocos × 4` bytes da RAM para a RAM do SPU na posição de transferência,
avance a posição, e **desligue o bit 24** (a transferência terminou na hora). Se o bit 0 = 0 (SPU → RAM),
faça o inverso.

## ADPCM

A amostra fica em blocos de 16 bytes: byte 0 = `deslocamento` (bits 0–3) e `filtro` (bits 4–6); byte 1 =
bandeiras (bit 0 fim de loop, bit 1 repetir, bit 2 início de loop); bytes 2–15 = 28 nibbles (o nibble
baixo de cada byte primeiro). Para cada nibble `n`:
```
s = ((short)(n << 12)) >> deslocamento        (n com sinal de 4 bits)
s = s + (antigo * F0[filtro] + maisAntigo * F1[filtro] + 32) / 64
s = limitar(s, -32768, 32767) ; maisAntigo = antigo ; antigo = s
F0 = { 0, 60, 115, 98, 122 }    F1 = { 0, 0, -52, -55, -60 }
```
(Filtro > 4: use 4. A divisão por 64 é deslocamento aritmético `>> 6` depois de somar 32.)
Bandeiras: início de loop → endereço de repetição = este bloco. No fim do bloco com "fim de loop":
liga o bit da voz no ENDX; se "repetir" → continua no endereço de repetição; senão → a voz para
(volume do envelope = 0).

## ADSR (envelope)

ADSR1: bit 15 ataque exponencial; bits 14–10 deslocamento do ataque; bits 9–8 passo do ataque;
bits 7–4 deslocamento do decaimento; bits 3–0 nível de sustentação (`(N+1) * 0x800`).
ADSR2: bit 15 sustentação exponencial; bit 14 sustentação decrescente; bits 12–8 deslocamento da
sustentação; bits 7–6 passo da sustentação; bit 5 liberação exponencial; bits 4–0 deslocamento da liberação.

Cada fase anda com (`deslocamento`, `passo`, `crescente?`, `exponencial?`):
```
ciclos = 1 << max(0, deslocamento - 11)
passo  = crescente ? (7 - passo) : (-8 + passo)          (ataque: passo do ADSR1; decaimento e liberação: passo = 0 → -8)
passo  = passo << max(0, 11 - deslocamento)
se exponencial e crescente e nivel > 0x6000: ciclos *= 4
se exponencial e decrescente: passo = passo * nivel >> 15
a cada 'ciclos' amostras: nivel = limitar(nivel + passo, 0, 0x7FFF)
```
Fases: KON → ataque (nível 0 → 0x7FFF) → decaimento (até `nível ≤ sustentação`) → sustentação
(até KOFF) → liberação (até 0).

## T7.28 — Registradores e DMA do SPU

**Pré-requisitos:** T7.27.

**Passos:** `src/FF1.Psx/Hardware/Spu.cs` (RAM do SPU de 512 KB = `byte[0x80000]`, registradores,
leitura/escrita conforme a tabela) e `Dma4.cs`; ligue no `Roteador` (T7.2).

**Verificação:** testes: escrever `0x1F801DA6 = 0x200` e 4 vezes `0x1F801DA8` → os 8 bytes aparecem na
RAM do SPU em `0x1000`; DMA: 16 bytes na RAM, endereço de transferência 0x2000, `0x1F8010C4 = 0x00010004`,
`0x1F8010C8 = 0x01000201` → copiados e o bit 24 de `0x1F8010C8` lido = 0; SPUSTAT espelha SPUCNT.

## T7.29 — Vozes: ADPCM e pitch

**Pré-requisitos:** T7.28.

**Passos:** `src/FF1.Psx/Spu/Voz.cs`: estado da voz (endereço atual, posição dentro do bloco, contador
de pitch, `antigo`/`maisAntigo`, amostras decodificadas do bloco). `short ProximaAmostra()` avança
`pitch / 4096` amostras por chamada (acumulador de 12 bits de fração); sem interpolação (pode ficar
para a fase 10).

**Verificação:** teste: um bloco ADPCM com filtro 0, deslocamento 12 e nibbles 1,2,3… gera as amostras
1,2,3… (pois `(n<<12)>>12 = n`); um bloco com bandeira "fim de loop" sem "repetir" liga o ENDX da voz.

## T7.30 — Envelope ADSR e KON/KOFF

**Pré-requisitos:** T7.29.

**Verificação:** teste: ADSR1 com ataque linear deslocamento 0 passo 0 (`0x00FF` → confira os bits) leva
o nível a 0x7FFF em poucas amostras; KOFF com liberação deslocamento 0 leva a 0.

## T7.31 — Mistura e saída de áudio

**Pré-requisitos:** T7.30, T7.14.

**Passos:** `src/FF1.Psx/Audio.cs` com `ProduzirQuadro()` (chamado no VBlank, T7.7): gera 735 quadros
estéreo (44100/60): para cada amostra, soma de todas as vozes (`amostra * nivelADSR >> 15`, depois
`* volume >> 15` por lado) + CD-DA (`MusicaCd.LerAmostras` × volume do CD), × volume principal >> 15,
limitado a 16 bits; envia por `Plataforma.Janela.EnviarAudio`. Na `JanelaRaylib`, use
`LoadAudioStream(44100, 16, 2)` + `PlayAudioStream` e mande as amostras quando
`IsAudioStreamProcessed`, guardando o excesso num buffer circular.

**Verificação:** acrescente o modo `--teste-som` ao App: toca a trilha 2 do CD por 10 segundos.
O usuário confirma que ouve música. Anote no Diário.

## T7.32 — Conferir o SPU com a biblioteca original

**Pré-requisitos:** T7.31.

**Passos:** teste que carrega o GAME.EXE, instala o Roteador e roda pelo interpretador
`Mips.Chamar(0x8007676C)` (SpuInit). Não pode lançar exceção nem travar (limite: 5 segundos), e o log
não pode ter "Leitura de hardware não tratada" para endereços do SPU.

**Verificação:** teste aprovado. Se travar num laço esperando um bit, descubra qual registrador o
`.c` de referência está lendo e corrija a emulação dele.

---

# 7I — Ponto flutuante e conferência final

## T7.33 — Funções de float (HLE)

**Pré-requisitos:** T7.32.

O compilador do jogo transforma contas com `float` em chamadas. Os floats chegam como `uint` com os
bits IEEE 754 de 32 bits:
| Função | C# |
|---|---|
| `__addsf3(uint a, uint b)` | `BitConverter.SingleToUInt32Bits(F(a) + F(b))` |
| `__divsf3(uint a, uint b)` | divisão |
| `__fixsfsi(uint a)` | `(int)F(a)` (trunca) |
| `__floatsisf(int a)` | `BitConverter.SingleToUInt32Bits((float)a)` |
onde `F(x) = BitConverter.UInt32BitsToSingle(x)`.

**Verificação:** testes: 1,5 + 2,25 = 3,75; 7 / 2 = 3,5; fix(-3,7) = -3; float(5) = `0x40A00000`.

## T7.34 — Pontes para as funções Spu*

**Objetivo:** o código do jogo portado na fase 9 chama `SpuSetKey(...)` etc. pelo nome, então esses
métodos precisam existir em C#. Como o SPU roda pelo código original (7H), cada método C# apenas
**chama a função original** pelo interpretador.

**Pré-requisitos:** T7.33.

**Passos:** crie `src/FF1.Psx/PsyQ.SpuPontes.cs`. Para cada uma das 15 funções `Spu*` da tabela do
começo desta fase: leia a assinatura no `.c` de referência e escreva um método **sem** `[Ps1]`
(senão o interpretador entraria em laço infinito chamando a si mesmo):
```csharp
// Ponte: chama a SpuSetKey ORIGINAL (MIPS). Substituída por versão portada na fase 10.
public static void SpuSetKey(int ligar, uint vozes) => Despacho.Chamar(0x80078AD0, (uint)ligar, vozes);
```
Retornos: `return (int)Despacho.Chamar(...)` quando a função retorna valor.

**Verificação:** `dotnet build` com 0 erros; um teste que chama `PsyQ.SpuInit()` com o GAME.EXE
carregado e o interpretador instalado não lança exceção.

---

## T7.35 — Todas as 108 funções existem

**Pré-requisitos:** T7.34.

**Passos:** teste `TodasAsFuncoesPsyQExistem` que lê `FILA_DE_FUNCOES.tsv` (coluna `chama_biblioteca`),
junta todos os nomes, e verifica por reflexão que `typeof(FF1.Psx.PsyQ)` tem um método `public static`
com cada nome — **exceto** `setjmp` e `longjmp` (tratados na fase 9, função `main`).

**Verificação:** teste aprovado.

**Pronto quando:** a fase 7 inteira está `[x]`.
