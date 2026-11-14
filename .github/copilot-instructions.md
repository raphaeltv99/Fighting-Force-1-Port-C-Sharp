# Instruções para o Copilot Chat (VS Code)

Responda em português. "FF1" = **Fighting Force 1** (PS1, Core Design 1997, SLUS-00433), um beat 'em up
3D em tempo real. NÃO é Final Fantasy.

Este projeto é feito por tarefas. Trabalhe **no modo Agent** e **não pare depois de ler arquivos**:
ler é só o começo. Uma resposta sua só termina quando a tarefa atual foi executada e verificada, ou
quando você registrou um bloqueio.

Em toda conversa:
1. Leia `C#FF1/LEIA-ME.md` e `C#FF1/docs/00_REGRAS.md`.
2. Abra `C#FF1/PROGRESSO.md`: sua tarefa é a PRIMEIRA linha com `[ ]`.
3. Abra o arquivo da fase indicado (`C#FF1/docs/fases/FASE_*.md`) e leia a seção inteira da tarefa.
4. Execute os passos na ordem (rode os comandos no terminal), rode a **Verificação**, marque `[x]`
   e escreva uma linha no Diário do `PROGRESSO.md`.
5. Diga ao usuário, em poucas linhas: qual tarefa fez, o resultado da verificação e qual é a próxima.
6. Travou (mesmo erro 3 vezes, ou a documentação não bate com a realidade)? Escreva em
   `C#FF1/BLOQUEIOS.md` e pare.

Regras principais (lista completa em `C#FF1/docs/00_REGRAS.md`):
- Nunca invente comportamento, endereço, constante ou nome.
- Faça só o que a tarefa pede. Não edite `C#FF1/dados/`, `C#FF1/referencia/`, `C#FF1/ferramentas/`
  nem os arquivos originais do jogo.
- Nunca marque tarefa sem rodar a verificação.
- Terminal = Windows PowerShell 5.1: sem `&&` (use `;`); caminhos com espaço entre aspas.
