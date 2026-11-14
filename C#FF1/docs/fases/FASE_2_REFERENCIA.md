# Fase 2 — Código de referência (Ghidra) e fila de funções

Objetivo da fase: gerar, com o Ghidra, um arquivo `.c` para cada uma das 1250 funções do
`GAME.EXE`, e a fila ordenada das 931 funções do jogo a portar. As ferramentas já existem.

O que os scripts fazem (para entender):
- `ferramentas/descompilar.ps1` abre o `dados/elf/GAME.elf` no Ghidra (modo sem janela);
- `ferramentas/ghidra/SetGP.java` informa ao Ghidra o valor do registrador `gp` (`0x8008D48C`);
- `ferramentas/ghidra/ExportFF1.java` aplica os nomes do `GAME.EXE.hle` (bibliotecas) e de
  `ferramentas/simbolos_jogo.txt` (nomes do jogo com fonte) e exporta os `.c`;
- `ferramentas/gerar_fila.py` ordena as funções do jogo "das folhas para a raiz".

---

## T2.1 — Gerar o C de referência do GAME.EXE

**Pré-requisitos:** T1.2.

**Passos:**
```powershell
Set-Location "D:\Games\Fighting Force Collection"
powershell -ExecutionPolicy Bypass -File "C#FF1\ferramentas\descompilar.ps1"
```
Leva de 2 a 6 minutos. Não feche o terminal.

**Verificação:** a saída tem que conter:
```
INFO  SetGP.java> GP SET 0x8008d48c
INFO  ExportFF1.java> SIMBOLOS GAME.EXE.hle: aplicados=319 falhas=1
INFO  ExportFF1.java> SIMBOLOS simbolos_jogo.txt: aplicados=41 falhas=0
INFO  ExportFF1.java> EXPORTED 1250 functions
Funções exportadas: 1250  (GAME esperado: 1250)
```
A "falha=1" do `.hle` é normal: é `thunk_FUN_8006df48`, um apelido que o Ghidra cria sozinho.

**Se der errado:**
- `Path element contains invalid character: '#'` → você mudou o script. Restaure-o (não edite).
- Outra coisa → copie o fim de `C#FF1\referencia\ghidra_GAME.log` para `BLOQUEIOS.md` e pare.

**Pronto quando:** `Funções exportadas: 1250`.

---

## T2.2 — Conferir a qualidade do C gerado

**Objetivo:** confirmar que o `gp` foi aplicado (sem isso o C fica ilegível).

**Pré-requisitos:** T2.1.

**Passos:**
```powershell
Set-Location "D:\Games\Fighting Force Collection\C#FF1\referencia\GAME"
(Select-String -Path *.c -Pattern "unaff_gp" -List).Count
Get-Content "80014498_reset_game_vars.c" -Encoding UTF8 -TotalCount 40
Get-Content "8006CD64_start.c" -Encoding UTF8
```

**Verificação:**
- a contagem de `unaff_gp` é `0`;
- `reset_game_vars` contém `DAT_800941b4 = 50000;` e o laço `while (iVar2 < 8)`;
- `start` contém `InitHeap(` e chama `main();`.

**Pronto quando:** as três condições batem.

---

## T2.3 — Gerar a fila de funções

**Pré-requisitos:** T2.2.

**Passos:**
```powershell
Set-Location "D:\Games\Fighting Force Collection"
python -I "C#FF1\ferramentas\gerar_fila.py"
python -I "C#FF1\ferramentas\fila.py" status
```

**Verificação:**
```
Funções do jogo: 931  (biblioteca excluída: 319)
Tamanho total do código do jogo: 367656 bytes
Nível máximo: 18   Funções em ciclo: 0
```
e o `status` mostra `PENDENTE 931`.

**Pronto quando:** os números batem.

---

## T2.4 — (Opcional) C de referência do FF.EXE

O FF.EXE só toca os vídeos de abertura e carrega o GAME.EXE. **Não será portado.** Gere só se uma
tarefa futura pedir:
```powershell
powershell -ExecutionPolicy Bypass -File "C#FF1\ferramentas\descompilar.ps1" -Alvo FF
```
Esperado: `EXPORTED 287 functions`.

---

## T2.5 — Entender a fila (leitura)

**Pré-requisitos:** T2.3.

**Passos:** abra `C#FF1/FILA_DE_FUNCOES.tsv` (é texto separado por TAB; pode abrir no VS Code).
Colunas:

| Coluna | Significado |
|---|---|
| `ordem` | posição na fila (porte nesta ordem) |
| `endereco` | endereço PS1 (hex sem 0x) |
| `nome` | nome do Ghidra (`FUN_...` ou nome conhecido) |
| `tamanho_bytes` | tamanho do código MIPS |
| `nivel` | 0 = não chama nenhuma função do jogo; N = chama funções de nível < N |
| `chama_jogo` | endereços das funções do jogo que ela chama |
| `chama_biblioteca` | nomes das funções PsyQ que ela chama |
| `status` | PENDENTE / FEITO / VERIFICADO / BLOQUEADO |
| `arquivo_cs` | caminho do .cs depois de concluída |

**Verificação:** escreva no Diário a ordem da função `main` (deve ser `929`) e o nível dela (`17`).

**Pronto quando:** os valores estão no Diário.

---

## Quando refazer esta fase

Se alguém acrescentar nomes em `ferramentas/simbolos_jogo.txt` (sempre com fonte!), rode de novo
T2.1 e T2.3. O `gerar_fila.py` **preserva** os status FEITO/VERIFICADO já existentes.
**Atenção:** se um nome mudar, o arquivo `.c` muda de nome, mas o `.cs` já portado continua com o
nome antigo. Por isso só acrescente nomes de funções que ainda estão PENDENTE.
