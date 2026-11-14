# Fase 1 — Extração dos dados do CD

Objetivo da fase: decifrar os arquivos da Steam e extrair todos os arquivos do CD para
`C#FF1/dados/`. A ferramenta já existe e foi testada; você só roda e confere.

Fundo técnico (para entender, não precisa implementar): ver `docs/01_FATOS_VERIFICADOS.md`, seção 1.

---

## T1.1 — Rodar a extração

**Objetivo:** gerar `C#FF1/dados/` com o CD decifrado e extraído.

**Pré-requisitos:** T0.2.

**Passos:**
1. ```powershell
   Set-Location "D:\Games\Fighting Force Collection"
   python -I "C#FF1\ferramentas\extrair_disco.py"
   ```
2. Espere terminar (menos de 1 minuto). São ~900 MB gravados.

**Verificação:** as últimas linhas da saída têm que ser:
```
VERIFICAÇÃO:
  GAME.EXE     710d16162394c279cc45496a09bf8523  OK
  FF.EXE       99ee15a99a5324de28ae6e2ef130110f  OK
  SLUS_004.33  3601e52cb4625a30c7a4588d1e2a89e9  OK
  SYSTEM.CNF   61045607862aed807797518662b7d7de  OK
  total de arquivos no ISO: 217 (esperado 217)

RESULTADO: SUCESSO
```

**Se der errado:** se aparecer `FALHOU` ou um erro Python, copie a saída inteira para
`BLOQUEIOS.md` e pare. **Não edite** o `extrair_disco.py`.

**Pronto quando:** apareceu `RESULTADO: SUCESSO`.

---

## T1.2 — Conferir o que foi gerado

**Objetivo:** confirmar a estrutura de `dados/`.

**Pré-requisitos:** T1.1.

**Passos:**
```powershell
Set-Location "D:\Games\Fighting Force Collection\C#FF1\dados"
Get-ChildItem -Name
(Get-ChildItem audio).Count
(Get-Item "DISC01.bin").Length
Get-Content "iso\SYSTEM.CNF"
(Get-Content "MANIFESTO.tsv").Count
Get-ChildItem elf -Name
Get-ChildItem scripts_decifrados -Name
```

**Verificação:**
| Item | Esperado |
|---|---|
| pastas/arquivos em `dados` | `audio`, `elf`, `iso`, `scripts_decifrados`, `DISC.cue`, `DISC01.bin`, `MANIFESTO.tsv` |
| arquivos em `audio` | `26` (TRACK02.raw até TRACK27.raw) |
| tamanho de `DISC01.bin` | `231888384` |
| `SYSTEM.CNF` | primeira linha `BOOT = cdrom:\SLUS_004.33;1` |
| linhas do `MANIFESTO.tsv` | `218` (cabeçalho + 217) |
| `elf` | `FF.elf`, `GAME.elf` |
| `scripts_decifrados` | `fighting-force-ff1-trophies.lua`, `fighting-force-ff2-trophies.lua`, `fighting-force-trophy-objects.lua` |

**Pronto quando:** tudo bate.

---

## T1.3 — Conhecer os dados (leitura, sem código)

**Objetivo:** saber onde está cada coisa, para as próximas fases.

**Pré-requisitos:** T1.2.

**Passos:**
1. Abra `dados/MANIFESTO.tsv` e localize as linhas de: `GAME.EXE`, `CHAR/HAWK.WAD`,
   `STGFILES/STAGE11.WAD`, `SOUND/SAMPS11.WAD`, `FRONT/TITLE.WAD`.
2. Abra `dados/scripts_decifrados/fighting-force-ff1-trophies.lua` e leia as funções
   `index_to_addr`, `get_health`, `get_level` e a tabela de breakpoints em `load_ff1_trophies`.
   Compare com a seção 5 de `docs/01_FATOS_VERIFICADOS.md`.

**Verificação:** escreva no Diário o LBA e o tamanho do `GAME.EXE` (devem ser `1085` e `727040`).

**Pronto quando:** os dois números estão no Diário e batem.
