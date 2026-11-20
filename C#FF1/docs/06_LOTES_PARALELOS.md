# Rodadas de funções em paralelo (fase 9)

> **Pausado em 2026-11-16:** não abra novas micro-rodadas automaticamente. Este procedimento será
> reutilizado somente quando uma tarefa posterior identificar um conjunto concreto de funções que
> precisa ser portado sob demanda.

Autorizado pelo usuário em 2026-11-14 (regra 6 do `00_REGRAS.md`). Este documento gerencia uma rodada:
quais funções, que sessão faz cada uma, em que estado estão, o que se achou e como juntar no fim.
**Só a sessão coordenadora edita este arquivo.** As trabalhadoras escrevem em `lotes/subloteN.md`.

Nada da qualidade muda: cada função passa pela receita inteira da `FASE_9` e da seção 4 do
`05_TRADUTOR` (inclusive a **revisão manual completa**, que só muda com confirmação do usuário; ver
`05_TRADUTOR`, seção 9). O paralelo só troca "uma função depois da outra" por "cinco faixas ao mesmo
tempo, juntadas e verificadas juntas no fim".

## Fluxo vigente — micro-rodadas (2026-11-15)

O lote inicial de 100 funções ficou grande demais para coordenar e demorou para produzir integrações
úteis. A partir de agora, use **micro-rodadas de 16 a 30 funções**, distribuídas entre até três sessões
trabalhadoras e uma coordenadora:

1. A coordenadora seleciona a faixa e balanceia **4 a 10 funções por trabalhadora**, considerando bytes e
   complexidade. Funções acima de 1500 bytes ficam isoladas ou acompanhadas apenas de funções pequenas.
2. Só a coordenadora altera `FILA_DE_FUNCOES.tsv`, `BLOQUEIOS.md`, `PROGRESSO.md` e este documento. A
   trabalhadora entrega somente os `.cs` da sua faixa e `lotes/subloteN.md`; pode executar
   `fila.py conferir`, que é somente leitura.
3. Cada trabalhadora faz tradução, conferidor, revisão manual e build. Não executa
   `comparar_quadros.ps1`: o script usa uma pasta temporária compartilhada e duas instâncias podem colidir.
4. A coordenadora revisa e integra entregas pequenas assim que chegam, atualiza a fila com `fila.py
   concluir`/`verificado` e roda os testes longos **uma vez por micro-rodada**, já com tudo integrado:
   verificador de 41400 quadros, `demo.txt` para não chamadas, uma comparação curta e
   `comparar_quadros.ps1 -Lote`.
5. Uma nova micro-rodada só é preparada depois de a anterior compilar, passar no conferidor e produzir
   `IGUAIS` nos dois roteiros do `-Lote`. Não se acumula outra faixa de 100 funções em andamento.

Este fluxo substitui as regras de tamanho, propriedade da fila e testes longos por trabalhadora descritas
na Rodada 1 abaixo. As exigências de fidelidade e revisão continuam inalteradas.

---

## Rodada 1 (2026-11-14) — N00, ordens 74–174 (100 funções)

Pedido do usuário: as próximas 100 funções `PENDENTE` do N00 (a primeira é `0x8002D5D4`, ordem 74;
a ordem 126, `80056ECC`, já estava VERIFICADO e fica de fora), rodando em paralelo e verificando depois.

**Divisão.** Faixas **contínuas** da fila. A sugestão era 4 × 25, mas 4 × 25 punha 22 188 dos 34 364
bytes no sub-lote 1 (as duas maiores do N00, `8003BB1C` com 6228 bytes e `8003D370` com 6560, e mais
três acima de 1300). Por isso são **5 sub-lotes balanceados por bytes**: cada uma das duas gigantes fica
numa sessão, as três de ~1,5 KB na terceira, e as 75 pequenas em duas faixas de ~6 KB.

| sub-lote | ordens | funções | bytes | sessão | branch | status |
|---|---|---|---|---|---|---|
| 1 | 74–81 | 8 | 7652 | `sublote-1` | incorporado na `main` em versões corrigidas | VERIFICADO |
| 2 | 82–89 | 8 | 8624 | `sublote-2` | `claude/sublote-2-ce02e9` | VERIFICADO (`d7d74c8`) |
| 3 | 90–98 | 9 | 5912 | `sublote-3` | `claude/sublote-3-f0d5f7` | VERIFICADO (`ba839db`) |
| 4 | 99–136 (sem 126) | 37 | 5532 | `sublote-4` | não iniciado | CANCELADO; volta à fila |
| 5 | 137–174 | 38 | 6644 | `sublote-5` | não iniciado | CANCELADO; volta à fila |

Os sub-lotes 4 e 5 não foram iniciados. Suas funções permanecem `PENDENTE` e serão distribuídas em
micro-rodadas futuras.

Status do sub-lote: `PREPARADO` → `EM ANDAMENTO` → `ENTREGUE` (commit no branch) → `CONFERIDO`
(coordenadora leu o relatório e o diff) → `JUNTADO` (merge no `main` com confirmação do usuário) →
`VERIFICADO` (verificação do fim da rodada passou).

Coluna "atenção" (gerada do `.c`, só uma pista; a revisão manual é que vale): `>300 B` e `grande`
(> 1500 bytes: leia "Funções grandes" na `FASE_9`), `goto`, `code*` (chamada por ponteiro: confira
`a3`, seção 7 do `05_TRADUTOR`), `switch`, `div?` (tem `/` ou `%`: seção 8 do `05_TRADUTOR`). Pura =
coluna do `PUREZA.tsv` (SIM → verificador; NAO → só `comparar_quadros`).

### Sub-lote 1 — ordens 74–81 (8 funções, 7652 bytes)

| ordem | endereço | nome | bytes | pura | atenção | status | achados |
|---|---|---|---|---|---|---|---|
| 74 | `8002D5D4` | FUN_8002d5d4 | 164 | SIM |  | PENDENTE | |
| 75 | `8002E7F0` | FUN_8002e7f0 | 128 | SIM |  | PENDENTE | |
| 76 | `8002ED7C` | FUN_8002ed7c | 176 | SIM |  | PENDENTE | |
| 77 | `80030F44` | FUN_80030f44 | 104 | SIM |  | PENDENTE | |
| 78 | `80030FAC` | FUN_80030fac | 96 | SIM |  | PENDENTE | |
| 79 | `80034244` | FUN_80034244 | 748 | SIM | >300 B | PENDENTE | |
| 80 | `8003B774` | FUN_8003b774 | 8 | SIM |  | PENDENTE | |
| 81 | `8003BB1C` | FUN_8003bb1c | 6228 | SIM | >300 B, grande | PENDENTE | |

### Sub-lote 2 — ordens 82–89 (8 funções, 8624 bytes)

| ordem | endereço | nome | bytes | pura | atenção | status | achados |
|---|---|---|---|---|---|---|---|
| 82 | `8003D370` | FUN_8003d370 | 6560 | SIM | >300 B, grande | PENDENTE | |
| 83 | `8003ED10` | FUN_8003ed10 | 316 | SIM | >300 B | PENDENTE | |
| 84 | `8003EECC` | FUN_8003eecc | 164 | SIM |  | PENDENTE | |
| 85 | `8003EF78` | FUN_8003ef78 | 116 | SIM |  | PENDENTE | |
| 86 | `8003F6EC` | FUN_8003f6ec | 304 | SIM | >300 B | PENDENTE | |
| 87 | `800406C4` | FUN_800406c4 | 900 | SIM | >300 B | PENDENTE | |
| 88 | `80041894` | FUN_80041894 | 224 | SIM |  | PENDENTE | |
| 89 | `80042820` | FUN_80042820 | 40 | SIM |  | PENDENTE | |

### Sub-lote 3 — ordens 90–98 (9 funções, 5912 bytes)

| ordem | endereço | nome | bytes | pura | atenção | status | achados |
|---|---|---|---|---|---|---|---|
| 90 | `8004348C` | FUN_8004348c | 148 | SIM |  | PENDENTE | |
| 91 | `80044D88` | FUN_80044d88 | 8 | SIM |  | PENDENTE | |
| 92 | `80044D90` | FUN_80044d90 | 872 | SIM | >300 B, div? | PENDENTE | |
| 93 | `800456CC` | FUN_800456cc | 1304 | SIM | >300 B | PENDENTE | |
| 94 | `80045BE4` | FUN_80045be4 | 1632 | SIM | >300 B, grande | PENDENTE | |
| 95 | `80046244` | FUN_80046244 | 1552 | SIM | >300 B, grande | PENDENTE | |
| 96 | `800472A8` | FUN_800472a8 | 132 | SIM |  | PENDENTE | |
| 97 | `8004732C` | FUN_8004732c | 132 | SIM |  | PENDENTE | |
| 98 | `800473B0` | FUN_800473b0 | 132 | SIM |  | PENDENTE | |

### Sub-lote 4 — ordens 99–136 (37 funções, 5532 bytes)

| ordem | endereço | nome | bytes | pura | atenção | status | achados |
|---|---|---|---|---|---|---|---|
| 99 | `80047434` | FUN_80047434 | 132 | SIM |  | PENDENTE | |
| 100 | `800474B8` | FUN_800474b8 | 328 | SIM | >300 B | PENDENTE | |
| 101 | `8004799C` | FUN_8004799c | 164 | SIM |  | PENDENTE | |
| 102 | `80047A40` | FUN_80047a40 | 128 | SIM |  | PENDENTE | |
| 103 | `80048844` | FUN_80048844 | 288 | SIM |  | PENDENTE | |
| 104 | `80048964` | FUN_80048964 | 56 | SIM |  | PENDENTE | |
| 105 | `8004899C` | FUN_8004899c | 88 | SIM |  | PENDENTE | |
| 106 | `80048CFC` | FUN_80048cfc | 192 | SIM |  | PENDENTE | |
| 107 | `80049B78` | FUN_80049b78 | 568 | SIM | >300 B | PENDENTE | |
| 108 | `8004BE28` | FUN_8004be28 | 92 | SIM |  | PENDENTE | |
| 109 | `8004C464` | FUN_8004c464 | 64 | SIM |  | PENDENTE | |
| 110 | `8004C4A4` | FUN_8004c4a4 | 52 | SIM |  | PENDENTE | |
| 111 | `8004C9B0` | FUN_8004c9b0 | 316 | SIM | >300 B, goto | PENDENTE | |
| 112 | `8004F4B8` | FUN_8004f4b8 | 64 | SIM |  | PENDENTE | |
| 113 | `8004F520` | FUN_8004f520 | 388 | SIM | >300 B | PENDENTE | |
| 114 | `8004F980` | FUN_8004f980 | 144 | SIM |  | PENDENTE | |
| 115 | `80051E14` | FUN_80051e14 | 60 | SIM |  | PENDENTE | |
| 116 | `8005205C` | FUN_8005205c | 80 | SIM |  | PENDENTE | |
| 117 | `800526F0` | FUN_800526f0 | 64 | SIM |  | PENDENTE | |
| 118 | `80052744` | FUN_80052744 | 20 | SIM |  | PENDENTE | |
| 119 | `80052758` | FUN_80052758 | 288 | SIM |  | PENDENTE | |
| 120 | `80054B44` | FUN_80054b44 | 132 | SIM |  | PENDENTE | |
| 121 | `80054BC8` | FUN_80054bc8 | 200 | SIM |  | PENDENTE | |
| 122 | `80056640` | FUN_80056640 | 48 | SIM |  | PENDENTE | |
| 123 | `800569DC` | FUN_800569dc | 60 | NAO |  | PENDENTE | |
| 124 | `80056B78` | FUN_80056b78 | 40 | NAO |  | PENDENTE | |
| 125 | `80056BA0` | FUN_80056ba0 | 40 | NAO |  | PENDENTE | |
| 127 | `8005717C` | FUN_8005717c | 516 | NAO | >300 B | PENDENTE | |
| 128 | `80057380` | FUN_80057380 | 40 | NAO |  | PENDENTE | |
| 129 | `800573A8` | FUN_800573a8 | 220 | SIM |  | PENDENTE | |
| 130 | `800575F8` | FUN_800575f8 | 56 | SIM |  | PENDENTE | |
| 131 | `80057700` | FUN_80057700 | 136 | SIM | div? | PENDENTE | |
| 132 | `80057CA4` | FUN_80057ca4 | 64 | SIM |  | PENDENTE | |
| 133 | `800580AC` | FUN_800580ac | 144 | SIM |  | PENDENTE | |
| 134 | `8005813C` | FUN_8005813c | 108 | SIM |  | PENDENTE | |
| 135 | `800581A8` | FUN_800581a8 | 144 | SIM |  | PENDENTE | |
| 136 | `800582DC` | FUN_800582dc | 8 | SIM |  | PENDENTE | |

### Sub-lote 5 — ordens 137–174 (38 funções, 6644 bytes)

| ordem | endereço | nome | bytes | pura | atenção | status | achados |
|---|---|---|---|---|---|---|---|
| 137 | `800582E4` | FUN_800582e4 | 144 | SIM |  | PENDENTE | |
| 138 | `80058374` | FUN_80058374 | 432 | SIM | >300 B | PENDENTE | |
| 139 | `80058524` | FUN_80058524 | 256 | SIM |  | PENDENTE | |
| 140 | `8005862C` | FUN_8005862c | 8 | SIM |  | PENDENTE | |
| 141 | `8005E138` | FUN_8005e138 | 8 | SIM |  | PENDENTE | |
| 142 | `8005E9E8` | refresh_score | 680 | SIM | >300 B, div? | PENDENTE | |
| 143 | `8005F050` | FUN_8005f050 | 8 | SIM |  | PENDENTE | |
| 144 | `8005F0C8` | FUN_8005f0c8 | 16 | SIM |  | PENDENTE | |
| 145 | `8005F0D8` | FUN_8005f0d8 | 144 | SIM |  | PENDENTE | |
| 146 | `8005F214` | FUN_8005f214 | 32 | SIM |  | PENDENTE | |
| 147 | `8005F234` | FUN_8005f234 | 8 | SIM |  | PENDENTE | |
| 148 | `8005F558` | get_pad_data_nt | 84 | SIM |  | PENDENTE | |
| 149 | `8005F8F0` | FUN_8005f8f0 | 360 | SIM | >300 B | PENDENTE | |
| 150 | `8005FA58` | FUN_8005fa58 | 168 | SIM |  | PENDENTE | |
| 151 | `8005FB00` | FUN_8005fb00 | 60 | SIM |  | PENDENTE | |
| 152 | `80061120` | FUN_80061120 | 32 | NAO |  | PENDENTE | |
| 153 | `80061E0C` | FUN_80061e0c | 96 | SIM | div? | PENDENTE | |
| 154 | `80064150` | FUN_80064150 | 560 | SIM | >300 B, div? | PENDENTE | |
| 155 | `800645E8` | FUN_800645e8 | 48 | NAO |  | PENDENTE | |
| 156 | `80064620` | FUN_80064620 | 8 | SIM |  | PENDENTE | |
| 157 | `80064684` | FUN_80064684 | 152 | SIM |  | PENDENTE | |
| 158 | `80066ABC` | FUN_80066abc | 16 | SIM |  | PENDENTE | |
| 159 | `80066E4C` | FUN_80066e4c | 168 | SIM |  | PENDENTE | |
| 160 | `80066EF4` | FUN_80066ef4 | 532 | SIM | >300 B | PENDENTE | |
| 161 | `80067640` | FUN_80067640 | 48 | NAO |  | PENDENTE | |
| 162 | `80067670` | FUN_80067670 | 180 | NAO |  | PENDENTE | |
| 163 | `80067724` | FUN_80067724 | 52 | NAO |  | PENDENTE | |
| 164 | `80067758` | FUN_80067758 | 72 | NAO |  | PENDENTE | |
| 165 | `800677A0` | FUN_800677a0 | 128 | NAO |  | PENDENTE | |
| 166 | `80067940` | FUN_80067940 | 588 | NAO | >300 B | PENDENTE | |
| 167 | `80067BAC` | FUN_80067bac | 216 | SIM |  | PENDENTE | |
| 168 | `80067C84` | FUN_80067c84 | 184 | SIM |  | PENDENTE | |
| 169 | `80067D3C` | FUN_80067d3c | 228 | SIM |  | PENDENTE | |
| 170 | `8006A0F8` | FUN_8006a0f8 | 8 | SIM |  | PENDENTE | |
| 171 | `8006A50C` | FUN_8006a50c | 172 | NAO |  | PENDENTE | |
| 172 | `8006AA70` | FUN_8006aa70 | 272 | SIM |  | PENDENTE | |
| 173 | `8006B050` | FUN_8006b050 | 376 | NAO | >300 B | PENDENTE | |
| 174 | `8006B1C8` | FUN_8006b1c8 | 100 | NAO |  | PENDENTE | |

---

## Regras da rodada (valem para toda sessão trabalhadora)

1. **Só as suas funções.** Trabalhe pelo endereço, na ordem da sua tabela. Não use `fila.py proxima`
   (ele aponta a primeira pendente da fila inteira, que pode ser de outro sub-lote).
2. **Receita completa por função** (`FASE_9` + seção 4 do `05_TRADUTOR`): `traduzir.py` →
   `conferir_traducao.py` no rascunho (modo sombra: **anote** o que ele aponta antes de revisar) →
   resolva cada `#error REVISAR` → **revisão manual completa** do `.cs` contra o `.c` (lista da seção 13
   do doc 03) → `dotnet build` com **0 avisos e 0 erros** → `fila.py conferir` (`CONFERÊNCIA OK`) →
   `conferir_traducao.py` de novo (0 ERRO) → `fila.py concluir`.
3. **Atenção especial** (achados do lote 5, `05_TRADUTOR` 9.2): funções acima de ~300 bytes, com operador
   vírgula ou `goto` para dentro de bloco; estrutura na pilha (`local_N` vizinhas de uma com `&`); escala de
   global fora do cabeçalho ou com nome de `Enderecos.cs` (confira no assembly com
   `desmontar.py <END> --acessos`); chamada por ponteiro com registrador `aK` escrito além dos argumentos
   do C; `undefinedN` comparado com negativo; divisão com divisor que pode ser 0 (seção 8 → bloqueio).
4. **Não edite** `ferramentas/`, `docs/`, `PROGRESSO.md`, `NOMES_DEDUZIDOS.md`, `01_FATOS`, `dados/`,
   `referencia/`. Nome deduzido, fato novo, achado e proposta de regra vão para `lotes/subloteN.md`
   (a coordenadora repassa). Pode mexer em: os `.cs` das suas funções, `FILA_DE_FUNCOES.tsv` e
   `BLOQUEIOS.md` (só por `fila.py`), `lotes/subloteN.md` e, se for indispensável, `Enderecos.cs`
   (diga no relatório).
5. **Travou** (mesmo erro 3 vezes, ou o `.c` tem `in_at`/`extraout_at`/`halt_baddata`/`DECOMPILE FAILED`,
   ou divisão que pode dividir por 0): `fila.py bloquear <END> "motivo"` e siga para a próxima.
6. **Verificação no fim do sub-lote** (no próprio worktree, com todas as suas funções ligadas):
   - puras: verificador com `fase1.txt` 41400 quadros e até 10 chamadas; as não chamadas, de novo com
     `demo.txt` 20000; `iguais ≥ 1` e `diferentes = 0` → `fila.py verificado`;
   - `comparar_quadros.ps1 -Lote` → tem que dar `IGUAIS` nos dois roteiros. Diferente → bisseção com
     `-Quadros N -Ligar LISTA` até achar a função; corrija e rode tudo de novo;
   - impuras: `VERIFICADO` só com `-Lote` `IGUAIS` e se forem chamadas nos roteiros; não chamadas em
     `fase1.txt` 41400 nem `demo.txt` 20000 ficam `FEITO` (como no lote 5).
7. **Commit só no próprio branch**, mensagem `fase 9, T9.1: sublote N (...)` terminando com a linha
   `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`. Não faça merge, push, rebase nem troque de branch.
8. **Relatório**: `lotes/subloteN.md` (modelo abaixo) e o mesmo resumo no fim da última mensagem da sessão.

### Preparar o worktree (uma vez, antes da primeira função)

O Git não guarda `dados/`, `referencia/` nem os roteiros (são do jogo comercial). No worktree, ligue-os à
pasta principal com **junções** (não copie: `dados/` tem o CD inteiro). PowerShell, na raiz do worktree
(a pasta que tem `AGENTS.md`):
```powershell
$p = "D:\Games\Fighting Force Collection\C#FF1"
New-Item -ItemType Junction -Path "C#FF1\dados" -Target "$p\dados"
New-Item -ItemType Junction -Path "C#FF1\referencia" -Target "$p\referencia"
New-Item -ItemType Directory -Force "C#FF1\roteiros" | Out-Null
Copy-Item "$p\roteiros\fase1.txt","$p\roteiros\reset.txt","$p\roteiros\demo.txt" "C#FF1\roteiros\"
```
**No fim (depois do commit), desfaça as junções só com** `cmd /c rmdir "C#FF1\dados"` e
`cmd /c rmdir "C#FF1\referencia"`. **Nunca** `Remove-Item` numa junção: no PowerShell 5.1 ele pode
apagar o conteúdo da pasta principal. As junções e os roteiros estão no `.gitignore`.

### Comandos da verificação (na raiz do worktree)

```powershell
Set-Location "C#FF1\src"
dotnet build -c Release
dotnet run --project FF1.App -c Release --no-build -- --modo hibrido --sem-janela --entrada ..\roteiros\fase1.txt --quadros 41400 --verificar END1,END2,... --max-verificacoes 10
# leia verificacao_resultado.tsv; as não chamadas: --entrada ..\roteiros\demo.txt --quadros 20000
Set-Location ..\..
powershell -ExecutionPolicy Bypass -File "C#FF1\ferramentas\comparar_quadros.ps1" -Lote
```
Rode os comandos longos em segundo plano. A referência do `-Lote` fica em cache em `%TEMP%` (a chave inclui
as DLL; cada worktree pode gerar a sua). Cinco sessões rodam ao mesmo tempo numa máquina de 12 núcleos:
espere mais que os ~3,5 min de costume.

### Modelo do `lotes/subloteN.md`

```markdown
# Sub-lote N — ordens A–B (rodada 1, 2026-11-14)

| endereço | status final | conferidor no rascunho | achado só da revisão manual | achado só da verificação | decisões (REVISAR etc.) |
|---|---|---|---|---|---|

## Verificação
- build: ... ; conferidor depois da revisão: ... ERRO
- verificador (fase1.txt 41400 / demo.txt 20000): iguais/diferentes por função
- comparar_quadros -Lote: fase1.txt ... / reset.txt ...

## Achados para o tradutor/conferidor (proposta de regra)
## Nomes deduzidos e fatos (para NOMES_DEDUZIDOS / 01_FATOS)
## Bloqueios
```

---

## Receita do fim da rodada (sessão coordenadora)

1. **Conferir cada entrega:** ler `lotes/subloteN.md` e o diff do branch
   (`git diff --stat main...refs/heads/<branch>`): só arquivos permitidos (regra 4), um `.cs` por função
   concluída, linhas da fila só da própria faixa. Sub-lote → `CONFERIDO`.
2. **Pedir ao usuário a confirmação do merge, branch por branch** (`refs/heads/...`). Sem confirmação, não
   junta. Conflitos esperados: `FILA_DE_FUNCOES.tsv` (cada branch muda só as linhas da sua faixa: fique
   com a linha do branch dono da faixa) e `BLOQUEIOS.md` (acréscimos: mantenha os dois).
3. **Depois do merge, no `main`, com TUDO ligado:**
   - `dotnet build` com 0 avisos e 0 erros;
   - `fila.py conferir` em cada uma das 100 → `CONFERÊNCIA OK`;
   - `conferir_traducao.py --feitas` → 0 ERRO;
   - `comparar_quadros.ps1 -Lote` → `IGUAIS` nos dois roteiros;
   - verificador nas puras da rodada (`fase1.txt` 41400, até 10 chamadas; `demo.txt` 20000 nas não chamadas);
   - `dotnet test`.
   Diferença → bisseção com `comparar_quadros.ps1 -Quadros N -Ligar LISTA` (metade das funções da rodada
   de cada vez) até achar a função; corrigir no `main` e rodar tudo de novo.
4. **Achados → ferramentas** (só a coordenadora mexe em `ferramentas/`): cada achado exclusivo (da
   revisão manual ou da verificação) vira correção no `traduzir.py` e regra no `conferir_traducao.py`;
   validar com `--feitas` (0 ERRO) e com o erro plantado numa **cópia** do `.cs` (tem que ser acusado).
   Registrar nas seções 7 e 9.2 do `05_TRADUTOR` e na tabela de achados abaixo.
5. Atualizar as tabelas deste documento, uma linha no Diário do `PROGRESSO.md`, commit no padrão.

---

## Registro de achados

Um achado é qualquer erro de tradução encontrado (ou falso positivo do conferidor). "Quem achou":
`conferidor` (já apontado no rascunho), `revisão` (só a revisão manual), `verificação` (só verificador ou
`comparar_quadros`). Achado de `revisão` ou `verificação` vira regra (receita do fim, passo 4).

| # | sub-lote | função | achado | quem achou | vira regra? | aplicado em |
|---|---|---|---|---|---|---|
| 1 | 1 | `80030FAC` | **falso positivo do conferidor**: o `.c` tem os artefatos `register0x00000008`/`ram0x8008e538` (gp+0x10AC) e não mostra os acessos; o assembly faz `lw`/`sw` de 32 bits em `0x8008E538`. O C# certo (`U32`/`W32`) dá CONFERÊNCIA OK, mas o conferidor acusa "leitura/escrita do C# sem par no C". Decisão da coordenadora: concluir normalmente (opção A), com um comentário no `.cs` | trabalhadora | sim (conferidor: artefato `registerN`/`ramX` como acesso de 32 bits) | |
| 2 | 2 | `8003D370` | falso positivo do conferidor: pedaço `DAT_x._K_1_ = v` como destino é visto como leitura de 2 bytes e a escrita de 1 byte em `x+K` não é registrada (8 ERRO); C# `W8(x+K)` conferido nos `sb` do assembly | trabalhadora | sim (conferidor e tradutor: pedaço como destino → `W8/W16(x+K)`) | |
| 3 | 2 | (ferramenta) | `comparar_quadros.ps1` usa pasta de trabalho fixa em `%TEMP%` e a apaga no começo: `-Lote` em várias sessões ao mesmo tempo se atrapalham ("erro.log em uso"). Contorno: `$env:TMP`/`$env:TEMP` próprios | verificação | sim (pasta por worktree ou `-Pasta`) | |
| 4 | 3 | `80044D90` | rascunho não compila (CS0221): `(uint)(unchecked((int)0x800802D0u)) + uVar` em contexto constante | revisão (compilador) | sim (tradutor: com operando `uint`, emitir `0x8…u + uVar`) | |
| 5 | 3 | `80045BE4` | falso positivo do conferidor: `uRam800af310` (leitura de endereço fixo sem `DAT_`) resolvido como `U32(0x800AF310)` (`lw` no assembly) acusa "leitura do C# sem par" | trabalhadora | sim (conferidor/tradutor: `[a-z]*Ram8xxxxxxx` = leitura de endereço fixo) | |
| 6 | 2, 3 | funções de tabela | funções com centenas de `DAT_x = constante` revisadas por script descartável (valor, largura, ordem, contra o assembly); proposta: o conferidor fazer isso | trabalhadora | avaliar | |

