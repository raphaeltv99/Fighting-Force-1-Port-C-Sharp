# Fighting Force 1 → C#

Answer in Portuguese. "FF1" = **Fighting Force 1** (PlayStation 1, Core Design 1997, SLUS-00433),
a real-time 3D beat 'em up. It is NOT Final Fantasy.

## Start here, every session

1. Read `C#FF1/LEIA-ME.md` (entry point) and `C#FF1/docs/00_REGRAS.md` (rules).
2. Open `C#FF1/PROGRESSO.md`. Your task is the **first** line with `[ ]`.
3. Open the phase file it points to (`C#FF1/docs/fases/FASE_*.md`), read that task's whole section,
   do the steps in order, run its **Verificação**, then mark `[x]` and write one line in the Diário.
4. Stuck (same error 3 times, or docs don't match reality)? Write it in `C#FF1/BLOQUEIOS.md` and stop.

In phase 9 the task is always the next function: `python -I "C#FF1\ferramentas\fila.py" proxima`.

## Hard rules (full list in `C#FF1/docs/00_REGRAS.md`)

- Never invent behavior, addresses, constants or names. Everything comes from
  `C#FF1/referencia/GAME/*.c` or from `C#FF1/docs/01_FATOS_VERIFICADOS.md`.
- Do only what the current task asks. Do not edit `C#FF1/dados/`, `C#FF1/referencia/`,
  `C#FF1/ferramentas/`, or the original game files.
- Never mark a task done without running its verification. Never weaken a test to make it pass.
- Terminal is Windows PowerShell 5.1: no `&&` (use `;`); quote paths with spaces.

## Where things are

- `C#FF1/docs/` — all instructions (rules, verified facts, architecture, C→C# translation guide, phases).
- `C#FF1/ferramentas/` — tested tools: disc extraction, Ghidra decompile, work queue (`fila.py`),
  address lookup (`onde.py`), purity classifier, MIPS disassembler (`desmontar.py`) and the C→C# draft
  translator (`traduzir.py`, needs `pycparser`; read `C#FF1/docs/05_TRADUTOR.md` before using it).
- `C#FF1/dados/` — decrypted CD contents (generated in phase 1).
- `C#FF1/referencia/GAME/` — one Ghidra C file per GAME.EXE function (generated in phase 2).
- `C#FF1/src/` — the C# port (created in phase 3).
- `_backup/porte_antigo_2026-11-13.zip` — the old, discarded attempt. Do not use it.

The MCP "REA" tools cannot decompile MIPS on this machine; phase 2 uses Ghidra headless directly
(`C#FF1\ferramentas\descompilar.ps1`). The `libmipsaot-*.dll` files are no longer used.
