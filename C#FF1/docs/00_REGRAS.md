# Regras obrigatórias

Estas regras valem para TODAS as tarefas. Se uma tarefa parecer contradizer uma regra, a regra vence;
registre a contradição em `BLOQUEIOS.md`.

## A. Fidelidade (a regra mais importante)

1. **Nunca invente comportamento.** Todo código C# do jogo vem de uma função do
   `referencia/GAME/*.c`. Se não está no C, não está no C#.
1a. **Recursos de PC autorizados em 2026-11-16.** Launcher, configurações, mapeamento de controles,
    opções de vídeo, gerenciamento de saves e transporte de entradas online são recursos externos ao
    jogo original. Eles podem existir em `FF1.App`/`FF1.Psx`, mas não podem inventar ou alterar regras,
    física, IA, dano, conteúdo ou lógica de `FF1.Game`. Se precisarem interceptar lógica do jogo, a
    função correspondente deve ser portada fielmente pela receita da fase 9.
2. **Nunca invente endereço, constante ou nome com "fonte".** Endereços e constantes são copiados
   exatamente. Um número errado quebra o jogo de forma silenciosa.
3. **Nome deduzido não é fato.** Se você acha que `FUN_80029a40` toca um som, escreva isso num
   comentário com `// ?` e acrescente em `NOMES_DEDUZIDOS.md`. **Não renomeie** o método.
4. **Não "simplifique" nem "modernize"** o código traduzido (não troque laços por LINQ, não crie
   classes, não junte funções). Fidelidade primeiro; refatoração só na fase 10.
4a. **Divergência entre documento e C de referência.** Se a tabela/assinatura de uma tarefa disser
    uma coisa e o `.c` de referência mostrar outra (tipo de retorno, parâmetros, valor devolvido em
   caso de erro), **o C vence**. Não é bloqueio: siga o C, escreva um comentário `// difere da fase: ...`
   no código e uma linha no Diário. Exceção: quando o `.c` é só um "stub" que salta para a BIOS ou
   usa `syscall` (não mostra a API real), siga o documento.
5. Os documentos antigos que falam de "cartas SWORD/HAT", "combate contra chefe", "Final Fantasy"
   eram invenções e foram apagados. Não os recrie.

## B. Escopo da tarefa

6. Faça **só** o que a tarefa pede. Não crie arquivos, pastas, projetos ou dependências extras.
   (Exceção autorizada pelo usuário em 2026-11-14: o pacote Python `pycparser`, usado pelo
   `ferramentas/traduzir.py`. Ver `docs/05_TRADUTOR.md`.
   Exceção autorizada pelo usuário em 2026-11-14: rodadas de funções em **paralelo**, cada sub-lote numa
   sessão própria com worktree e branch próprios, verificadas e juntadas no `main` no fim pela sessão
   coordenadora. Para isso foram criados `docs/06_LOTES_PARALELOS.md` (gestão da rodada) e a pasta
   `lotes/` (um relatório `subloteN.md` por sessão). Regras da rodada no `06_LOTES_PARALELOS.md`.)
7. Não altere `dados/`, `referencia/`, `ferramentas/` nem os arquivos originais do jogo
   (`game/`, `scripts/`, DLLs, `.exe`). Eles são entrada, não saída. Única exceção: quando uma
   tarefa mandar **criar um arquivo novo** em `ferramentas/` (a T8.9 faz isso) ou o usuário pedir
   (`desmontar.py`, `traduzir.py` e `conferir_traducao.py`, acrescentados a pedido do usuário em
   2026-11-14; `comparar_quadros.ps1` ganhou `-Lote`, cache da referência e execução em paralelo, também a
   pedido do usuário, em 2026-11-14; `comparar_nativo.ps1`, arquivo novo criado na T11.4 e registrado a
   pedido do usuário em 2026-11-19 — ver `docs/02_ARQUITETURA.md`, seção "Comparação de quadros"; na T11.6, também a pedido do
   usuário em 2026-11-19, `comparar_quadros.ps1` passou a enviar `--modo hibrido`, porque o padrão virou nativo).
8. Não apague nada fora de `C#FF1/src/` sem o usuário pedir.
9. Não instale pacotes NuGet além dos listados em `docs/02_ARQUITETURA.md`.

## C. Verificação

10. Toda tarefa tem uma seção **Verificação**. Rode-a. Se o resultado não for exatamente o
    esperado, a tarefa **não** está pronta.
11. `dotnet build` com **0 erros** é obrigatório ao fim de qualquer tarefa que mexa em `src/`.
12. Nunca marque `[x]` sem ter rodado a verificação. Nunca escreva "deve funcionar".
13. Não desative, apague ou "ajuste" um teste para ele passar. Conserte o código.

## D. Registro

14. Ao terminar uma tarefa: marque `[x]` no `PROGRESSO.md` e escreva uma linha no **Diário**
    (no fim do `PROGRESSO.md`): data, ID da tarefa, o que fez, resultado da verificação.
15. Fatos novos e **comprovados** (ex.: "0x800B4318 + 0x42 é a vida do personagem; prova:
    script de troféu") vão para `docs/01_FATOS_VERIFICADOS.md`, seção "Acrescentados durante o
    trabalho", sempre com a prova.
16. Travou? Escreva em `BLOQUEIOS.md`: tarefa, o que tentou, a mensagem de erro exata, e pare.

## E. Ambiente (Windows)

17. O terminal é **Windows PowerShell 5.1**: não existe `&&` (use `;`), use `Remove-Item -Recurse -Force`
    em vez de `rm -rf`, `Get-ChildItem` em vez de `ls -R`.
18. Caminhos com espaço precisam de aspas: `"D:\Games\Fighting Force Collection\C#FF1"`.
19. Python: sempre `python -I "caminho\do\script.py"` (o `-I` isola o Python de arquivos locais).
20. A raiz do projeto é `D:\Games\Fighting Force Collection`. Os comandos dos documentos assumem que
    o terminal está nela, a não ser que digam outra coisa. Para voltar a ela:
    `Set-Location "D:\Games\Fighting Force Collection"`.

## F. Estilo do código C#

21. Comentários e mensagens em **português**. Nomes de métodos do jogo: **o nome exato do Ghidra**
    (`FUN_80029a40`, `reset_game_vars`).
22. Todo método que corresponde a uma função do PS1 tem o atributo `[Ps1(0x8xxxxxxx)]` e a primeira
    linha do arquivo é `// PS1 0x8xxxxxxx  nome`.
23. Um arquivo `.cs` por função do jogo (fase 9). Arquivos de plataforma seguem a fase 7.
24. Arquivos sempre em **UTF-8**. (O porte antigo tinha arquivos UTF-16 que quebravam o build.)
25. Nada de `Console.WriteLine` espalhado: use `Log.Info/Aviso/Erro` (fase 4).
