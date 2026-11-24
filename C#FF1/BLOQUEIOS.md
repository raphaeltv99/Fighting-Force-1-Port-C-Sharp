# Bloqueios

Problemas que precisam de ajuda humana (ou de uma IA mais forte). Formato:

```
## AAAA-MM-DD — Tn.n — título curto
- O que eu estava fazendo:
- O que tentei (cada tentativa):
- Mensagem de erro exata / saída:
- Arquivos envolvidos:
```

`fila.py bloquear` também acrescenta linhas no fim deste arquivo.

---

## 2026-11-14 — T5.2 — Gte.cs base incompleta
- O que eu estava fazendo: implementar a divisão, os limitadores e o FLAG do GTE e executar a verificação de T5.2.
- O que tentei (cada tentativa):
  - `dotnet test "C#FF1\src\FF1.Tests\FF1.Tests.csproj" --no-restore` antes das alterações: compilação impedida por declarações duplicadas de `Unr`, `DividirRTPT` e limitadores em `Gte.cs`.
  - Consolidei a tabela e a implementação T5.2, acrescentei testes de UNR/divisão/limitadores e rodei o mesmo comando novamente.
- Mensagem de erro exata / saída:
  - A compilação agora aponta chamadas sem implementação no arquivo `Gte.cs`, apesar de T5.1 estar marcada como concluída:
```
Gte.cs(138,14): error CS0103: O nome "CombineVxy0" não existe no contexto atual
Gte.cs(179,21): error CS0103: O nome "WriteVxy0Low" não existe no contexto atual
Gte.cs(181,21): error CS0103: O nome "WriteVxy1Low" não existe no contexto atual
Gte.cs(182,21): error CS0103: O nome "WriteVxy1High" não existe no contexto atual
Gte.cs(183,21): error CS0103: O nome "WriteVxy2Low" não existe no contexto atual
Gte.cs(184,21): error CS0103: O nome "WriteVxy2High" não existe no contexto atual
Gte.cs(191,22): error CS0103: O nome "WriteSxy0Low" não existe no contexto atual
Gte.cs(192,22): error CS0103: O nome "WriteSxy0High" não existe no contexto atual
Gte.cs(193,22): error CS0103: O nome "WriteSxy1Low" não existe no contexto atual
Gte.cs(194,22): error CS0103: O nome "WriteSxy1High" não existe no contexto atual
Gte.cs(199,32): error CS1503: Argumento 1: não é possível converter de "uint" para "int"
Gte.cs(200,32): error CS1503: Argumento 1: não é possível converter de "uint" para "int"
Gte.cs(201,32): error CS1503: Argumento 1: não é possível converter de "uint" para "int"
Gte.cs(207,32): error CS1503: Argumento 1: não é possível converter de "uint" para "int"
Gte.cs(235,15): error CS0103: O nome "CombineLr2" não existe no contexto atual
Gte.cs(236,15): error CS0103: O nome "CombineLr3" não existe no contexto atual
Gte.cs(259,21): error CS0103: O nome "WriteRt11" não existe no contexto atual
Gte.cs(259,60): error CS0103: O nome "WriteRt12" não existe no contexto atual
Gte.cs(260,21): error CS0103: O nome "WriteTrX" não existe no contexto atual
Gte.cs(260,54): error CS0103: O nome "WriteTrY" não existe no contexto atual
Gte.cs(261,21): error CS0103: O nome "WriteTrZ" não existe no contexto atual
Gte.cs(262,21): error CS0103: O nome "WriteL11" não existe no contexto atual
Gte.cs(262,52): error CS0103: O nome "WriteL12" não existe no contexto atual
Gte.cs(263,21): error CS0103: O nome "WriteL21" não existe no contexto atual
Gte.cs(263,60): error CS0103: O nome "WriteL22" não existe no contexto atual
Gte.cs(264,21): error CS0103: O nome "WriteL31" não existe no contexto atual
Gte.cs(264,60): error CS0103: O nome "WriteL32" não existe no contexto atual
Gte.cs(265,21): error CS0103: O nome "WriteL33" não existe no contexto atual
Gte.cs(266,21): error CS0103: O nome "WriteRbk" não existe no contexto atual
Gte.cs(266,43): error CS0103: O nome "WriteGbk" não existe no contexto atual
Gte.cs(267,21): error CS0103: O nome "WriteBbk" não existe no contexto atual
Gte.cs(268,21): error CS0103: O nome "WriteLr11" não existe no contexto atual
Gte.cs(268,53): error CS0103: O nome "WriteLr12" não existe no contexto atual
Gte.cs(269,22): error CS0103: O nome "WriteLr21" não existe no contexto atual
Gte.cs(269,62): error CS0103: O nome "WriteLr22" não existe no contexto atual
Gte.cs(270,22): error CS0103: O nome "WriteLr31" não existe no contexto atual
Gte.cs(270,62): error CS0103: O nome "WriteLr32" não existe no contexto atual
Gte.cs(271,22): error CS0103: O nome "WriteLr33" não existe no contexto atual
Gte.cs(275,51): error CS0103: O nome "WriteOfyHi" não existe no contexto atual
Gte.cs(276,22): error CS0103: O nome "WriteOfyLo" não existe no contexto atual
```
- Arquivos envolvidos: `src/FF1.Runtime/Gte.cs`, `src/FF1.Tests/GteTests.cs`.
- Situação: resolvido em 2026-11-14; os acessores foram implementados e o build/teste passaram.

## 2026-11-14 — T6.5 — Índices dos registradores de controle COP2
- O que eu estava fazendo: iniciar a implementação de COP0, COP2 e chamadas BIOS no interpretador MIPS.
- O que tentei (cada tentativa):
  - Comparei o mapeamento de CFC2/CTC2 da seção 6 de `FASE_6_INTERPRETADOR.md` com a API existente do GTE antes de implementar.
- Mensagem de erro exata / saída:
  - A fase prescreve `Gte.LerControle(rd)` e `Gte.EscreverControle(rd, R[rt])` para CFC2/CTC2.
  - Em `Mips.cs`, `rd` é extraído como `(w >> 11) & 31`, portanto seu intervalo é 0–31.
  - Em `Gte.cs`, `LerControle(int n)` e `EscreverControle(int n, uint v)` documentam e decodificam índices 32–63 (`switch (n - 32)`); valores 0–31 terminam em `ArgumentOutOfRangeException`.
  - Aplicar literalmente a instrução da fase faz CFC2/CTC2 falharem para todos os registradores COP2 de controle. A documentação não esclarece se a instrução pretendida é passar `rd + 32` ou alterar a API.
- Arquivos envolvidos: `docs/fases/FASE_6_INTERPRETADOR.md`, `src/FF1.Runtime/Mips.cs`, `src/FF1.Runtime/Gte.cs`.
- Situação: resolvido em 2026-11-14. CFC2/CTC2 convertem `rd` (0–31) para o índice de controle esperado pela API (32–63) com `rd + 32`; teste dedicado passou. T6.5 completa: `dotnet build` sem avisos/erros e 50 testes aprovados.

## 2026-11-14 — T7.3 — Divergência nas assinaturas de memset
- O que eu estava fazendo: conferir as referências para iniciar `PsyQ.Libc.cs`.
- O que tentei (cada tentativa):
  - Abri os C do Ghidra para as funções de memória e texto listadas na T7.3.
- Mensagem de erro exata / saída:
  - `docs/fases/FASE_7_PLATAFORMA.md` especifica `memset_80071B4C` com a mesma assinatura e retorno `dst` da primeira função.
  - `referencia/GAME/80071B4C_memset.c` declara `void memset(undefined1 *param_1, undefined1 param_2, int param_3)`.
  - `referencia/GAME/8006D31C_memset.c` declara retorno `undefined1 *` e retorna `0` se `param_1 == 0`, enquanto a tabela da fase diz que retorna `dst`.
  - A tabela também atribui retorno `dst` a `memcpy_80075320`, enquanto `referencia/GAME/80075320_memcpy.c` declara `void memcpy(...)`.
  - `referencia/GAME/8006D230_memcmp.c` usa `do/while`, comparando o primeiro byte mesmo com `n == 0`; isso difere da regra geral `n <= 0` da fase.
- Arquivos envolvidos: `docs/fases/FASE_7_PLATAFORMA.md`, `referencia/GAME/80071B4C_memset.c`, `referencia/GAME/8006D31C_memset.c`, `referencia/GAME/80075320_memcpy.c`, `referencia/GAME/8006D230_memcmp.c`.
- Decisão: conforme orientação do usuário, os C do Ghidra prevalecem para assinaturas e retornos. Os dois métodos `_80071B4C`/`_80075320` são `void`; `memset` e `memcpy` em `0x8006...` retornam o ponteiro conforme o C; `memcmp` preserva a comparação inicial do `do/while` para `n == 0`. A guarda da fase para `n <= 0` é mantida nas rotinas cujo C faria contagem negativa não terminante.
- Situação: resolvido em 2026-11-14. Implementação e testes concluídos; `dotnet build` sem avisos/erros e 60 testes aprovados.

## 2026-11-14 — T7.4 — Divergência no formato desconhecido de sprintf
- O que eu estava fazendo: implementar `sprintf` conforme T7.4.
- O que tentei (cada tentativa):
  - Comparei o requisito da fase com `referencia/GAME/8006D4A4_sprintf.c`.
- Mensagem de erro exata / saída:
  - A fase pede copiar o formato desconhecido literalmente e emitir `Log.AvisoUmaVez`.
  - Na referência, `switchD_8006d764_caseD_4d` encerra a saída com NUL quando o especificador é diferente de `%`; o especificador e o restante do formato não são copiados.
- Arquivos envolvidos: `docs/fases/FASE_7_PLATAFORMA.md`, `referencia/GAME/8006D4A4_sprintf.c`, `src/FF1.Psx/PsyQ.Libc.cs`.
- Decisão: seguindo a orientação do usuário de priorizar os C de referência, um formato desconhecido preserva somente o prefixo já escrito, encerra a formatação e registra um aviso único.
- Situação: resolvido em 2026-11-14; teste verifica o encerramento no ponto do especificador desconhecido.

## 2026-11-14 — T7.6 — Assinaturas dos stubs de sistema
- O que eu estava fazendo: implementar os HLEs de eventos, seção crítica e callback.
- O que tentei (cada tentativa):
  - Comparei os C de referência e `GAME.EXE.hle` com a especificação da T7.6.
- Mensagem de erro exata / saída:
  - Os C de `OpenEvent`, `TestEvent` e `EnableEvent` são stubs sem parâmetros que saltam para `SUB_000000b0`; `EnterCriticalSection`/`ExitCriticalSection` são stubs de syscall. Portanto, as assinaturas decompiladas não expõem a API real. `GAME.EXE.hle` confirma nomes e endereços, mas não assinaturas.
  - `DisableEvent` e `CloseEvent` não aparecem em `GAME.EXE.hle`; não foram adicionados.
- Arquivos envolvidos: `docs/fases/FASE_7_PLATAFORMA.md`, `referencia/GAME/8006CE40_OpenEvent.c`, `referencia/GAME/8006CE50_TestEvent.c`, `referencia/GAME/8006CE60_EnableEvent.c`, `game/ff1_v3/GAME.EXE.hle`.
- Decisão: para estes stubs HLE, usar as assinaturas e o comportamento explicitamente definidos na T7.6, sem inferir assinaturas dos stubs. Endereços foram conferidos no C e no `.hle`.
- Situação: resolvido em 2026-11-14; teste de evento e callback aprovado.

## 2026-11-14 — T7.7 — Tipos de retorno das funções de VSync
- O que eu estava fazendo: implementar o VBlank e as funções PsyQ de sincronização.
- O que tentei (cada tentativa):
  - Comparei as assinaturas prescritas na fase com os C de referência.
- Mensagem de erro exata / saída:
  - A fase declara `int VSync(int)` e `int VSyncCallback(uint)` e pede que `ResetCallback` retorne 0.
  - Os C declaram `uint VSync(int)`, `void VSyncCallback(undefined4)` e `void ResetCallback(void)`.
- Arquivos envolvidos: `docs/fases/FASE_7_PLATAFORMA.md`, `referencia/GAME/80075A20_VSync.c`, `referencia/GAME/80075CA4_VSyncCallback.c`, `referencia/GAME/80075C14_ResetCallback.c`, `src/FF1.Psx/PsyQ.Sistema.cs`.
- Decisão: conforme orientação do usuário, as assinaturas/retornos dos C prevalecem; os modos de espera continuam seguindo a tabela HLE simplificada da fase.
- Situação: resolvido em 2026-11-14; os testes de modos, contador RAM e callback passaram.

## 2026-11-14 — T7.8 — Contador de VBlank além dos RCnt do C
- O que eu estava fazendo: implementar os contadores PsyQ a partir do relógio virtual.
- O que tentei (cada tentativa):
  - Comparei as cinco funções de RCnt do C com os endereços do `.hle` e a especificação da fase.
- Mensagem de erro exata / saída:
  - Os C de `SetRCnt`, `GetRCnt`, `StartRCnt` e `ResetRCnt` limitam os índices a 0–2 e usam registradores de hardware; a fase define `spec` como `0xF2000000+n` e acrescenta o índice 3 para VBlank.
- Arquivos envolvidos: `docs/fases/FASE_7_PLATAFORMA.md`, `referencia/GAME/8006CF30_SetRCnt.c`, `referencia/GAME/8006CFD0_GetRCnt.c`, `referencia/GAME/8006D008_StartRCnt.c`, `referencia/GAME/8006D03C_StopRCnt.c`, `referencia/GAME/8006D070_ResetRCnt.c`, `src/FF1.Psx/PsyQ.Sistema.cs`.
- Decisão: usar os ciclos virtuais e o VBlank definidos pela T7.8 para os quatro índices; preservar os tipos de retorno revelados pelo C onde aplicável.
- Situação: resolvido em 2026-11-14; verificados alvo/módulo, pausa/retomada e 3 VBlanks = 3.

## 2026-11-14 — T7.9 — Confirmação visual da janela
- O que eu estava fazendo: implementar a janela Raylib e verificar as três faixas de cor do modo `--teste-janela`.
- O que tentei (cada tentativa):
  - `dotnet build "D:\Games\Fighting Force Collection\C#FF1\src\FF1.sln" --no-restore`: compilação passou com 0 avisos e 0 erros.
  - `dotnet test "D:\Games\Fighting Force Collection\C#FF1\src\FF1.Tests\FF1.Tests.csproj" --no-restore`: 69 aprovados.
  - `dotnet run --project FF1.App --no-build -- --teste-janela`: o processo da janela permaneceu aberto, sem imprimir erros.
  - Tentei obter confirmação visual pelo Computer Use e pelo formulário de confirmação; ambos informaram que o usuário não está disponível nesta sessão sem supervisão.
- Mensagem de erro exata / saída:
  - Computer Use: `Computer Use is off, and no one can turn it on while this chat runs unattended. Continue without it, and tell the user they can turn it on with /computer on.`
  - Confirmação visual: `The user is not available to answer your question. Choose a pragmatic option best aligned with the context of the request.`
- Arquivos envolvidos: `src/FF1.App/JanelaRaylib.cs`, `src/FF1.App/Program.cs`.
- Situação: resolvido em 2026-11-14; após o teste inicial, o usuário confirmou visualmente as três faixas coloridas. T7.9 foi concluída e registrada em `PROGRESSO.md`.

## 2026-11-14 — T7.13 — Protótipos da API do CD no C de referência
- O que eu estava fazendo: comparar as assinaturas HLE da T7.13 com as referências e os chamadores do jogo.
- O que tentei (cada tentativa):
  - Li os C de `CdGetToc`, `CdGetToc2`, `CdSync`, `CdMix` e seus chamadores no jogo.
- Mensagem de erro exata / saída:
  - `CdGetToc.c` declara retorno `void`, mas `FUN_800675fc.c` usa o retorno como quantidade; `CdGetToc2.c` retorna a quantidade.
  - `CdSync.c` e `CdMix.c` omitem parâmetros nos protótipos decompilados, mas `FUN_80067758.c`, `FUN_800677a0.c` e `FUN_80067640.c` os passam explicitamente.
- Arquivos envolvidos: `docs/fases/FASE_7_PLATAFORMA.md`, `referencia/GAME/80072794_CdGetToc.c`, `referencia/GAME/800727B8_CdGetToc2.c`, `referencia/GAME/800675FC_FUN_800675fc.c`, `referencia/GAME/80072C40_CdSync.c`, `referencia/GAME/80067758_FUN_80067758.c`, `referencia/GAME/800677A0_FUN_800677a0.c`, `referencia/GAME/80073058_CdMix.c`, `referencia/GAME/80067640_FUN_80067640.c`.
- Decisão: usar os chamadores e a implementação de `CdGetToc2` para os argumentos/retorno que os protótipos decompilados não recuperam; `CdGetToc` retorna 27 e a trilha 1 fica em `loc[1]`. Os demais efeitos seguem a API prescrita na fase.
- Situação: resolvido em 2026-11-14; testes de busca, leitura, posições, estado e sincronização passaram.

## 2026-11-14 — T7.21 — Retorno de MoveImage em retângulo vazio
- O que eu estava fazendo: implementar as transferências de imagem da GPU.
- O que tentei (cada tentativa):
  - Comparei o retorno prescrito na tabela T7.21 com `referencia/GAME/8006F540_MoveImage.c`.
- Mensagem de erro exata / saída:
  - A tabela da fase prescreve retorno `0`; o C de referência inicializa o retorno como `0xFFFFFFFF` e o preserva quando largura ou altura do RECT é zero.
- Arquivos envolvidos: `docs/fases/FASE_7_PLATAFORMA.md`, `referencia/GAME/8006F540_MoveImage.c`, `src/FF1.Psx/PsyQ.Gpu.cs`.
- Decisão: seguir o C de referência para RECT vazio (`0xFFFFFFFF`); a transferência válida retorna `0`.
- Situação: resolvido em 2026-11-14; testes de transferência RAM/VRAM e GP0 passaram.

## 2026-11-14 — T7.31 — Confirmação de áudio pendente
- O que eu estava fazendo: implementar a mixagem e verificar a saída de áudio com a faixa 2 do CD.
- O que tentei (cada tentativa):
  - `dotnet test "FF1.Tests\FF1.Tests.csproj"` focado em `AudioTests`: 1 aprovado.
  - `dotnet test "FF1.sln"`: 156 aprovados.
  - `dotnet build "FF1.sln"`: 0 avisos e 0 erros.
  - Executei `dotnet "src\.t731-test\bin\FF1.App\debug\FF1.App.dll" --teste-som`; a faixa foi tocada durante 10 segundos e o Raylib inicializou o fluxo WASAPI.
  - Reexecutei `dotnet run --project "C#FF1\src\FF1.App" -- --teste-som`: encerrou com código 0; o dispositivo WASAPI e o fluxo estéreo de 44,1 kHz inicializaram e fecharam normalmente.
  - Solicitei a confirmação exigida pela verificação da fase, mas o usuário não estava disponível.
- Repeti a solicitação de confirmação após a nova execução; o usuário continuou indisponível.
- Mensagem de erro exata / saída:
  - `The user is not available to answer your question. Choose a pragmatic option best aligned with the context of the request.`
- Arquivos envolvidos: `src/FF1.Psx/Audio.cs`, `src/FF1.App/JanelaRaylib.cs`, `src/FF1.App/Program.cs`, `src/FF1.Tests/AudioTests.cs`.
- Situação: resolvido em 2026-11-14; após nova execução, o usuário confirmou que ouviu a faixa. T7.31 concluída.

## 2026-11-14 — T8.5 — Confirmação visual concluída
- O que eu estava fazendo: verificar a primeira imagem do jogo na janela Raylib após executar `dotnet run --project FF1.App -c Release`.
- O que tentei (cada tentativa):
  - Computer Use `getScreenshot`, `getAXStateAndScreenshot` e captura com `multishot`; o serviço não retornou imagem;
  - investiguei `SpuIsTransferCompleted`: DMA4 copiava os dados sem sinalizar o evento SPU;
  - passei a disparar o evento de conclusão após a cópia DMA4 e acrescentei um teste para a transferência;
  - executei o jogo. O log registrou `TITLE.WAD`, `PutDispEnv` com área 320×256, chamadas a `DrawOTag` e pixels não pretos na VRAM;
  - o usuário confirmou que apareceu a janela com o jogo rodando.
- Mensagem de erro exata / saída:
  - `perception note: the requested screenshot could not be captured; accessibility state is returned without an image.`
  - `Specified argument was out of the range of valid values. (Parameter 'lba'); PC=0x80067868` ocorreu depois, durante o carregamento da fase/demonstração, e não impediu a verificação de T8.5. Essa falha inicial foi corrigida em T8.6; a falha posterior na volta da demonstração está registrada abaixo.
- Arquivos envolvidos: `src/FF1.Psx/Hardware/Dma4.cs`, `src/FF1.Tests/SpuHardwareTests.cs`.
- Situação: resolvido; confirmação visual recebida e T8.5 marcada como concluída. A falha inicial de LBA foi corrigida em T8.6.

## 2026-11-14 — T8.6 — Retorno da demonstração (resolvido)
- O que eu estava fazendo: verificar resposta ao Enter, menu/seleção, fase 1, jogabilidade, áudio e modo demonstração.
- O que tentei (cada tentativa):
  - o usuário confirmou Start, seleção do Smasher, controles, som e combate; depois confirmou que a demonstração começou. A captura mostra `DEMO MODE`;
  - ao voltar ao título, o log mostra `CdSearchFile nome=\FRONT\TITLE.WAD;1 lba=9017`, seguido da exceção de CD-DA ao chegar ao LBA 9103;
  - acrescentei um teste reproduzindo a intercalação: iniciar a faixa 2 (LBA 98742), buscar/ler `TITLE.WAD` (LBA 9017). Antes da correção, a posição da música mudava para 9018;
  - separei a posição de leitura de dados da posição de reprodução CD-DA em `PsyQ.Cd.cs`. O teste agora confirma que a leitura de `TITLE.WAD` não reposiciona nem interrompe a música;
  - os 9 testes de `PsyQCdTests` passaram; a suíte completa teve 164 aprovados; build Release passou com 0 avisos/erros.
  - após a correção, o usuário deixou o jogo rodar por três demonstrações; todas terminaram sem travar ou fechar a janela.
- Mensagem de erro exata / saída:
  - `A música CD-DA alcançou a trilha de dados no LBA 9103.; PC=0x80066E4C`.
- Arquivos envolvidos: `src/FF1.Psx/PsyQ.Cd.cs`, `src/FF1.Tests/PsyQCdTests.cs`.
- Situação: resolvido; os seis itens da T8.6 foram confirmados e a tarefa foi concluída em `PROGRESSO.md`.

## 2026-11-14 — T8.7 — Roteiro real da fase 1 aguarda gravação
- O que eu estava fazendo: adicionar gravação/reprodução de entrada e comparar hashes da RAM quadro a quadro.
- O que tentei (cada tentativa):
  - implementei a leitura e gravação de transições da porta 0, `--hash-quadros` com FNV-1a excluindo a pilha e os arquivos-base `roteiros/demo.txt` e `roteiros/fase1.txt`;
  - 3 testes focados passaram; o CLI gravou `0 0000` e 10 hashes num teste de 10 quadros;
  - duas execuções de 3000 quadros com `demo.txt` geraram arquivos de hash idênticos;
  - a suíte Release teve 167 testes aprovados e o build Release terminou com 0 avisos/erros;
  - pedi ao usuário que gravasse aproximadamente um minuto de jogo em `roteiros/fase1.txt`; o usuário não estava disponível para responder.
- Mensagem de erro exata / saída:
  - `The user is not available to answer your question. Choose a pragmatic option best aligned with the context of the request.`
- Arquivos envolvidos: `src/FF1.Psx/EntradaRoteiro.cs`, `src/FF1.App/Boot.cs`, `src/FF1.Tests/EntradaRoteiroTests.cs`, `roteiros/demo.txt`, `roteiros/fase1.txt`.
- Situação: resolvido em 2026-11-14. O usuário gravou `roteiros/fase1.txt`; duas reproduções de 3000 quadros e duas do roteiro inteiro (41400 quadros) geraram hashes idênticos. T8.7 concluída.
- 0x80010B18 FUN_80010b18: artefato do Ghidra: in_at (e aviso de instrução sobreposta em 0x80010dd8)
- 0x80011594 FUN_80011594: artefato do Ghidra: in_at (e aviso de instrução sobreposta)

## 2026-11-23 — T12.4 — Carregar save state derruba o jogo (a revisar)
- O que o usuário estava fazendo: jogando a fase 1 com a Mace (imagem `C#FF1/dados/DISC01.bin`, com música),
  apertou F8 para carregar o estado do espaço 1.
- Mensagem de erro exata / saída (`ff1.log` na raiz do repositório, 2026-11-23 02:47–02:48):
```
02:48:55.153 INFO  CdControl comando de música=0x03 parametro=0x00000000
02:48:56.537 INFO  Estado carregado: estado1 (quadro 25635).
02:48:56.571 ERRO  Ciclo na ordering table em 0x80000000.; PC=0x80015C6C
```
- O que já se sabe (nada foi corrigido ainda):
  - o erro vem de `src/FF1.Psx/Gpu/Gpu.cs:183`, ao percorrer a ordering table logo depois do carregamento;
  - o arquivo `%LOCALAPPDATA%\FightingForce1\saves\Padrao\estados\estado1.ff1estado` foi salvo às 02:45:41,
    numa execução anterior (a do log começou às 02:47:20);
  - entre o salvamento e o carregamento a configuração de vídeo mudou: às 01:21 estava `Widescreen: true`,
    `EscalaInterna: 2`, `GeometriaPrecisa: true`; na execução do erro, `Widescreen: false`, `EscalaInterna: 4`
    (o log não tem a linha "Widescreen 16:9 ligado", que aparece quando ele está ligado);
  - `EstadosSalvos.cs` salva `Mem.RamExtra`, mas trata `Mem.RamExtraAtiva` como configuração (não salva).
    Com o widescreen ligado, os buffers de pacotes da GPU ficam na RAM extra (T12.7).
- Hipótese (não confirmada): estado salvo com widescreen ligado e carregado com ele desligado. Os ponteiros
  da ordering table na RAM restaurada apontam para a RAM extra, que não está ativa; a leitura devolve 0 e o
  percurso cai no ciclo em 0x80000000.
- Como reproduzir (a fazer): salvar estado numa fase com widescreen ligado, desligar o widescreen no launcher,
  carregar o estado. Repetir com o widescreen igual nos dois momentos, para separar a causa.
- Correção possível (a decidir): gravar no estado se a RAM extra estava ativa e recusar o carregamento com
  mensagem clara quando a configuração for diferente (ou religar a RAM extra só para esse estado).
- Arquivos envolvidos: `src/FF1.Psx/EstadosSalvos.cs`, `src/FF1.Psx/Gpu/Gpu.cs`, `src/FF1.Runtime/Mem.cs`, `ff1.log`.
## 2026-11-24 — T15.3 — comandos da regra 6 não localizam os roteiros

A verificação obrigatória da regra 6 de `docs/fases/FASE_15_MODERNIZACAO_GRAFICA.md` manda executar
`comparar_nativo.ps1 -Roteiro fase1.txt`, `reset.txt` e `demo.txt` a partir da raiz do projeto. Os três
comandos falharam em `comparar_nativo.ps1:23`, pois o script chama `Resolve-Path $Roteiro` e procurou
respectivamente `D:\Games\Fighting Force Collection\fase1.txt`, `reset.txt` e `demo.txt`; os arquivos
reais ficam em `C#FF1\roteiros\`. Mensagem exata: `Resolve-Path : Não é possível localizar o caminho
'D:\Games\Fighting Force Collection\fase1.txt' porque ele não existe.` (idem para os outros dois).

Antes do bloqueio: build Release 0 avisos/0 erros e suíte completa 8.659/8.659 passaram. A T15.3 não foi
marcada como concluída. Pela regra 10 da fase e pela regra 16 geral, o trabalho parou sem substituir os
argumentos documentados por conta própria.

Na retomada, o comparador encontrou os roteiros com `-Roteiro "C#FF1\roteiros\<nome>.txt"`.

## 2026-11-24 — T15.4 — substituição 3D por página atinge objetos distintos

- O que eu estava fazendo: verificar se as chaves do catálogo isolavam os materiais do piloto.
- O que tentei: inventariei 234 entradas e rodei o quadro 4000 de `auditoria_grafica.txt` com
  26 PNGs sintéticos. Repeti com um único arquivo `4c75ec03c3c2f7669b99aec81909305dc7b9d072437ba89ae06693b2e57b5aaf.3d.png`.
- Saída: `640x512; diferentes=0,67%; média=0,67/255; máxima=248/255; acima24=0,67%`. O painel
  mostra que essa chave troca partes do carro e de um objeto na margem direita. A unidade atual
  é o atlas inteiro com uma CLUT. O portão de identificação inequívoca dos cinco materiais
  representativos ficou pendente.
- Arquivos: `docs/15_TEXTURAS_HD.md`, `docs/15_INVENTARIO_TEXTURAS_HD.tsv` e
  `docs/capturas/t15-4-comparacao-sonda-unica.png`.

A sonda posterior isolou o carro no quadro 4000 com quatro recortes UV. A região do outro
objeto teve zero diferenças. O seletor por recorte passou em produção na CPU e na GPU, e o
pacote procedural representou as cinco categorias. Bloqueio encerrado para o piloto da T15.4.
