# Fase 0 — Ambiente

Objetivo da fase: garantir que todas as ferramentas existem antes de começar. Nada é criado aqui.

---

## T0.1 — Conferir as ferramentas

**Objetivo:** confirmar .NET 8, Python 3, Java 21 e Ghidra 12.

**Pré-requisitos:** nenhum.

**Passos:**
1. Abra o PowerShell e vá para a raiz:
   ```powershell
   Set-Location "D:\Games\Fighting Force Collection"
   ```
2. Rode, um por vez:
   ```powershell
   dotnet --version
   python --version
   java -version
   Test-Path "C:\Tools\ghidra_12.1.4_PUBLIC\support\analyzeHeadless.bat"
   ```

**Verificação:**
| Comando | Esperado |
|---|---|
| `dotnet --version` | começa com `8.` (ex. `8.0.303`) |
| `python --version` | `Python 3.` (3.9 ou mais novo) |
| `java -version` | versão `21` (aparece no texto) |
| `Test-Path ...` | `True` |

**Se der errado:** se algum faltar, **pare** e escreva em `BLOQUEIOS.md` qual faltou. Não tente
instalar nada sozinho (pedir ao usuário).

**Pronto quando:** os 4 resultados batem com a tabela.

---

## T0.2 — Conferir os arquivos do jogo

**Objetivo:** confirmar que os arquivos de entrada existem e têm o tamanho certo.

**Pré-requisitos:** T0.1.

**Passos:**
```powershell
Set-Location "D:\Games\Fighting Force Collection"
(Get-Item "data.key").Length
(Get-Item "game\ff1_v3\DISC01.cd").Length
(Get-ChildItem "game\ff1_v3\DISC*.cd").Count
(Get-Content "game\ff1_v3\GAME.EXE.hle").Count
```

**Verificação:**
| Comando | Esperado |
|---|---|
| `data.key` | `16` |
| `DISC01.cd` | `231888384` |
| quantidade de `DISC*.cd` | `28` (DISC.cd + DISC01..DISC27) |
| linhas do `GAME.EXE.hle` | `320` |

**Pronto quando:** os 4 valores batem.

---

## T0.3 — Ler a documentação base

**Objetivo:** entender as regras e a arquitetura antes de mexer em qualquer coisa.

**Pré-requisitos:** T0.2.

**Passos:** leia, na ordem, inteiros: `docs/00_REGRAS.md`, `docs/02_ARQUITETURA.md`,
`docs/04_GLOSSARIO.md`. (O `03_TRADUCAO...` será lido na fase 7/9.)

**Verificação:** escreva no Diário do `PROGRESSO.md`, com suas palavras, em 3 linhas: (1) o que é o
modo híbrido; (2) por que endereços são `uint`; (3) o que fazer quando travar.

**Pronto quando:** as 3 linhas estão no Diário.
