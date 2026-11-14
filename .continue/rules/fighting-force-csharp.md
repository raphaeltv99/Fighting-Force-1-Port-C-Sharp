---
name: Projeto Fighting Force 1 -> C#
alwaysApply: true
---

Responda em português. "FF1" = **Fighting Force 1** (PS1, Core Design 1997, SLUS-00433), um beat 'em up
3D em tempo real. NÃO é Final Fantasy.

Em TODA sessão:
1. Leia `C#FF1/LEIA-ME.md` e `C#FF1/docs/00_REGRAS.md`.
2. Abra `C#FF1/PROGRESSO.md`: sua tarefa é a PRIMEIRA linha com `[ ]`.
3. Abra o arquivo da fase indicado (`C#FF1/docs/fases/FASE_*.md`), leia a seção inteira da tarefa,
   execute os passos na ordem, rode a **Verificação**, e só então marque `[x]` e escreva no Diário.
4. Travou (mesmo erro 3 vezes, ou a documentação não bate)? Escreva em `C#FF1/BLOQUEIOS.md` e pare.

Na fase 9 a tarefa é sempre a próxima função: `python -I "C#FF1\ferramentas\fila.py" proxima`.

Regras principais:
- Nunca invente comportamento, endereço, constante ou nome. Tudo vem de `C#FF1/referencia/GAME/*.c`
  ou de `C#FF1/docs/01_FATOS_VERIFICADOS.md`.
- Faça só o que a tarefa pede. Não edite `C#FF1/dados/`, `C#FF1/referencia/`, `C#FF1/ferramentas/`
  nem os arquivos originais do jogo.
- Nunca marque tarefa sem rodar a verificação. Nunca enfraqueça um teste para ele passar.
- Terminal = Windows PowerShell 5.1: sem `&&` (use `;`); caminhos com espaço entre aspas.
- As ferramentas MCP "REA" não descompilam MIPS nesta máquina; a fase 2 usa o Ghidra direto.
