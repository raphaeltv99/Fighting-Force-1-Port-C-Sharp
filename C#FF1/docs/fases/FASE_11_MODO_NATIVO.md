# Fase 11 — Modo nativo

## Objetivo

Executar Fighting Force 1 começando diretamente em `Jogo.main()`, sem interpretar instruções MIPS
durante o jogo. O `GAME.EXE` continua sendo carregado somente como fonte dos dados e tabelas originais
na RAM emulada. O modo híbrido e o verificador MIPS permanecem disponíveis como referência até o
fechamento desta fase.

O modo nativo é **estrito**: qualquer chamada sem implementação C# deve encerrar a execução informando
o endereço PS1. Não existe fallback silencioso para o interpretador.

## T11.1 — Fundação e diagnóstico estrito

1. Manter `--modo hibrido` inalterado.
2. Em `--modo nativo`, carregar o `GAME.EXE` para popular código, dados e tabelas na RAM.
3. Reproduzir o startup comprovado em `8006CD64_start`/`8006CD88_stup1`:
   - zerar `[0x80093F40, 0x800C0D68)`;
   - usar SP `0x80200000`, GP `0x8008D48C` e FP igual ao SP;
   - entrar diretamente em `Jogo.main()`.
4. Desativar `Despacho.ChamarOriginal`; uma chamada sem C# deve lançar erro com o endereço.
5. Rejeitar no modo nativo as opções exclusivas de comparação híbrida
   (`--sem-csharp-do-jogo`, `--ligar-somente`, `--verificar` e `--verificar-feitas`).
6. Adicionar testes para o despacho estrito e para a inicialização do startup nativo.

**Verificação:** build Release sem erros/avisos; suíte sem falhas; `--modo hibrido --sem-janela
--quadros 1` termina normalmente; `--modo nativo --sem-janela --quadros 1` entra no C# e, enquanto
existirem pontes MIPS, para no primeiro endereço ausente com diagnóstico explícito.

## T11.2 — Fechar entradas internas e callbacks do bootstrap

Executar o modo nativo estrito desde `Jogo.main()` e resolver, na ordem em que aparecem, as entradas
internas e callbacks ausentes antes da primeira ponte SPU. Cada entrada precisa de prova no C/MIPS e
teste dirigido. A primeira já identificada é `0x8006467C`, callback de VSync registrada por
`FUN_8005748c`; o MIPS é `jr ra; addu v0,zero,zero`. Pronto quando o bootstrap alcança uma das 15
pontes `Spu*` conhecidas sem tentar executar outro endereço MIPS.

**Resultado:** a única entrada encontrada antes das pontes foi `0x8006467C`. Após registrá-la, o modo
nativo atravessa o bootstrap inicial e para estritamente em `SpuInit` (`0x8007676C`).

## T11.3 — Remover as pontes MIPS da SPU

Portar ou substituir fielmente por HLE as 15 rotinas listadas em `PsyQ.SpuPontes.cs`, usando o C/MIPS
de referência e o hardware SPU já emulado. Cada rotina precisa de teste diferencial antes da remoção da
ponte. Depois das pontes, continuar resolvendo callbacks de eventos, cartão, GPU e áudio que o roteiro
alcançar. Pronto quando 3.000 quadros do título não tentam chamar MIPS.

## T11.4 — Comparador nativo e smoke tests

Estender a comparação para selecionar `--modo nativo`, preservando a referência MIPS pura. Validar
300, 3.000 e 20.000 quadros e registrar o primeiro quadro divergente sempre que houver correção.

**Resultado:** criado `ferramentas/comparar_nativo.ps1` (arquivo novo; `comparar_quadros.ps1` ficou
inalterado), que compara `--modo nativo` com a mesma referência MIPS pura e o mesmo cache. Paradas
encontradas e corrigidas, na ordem: quadro 3929 (`0x8002DA0C`), quadro 5151 (`0x80030D04`) e quadro
15235 (`0x80050798`). Os dois primeiros eram rótulos internos gravados como callbacks; foram portadas
as 55 entradas desse tipo encontradas no C de referência (`EntradasInternas.cs`, teste MIPS=C# com 400
estados por entrada). `0x80050798` é uma função inteira de 1.328 bytes (tela de escolha de personagem)
que o Ghidra não criou; o C foi gerado num projeto Ghidra aberto só para leitura e conferido com o MIPS.

## T11.5 — Roteiros longos

Validar em modo nativo `fase1.txt` (41.400), `reset.txt` (29.000) e `demo.txt` (20.000), todos iguais à
referência. O reset precisa confirmar a semântica nativa de `setjmp`/`longjmp` sem executar MIPS.

**Resultado:** com `comparar_nativo.ps1`, `fase1.txt` 41400/41400, `reset.txt` 29000/29000 e `demo.txt`
20000/20000 IGUAIS, sem nenhuma correção de código. No reset, `FUN_8005f5ac` lança
`SaltoLongoException(0x80094298)` e a `main` em C# a captura (semântica do `setjmp` já preservada na RAM);
a captura de tela nativa no quadro 28980 mostra a tela de título.

## T11.6 — Tornar o nativo o modo padrão

Somente após T11.5: mudar o padrão do launcher/CLI para nativo, manter o híbrido como diagnóstico,
atualizar arquitetura e documentação, executar a suíte completa e repetir os três roteiros longos.

**Resultado:** `FF1.App` e launcher rodam no nativo por padrão; o híbrido fica em `--modo hibrido` (as opções
exclusivas dele são recusadas sem isso, com a dica). `comparar_quadros.ps1` passou a enviar `--modo hibrido`
(autorizado pelo usuário). Suíte 8577/8577; nativo × referência: fase1 41400, reset 29000 e demo 20000
IGUAIS; híbrido `-Lote`: fase1 41400 e reset 29000 IGUAIS.

