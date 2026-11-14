# Fase 10 — Modo nativo e acabamento

Objetivo da fase: o jogo roda **sem o interpretador**, só C#. Depois, acabamento opcional.

Só comece com a fase 9 completa (`PENDENTE 0`, `BLOQUEADO 0`).

---

## T10.1 — Portar as funções de biblioteca que ainda rodam em MIPS

**Pré-requisitos:** T9.5.

**Passos:**
1. Descubra quais funções MIPS ainda executam: acrescente ao `Mips` um contador por função (use o
   `Despacho.Nome` / `_INDEX.tsv` para agrupar por função) e grave `mips_restante.tsv` ao terminar.
   Rode o `fase1.txt` e o `demo.txt`.
2. As que aparecerem são de biblioteca (o jogo já é todo C#): principalmente o SPU (`Spu*`, `_spu_*`,
   `_SpuSetVoiceAttr`…), `setjmp`/`longjmp` e talvez alguma interna.
3. Porte cada uma do C de referência para `src/FF1.Psx/Portadas/` (com `[Ps1]`), na ordem
   "folhas primeiro" (veja a coluna `chama` do `_INDEX.tsv`). As funções do SPU escrevem nos
   registradores com `W16(0x1F801Cxx, ...)`: isso continua indo para a emulação de hardware (7H). ✔
4. Apague as pontes do `PsyQ.SpuPontes.cs` à medida que as versões portadas existirem.
5. Verifique cada uma com o `CompararComOriginal` (T7.24) ou com `comparar_quadros.ps1`.

**Verificação:** `mips_restante.tsv` vazio (ou só com `start`, que é tratado no T10.2).

---

## T10.2 — Boot nativo

**Pré-requisitos:** T10.1.

**Passos:** no `Boot`, quando `--modo nativo`:
1. carregue o GAME.EXE na RAM como antes (os **dados** do EXE continuam necessários);
2. **não** chame `Mips.Instalar()`; faça `Despacho.ChamarOriginal = (e, a) => throw new InvalidOperationException($"Função 0x{e:X8} sem versão C# no modo nativo")`;
3. faça em C# o que o `start` (0x8006CD64) faz: zerar `0x80093F40`–`0x800C0D68`, chamar `InitHeap` com
   os mesmos argumentos (leia `referencia/GAME/8006CD64_start.c`) e chamar `Jogo.main()`.

**Verificação:** `--modo nativo` roda o `fase1.txt` e o `demo.txt`; `--hash-quadros` do modo nativo é
**igual** ao do modo híbrido com `--relogio-por-quadro`. Jogue com o usuário e anote no Diário.

---

## T10.3 — Desempenho

**Pré-requisitos:** T10.2.

**Passos:** o `Despacho.ChamarCSharp` usa reflexão (lento). No modo nativo quase não é usado (só
ponteiros de função). Se o jogo estiver lento: troque `MethodInfo.Invoke` por delegates compilados
(`Delegate.CreateDelegate` / expressões) dentro do `Despacho`, mantendo os testes da fase 4 passando.
Meça quadros por segundo com `--velocidade-maxima`.

**Verificação:** ≥ 60 quadros/s em Release na fase 1.

---

## T10.4 — Melhorias opcionais (cada uma só com pedido do usuário)

- **Nomes:** usar `NOMES_DEDUZIDOS.md` para renomear métodos (com a ferramenta de renomear da IDE,
  um por vez, testando). Manter o `[Ps1]` e o comentário com o endereço.
- **Estruturas:** criar acessores com nome para os campos do personagem (`+0x42` vida etc.), sem mudar
  o comportamento.
- **Vídeos:** a pasta `scripts/assets/movies/` tem `.mp4` da versão Steam; o FF.EXE original tocava
  `LOGO.FMV`/`FFNEW7.FMV` (formato STR/MDEC). Tocar vídeo exige uma biblioteca nova — pergunte ao usuário.
- **Reverb do SPU**, interpolação gaussiana, dithering da GPU.
- **Resolução maior / widescreen:** só depois de tudo funcionando e comparado.
