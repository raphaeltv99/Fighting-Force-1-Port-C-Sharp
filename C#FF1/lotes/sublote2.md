# Sub-lote 2 — ordens 82–89 (rodada 1, 2026-11-14)

Branch `claude/sublote-2-ce02e9`. 8 funções do N00, todas puras (`PUREZA.tsv` = SIM).

| endereço | status final | conferidor no rascunho | achado só da revisão manual | achado só da verificação | decisões (REVISAR etc.) |
|---|---|---|---|---|---|
| `8003D370` (6560 B) | VERIFICADO | ERRO: 1 `REVISAR` (lvalue `FuncCall`) e 3 pares `acesso` (C:1716, 1735, 1743: leitura de 2 bytes sem par / escrita de 1 byte sem par) | nenhum erro de tradução | nenhum (1/1 igual) | 4 pedaços do Ghidra no lado esquerdo (`DAT_80094588._1_1_ = 8`, `._0_1_ = 5`, `DAT_800945cc._1_1_ = 2`, `._0_1_ = 2`) → `W8` no endereço + K, conferido no assembly (`sb` em 0x80094589 / 0x80094588 / 0x800945CD / 0x800945CC). Revisão em blocos: as 918 atribuições `DAT_x = valor` pareadas uma a uma com o C# (endereço, largura do cabeçalho, valor; script de pareamento) e todo o resto lido à mão (3 laços de tabela, `memset` 0x8006D31C, `brk_handler_car` = 0x8001FF08, `trg_handler_instoken` = 0x80030DBC) |
| `8003ED10` (316 B) | VERIFICADO | OK | nenhum | nenhum (1/1 igual) | — (50 `W32` de constantes; conferidas as decimais 150000, 75000, 25000, 10000) |
| `8003EECC` | VERIFICADO | OK | nenhum | nenhum (10/10 iguais) | — |
| `8003EF78` | VERIFICADO | OK | nenhum | nenhum (1/1 igual) | — |
| `8003F6EC` (304 B) | FEITO (não chamada) | OK | nenhum | não chamada (fase1 nem demo) | — (tabela `DAT_800802d0` de 2 bytes: escala `* 2` conferida) |
| `800406C4` (900 B) | VERIFICADO | ERRO: 1 `REVISAR` (operador vírgula) | nenhum erro de tradução | nenhum (10/10 iguais) | vírgula `(param_2 - 0x204U < 2) \|\| (puVar5 = puVar4, param_2 == 0x206)` → `bool bVirgula` com a atribuição só no ramo falso (curto-circuito); conferido no assembly (s0 é um registrador só). `(puVar5 + 0x1ffd1d84) * 0x38e38e39 >> 2` mantido como o tradutor gerou (= `(puVar5 - 0x800B89F0) / 36`, assembly 800409C8–800409FC), com comentário; `lh` de `DAT_800805a0` conferido (S16) |
| `80041894` | FEITO (não chamada) | OK | nenhum | não chamada (fase1 nem demo) | — |
| `80042820` | FEITO (não chamada) | OK | nenhum | não chamada (fase1 nem demo) | — |

## Verificação
- build: `dotnet build -c Release` 0 avisos, 0 erros; `fila.py conferir`: `CONFERÊNCIA OK` nas 8.
- conferidor depois da revisão: 7 funções OK; `8003D370` com **8 ERRO, todos falsos positivos** (ver propostas):
  os 4 pedaços `._K_1_` no lado esquerdo.
- verificador (`fase1.txt` 41400, até 10 chamadas):
  `8003D370` 1/1 iguais, `8003ED10` 1/1, `8003EECC` 10/10, `8003EF78` 1/1, `800406C4` 10/10 (0 diferentes em
  todas) → `VERIFICADO`. `8003F6EC`, `80041894`, `80042820`: 0 chamadas em `fase1.txt` 41400 e em `demo.txt` 20000
  (o demo rodou até "Fim: 20000 quadros") → ficam `FEITO`.
- comparar_quadros -Lote:
  `fase1.txt` 41400: **IGUAIS** (41400 quadros); `reset.txt` 29000: **IGUAIS** (29000 quadros), com as 8 ligadas
  (rodado com `TMP`/`TEMP` próprios, ver proposta 3; referência gerada sem cache).

## Achados para o tradutor/conferidor (proposta de regra)
1. **Conferidor, falso positivo (pedaço como destino):** `DAT_x._K_1_ = v` vira `__PEDACO_K_1(DAT_x)` e o
   conferidor visita o argumento como **leitura** do global (largura do cabeçalho, 2 bytes) e não registra a
   **escrita** de 1 byte em `DAT_x + K`. Resultado: "1 leitura do C sem par" + "1 escrita do C# sem par" por
   pedaço (8 ERRO em `8003D370`). Proposta: no lado esquerdo de uma atribuição, `__PEDACO_K_N(DAT_x)` = escrita
   de N bytes em `x + K` (e no lado direito, leitura de N bytes em `x + K`), conferida contra o assembly.
2. **Tradutor:** o mesmo padrão (pedaço de global com endereço fixo como destino) pode ser traduzido sozinho:
   `W8/W16(0x<x+K>, v)` quando o assembly tem um `sb`/`sh` exatamente em `x + K`; hoje vira `REVISAR: lvalue
   não tratado: FuncCall`.
3. **`comparar_quadros.ps1` em paralelo (ferramenta, não tradução):** a pasta de trabalho é fixa
   (`GetTempPath()\ff1_comparar_quadros\ref1`, …) e é apagada no começo de cada execução. Com várias
   trabalhadoras rodando `-Lote` ao mesmo tempo, a minha primeira execução falhou ("erro.log está sendo usado
   por outro processo"); se o `Remove-Item` não falhar, uma sessão pode apagar ou ler o `hash.txt` da outra.
   Rodei com `$env:TMP`/`$env:TEMP` apontando para uma pasta própria (cache próprio). Proposta: pasta de
   trabalho por worktree (ex.: incluir um hash do caminho do repositório no nome) ou parâmetro `-Pasta`.
   Aviso deixado também na pasta de notas da rodada.
4. O idioma `(int)(p + 0x1ffd1d84) * 0x38e38e39 >> 2` (`800406C4`) é a divisão exata por 36 de uma diferença
   de ponteiros (`(p - 0x800B89F0) / 36`). O tradutor acertou (conta em 32 bits); o conferidor não marca nada.
   Sugestão: o tradutor pode pôr um comentário automático ao reconhecer `* 0x38e38e39`/`* 0x...` seguido de
   `>>` sobre ponteiro (não é divisão no C#, não precisa de bloqueio: não há divisor).

## Nomes deduzidos e fatos (para NOMES_DEDUZIDOS / 01_FATOS)
- `FUN_8003d370` // ? preenche as tabelas de ponteiros de função em 0x80097408 (0x399 entradas, padrão
  `FUN_8002a0c4`) e 0x800BB9B0 (0x121 entradas, padrão `LAB_80032ed8`), entre elas `brk_handler_car` em
  0x80094068 e `trg_handler_instoken` em 0x8009CCFC; e zera/inicializa 0x80094578 (0x57 bytes). Parece a
  inicialização das tabelas de tratadores (despacho por tipo de objeto). Dedução, não fato.
- `FUN_8003ef78` // ? instala 6 ponteiros de função (0x800BC430, 0x800BC598, 0x800BC514, 0x800BCBAC,
  0x800BCBB0, 0x800979A4) e `DAT_800a755e = 0xfb6b`. Dedução.
- `800406C4`: registros de 36 bytes (0x24) a partir de 0x800B89F0 (o índice é `(p - 0x800B89F0) / 36`; os
  parâmetros andam de `-9` em `-9` palavras = 36 bytes). Fato do assembly (800409C8–800409FC), sem nome.

## Bloqueios
Nenhum.
