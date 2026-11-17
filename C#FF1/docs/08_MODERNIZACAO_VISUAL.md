# Modernização visual antes do porte integral

Objetivo autorizado pelo usuário em 2026-11-16: remover limites de apresentação e recursos do PS1
sem alterar regras do jogo, continuando até que a próxima melhoria dependa da Fase 9.

## Princípio

A RAM e a VRAM originais continuam canônicas porque o GAME.EXE usa seus endereços diretamente. Recursos
modernos vivem em memória paralela do PC e podem ser desligados. O modo `1x/fiel` permanece a referência.

## Etapas

1. **T10.11 — estabilização:** capturas do jogo real, métricas 1x–4x, correção de framebuffer, HUD,
   transparência e troca de buffers.
2. **T10.12 — GPU moderna:** registrar comandos GP0 e executá-los em render target da GPU, mantendo
   fallback fiel para operações ainda não cobertas.
3. **T10.13 — texturas externas:** identificar texturas por hash, exportar catálogo e permitir PNG HD
   opcional sem ocupar a RAM/VRAM canônica.
4. **T10.14 — acabamento:** filtros, antialiasing, métricas, documentação e comparação longa.
5. **Limite para a Fase 9:** interpolação de objetos, animação, câmera, modelos ou iluminação que exija
   conhecer estruturas internas do jogo não será deduzida. A função correspondente deve ser portada.

## Critérios permanentes

- O modo fiel continua quadro a quadro igual ao MIPS puro.
- Melhorias são opcionais, persistentes e reversíveis.
- Nenhum recurso HD é gravado dentro da RAM ou da VRAM original.
- Divergências visuais são informadas; efeitos de framebuffer nunca são silenciosamente descartados.
