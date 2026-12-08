# Fase 4 — Runtime (núcleo)

Objetivo da fase: criar o núcleo que todo o resto usa: log, memória emulada, registradores, pilha
emulada, auxiliares do Ghidra, despacho de funções e carregador de EXE.

Este código é a fundação: um erro aqui quebra tudo depois. Por isso ele **já está escrito e testado**
em `docs/codigo_base/fase4/`. Nesta fase você **copia** cada arquivo, **lê** e entende, compila e roda
os testes. Não altere o conteúdo dos arquivos.

> **Histórico:** a fase está concluída e a pasta `docs/codigo_base/fase4/` foi removida na limpeza de
> 2026-12. A versão atual desses arquivos está em `src/FF1.Runtime/`.

Leia `docs/02_ARQUITETURA.md`, seção 4, antes de começar.

---

## T4.1 — Log e memória

**Pré-requisitos:** T3.3.

**Passos:**
1. Copie:
   ```powershell
   Set-Location "D:\Games\Fighting Force Collection\C#FF1"
   Copy-Item "docs\codigo_base\fase4\Log.cs" "src\FF1.Runtime\Log.cs"
   Copy-Item "docs\codigo_base\fase4\Mem.cs" "src\FF1.Runtime\Mem.cs"
   Copy-Item "docs\codigo_base\fase4\Cpu.cs" "src\FF1.Runtime\Cpu.cs"
   ```
   (`Mem` usa `Cpu.Pc` nas mensagens, por isso o `Cpu.cs` vem junto.)
2. Leia os três arquivos. Pontos para entender no `Mem.cs`:
   - `Local()` remove os 3 bits de cima do endereço (`& 0x1FFFFFFF`): por isso `0x80001000`,
     `0xA0001000` e `0x00001000` são o mesmo byte;
   - a RAM se repete a cada 2 MB (`& (TamanhoRam - 1)`);
   - `0x1F800000`–`0x1F8003FF` é o scratchpad, outro vetor;
   - qualquer outro endereço é **hardware**: vai para `LerHardware`/`EscreverHardware`, que por
     enquanto só registram um aviso no log (a fase 7 vai tratar alguns);
   - `W8/W16/W32` têm versões com `uint` e com `int`.

**Verificação:** `dotnet build` em `src` → `0 Erro(s)`.

**Pronto quando:** compila.

---

## T4.2 — Quadro de pilha, auxiliares do Ghidra, atributo Ps1

**Pré-requisitos:** T4.1.

**Passos:**
1. Copie:
   ```powershell
   Copy-Item "docs\codigo_base\fase4\Quadro.cs" "src\FF1.Runtime\Quadro.cs"
   Copy-Item "docs\codigo_base\fase4\Ghidra.cs" "src\FF1.Runtime\Ghidra.cs"
   Copy-Item "docs\codigo_base\fase4\Ps1Attribute.cs" "src\FF1.Runtime\Ps1Attribute.cs"
   ```
2. Leia. Entenda:
   - `Quadro` diminui o `sp` (registrador 29) ao ser criado e devolve o valor ao ser descartado
     (`using var`). O tamanho é arredondado para múltiplo de 8;
   - `Ghidra` é `partial` porque a fase 5 vai acrescentar `setCopReg` etc. em outro arquivo.

**Verificação:** `dotnet build` → `0 Erro(s)`.

---

## T4.3 — Despacho, carregador de EXE e salto longo

**Pré-requisitos:** T4.2.

**Passos:**
1. Copie:
   ```powershell
   Copy-Item "docs\codigo_base\fase4\Despacho.cs" "src\FF1.Runtime\Despacho.cs"
   Copy-Item "docs\codigo_base\fase4\CarregadorExe.cs" "src\FF1.Runtime\CarregadorExe.cs"
   Copy-Item "docs\codigo_base\fase4\SaltoLongo.cs" "src\FF1.Runtime\SaltoLongo.cs"
   ```
2. Leia o `Despacho.cs`. Entenda:
   - `Registrar(assembly)` acha todos os métodos `public static` com `[Ps1(...)]`;
   - `Chamar(endereço, args)`: se existe C# ligado → `ChamarCSharp`; senão → `ChamarOriginal`
     (que o interpretador vai preencher na fase 6);
   - os argumentos chegam como `uint` e são convertidos para o tipo do parâmetro (`int`, `short`…);
   - `Desligar/Ligar` servem para o verificador rodar a versão original de uma função que já tem C#.

**Verificação:** `dotnet build` → `0 Erro(s)`.

---

## T4.4 — Classe PsyQ vazia e usings globais

**Pré-requisitos:** T4.3.

**Passos:**
```powershell
Set-Location "D:\Games\Fighting Force Collection\C#FF1"
Copy-Item "docs\codigo_base\fase4\PsyQ.cs" "src\FF1.Psx\PsyQ.cs"
Copy-Item "docs\codigo_base\fase4\GlobalUsings.Psx.cs" "src\FF1.Psx\GlobalUsings.cs"
Copy-Item "docs\codigo_base\fase4\GlobalUsings.Game.cs" "src\FF1.Game\GlobalUsings.cs"
Copy-Item "docs\codigo_base\fase4\Enderecos.cs" "src\FF1.Game\Enderecos.cs"
```
Leia `GlobalUsings.Game.cs`: graças a ele, dentro do FF1.Game você escreve `W32(...)`, `memset(...)`,
`undefined4 x;` sem prefixos, igual ao C.

**Verificação:** `dotnet build` → `0 Erro(s)`.

---

## T4.5 — Testes do runtime

**Pré-requisitos:** T4.4 e T1.1 (o teste do carregador usa `dados/iso/GAME.EXE`).

**Passos:**
1. ```powershell
   Copy-Item "docs\codigo_base\fase4\RuntimeTests.cs" "src\FF1.Tests\RuntimeTests.cs"
   Remove-Item "src\FF1.Tests\UnitTest1.cs"
   ```
2. Leia os testes. Cada um é um exemplo de uso do runtime.
3. ```powershell
   Set-Location "D:\Games\Fighting Force Collection\C#FF1\src"
   dotnet test
   ```

**Verificação:** `Aprovado!  – Com falha: 0, Aprovado: 15`.

**Se der errado:** se só `Carrega_o_GAME_EXE_nos_enderecos_certos` falhar, a fase 1 não foi feita
ou `dados/iso/GAME.EXE` está errado (refaça T1.1). Qualquer outra falha: você alterou um arquivo
copiado. Copie de novo.

**Pronto quando:** 15 testes aprovados.

---

## T4.6 — Primeira função de exemplo (treino de tradução)

**Objetivo:** praticar o processo de tradução com uma função que já tem resposta.

**Pré-requisitos:** T4.5. Leia `docs/03_TRADUCAO_C_PARA_CSHARP.md` inteiro antes.

**Passos:**
1. Abra `referencia/GAME/80014498_reset_game_vars.c`.
2. **Sem olhar o exemplo pronto**, traduza para C# em
   `src/FF1.Game/Funcoes/N00/F_80014498_reset_game_vars.cs` (crie as pastas), seguindo o
   `docs/modelos/MODELO_FUNCAO.cs`.
3. Rode:
   ```powershell
   Set-Location "D:\Games\Fighting Force Collection"
   python -I "C#FF1\ferramentas\fila.py" conferir 80014498
   ```
   Corrija até dar `CONFERÊNCIA OK`.
4. `dotnet build` em `src`.
5. Agora compare com `docs/modelos/EXEMPLO_F_80014498_reset_game_vars.cs`. Se houver diferença de
   **comportamento** (não de estilo), descubra quem está certo relendo o documento 03. Anote no Diário
   o que você aprendeu.
6. Rode `python -I "C#FF1\ferramentas\fila.py" concluir 80014498` para marcar FEITO.

**Verificação:** `fila.py status` mostra `FEITO 1`; `dotnet build` com 0 erros.

**Pronto quando:** as duas condições valem.
