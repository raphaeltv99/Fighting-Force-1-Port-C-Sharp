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

## Renderizador GPU experimental (T10.12)

O caminho moderno registra os triângulos GP0 junto com texpage, profundidade, CLUT, janela de textura,
área de desenho e flags de máscara. O protótipo comprovou a decodificação dos formatos PS1 de 4, 8 e
15 bits num shader OpenGL 3.3. A reprodução parcial de comandos foi mantida fora da saída final porque
telas estáticas preservam primitivas de quadros anteriores; repetir apenas o quadro atual causava perdas.
A apresentação ampliada fiel permanece como base segura e a ponte GPU continua opcional.

O recurso é propositalmente **opt-in** enquanto o fallback ainda participa do quadro: ative
`RENDERIZADOR GPU — EXPERIMENTAL` na tela de vídeo ou use `--renderizador-gpu` com
`--escala-interna 2`. Em 4x permanece o rasterizador ampliado da CPU, que foi mais rápido nos testes.

O encaminhamento de `JanelaComRoteiro` para alta resolução/GPU é obrigatório; sem ele, a janela interna
escondia as extensões da janela Raylib. A correção foi coberta por teste. Nenhum estado da RAM/VRAM
canônica é alterado pela apresentação.

As texturas externas foram movidas para o ponto seguro: o rasterizador ampliado consulta o PNG durante
a primitiva original. Consulte `09_TEXTURAS_HD.md`.

## Acabamento e medições válidas (T10.14)

O filtro `FXAA` foi acrescentado à tela de vídeo e à opção de linha de comando
`--filtro-video fxaa`. Ele suaviza arestas na saída por shader e usa amostragem bilinear. É opcional e
mutuamente exclusivo com nearest, bilinear e bicúbico. Como é um filtro de saída, não cria polígonos,
texturas ou quadros intermediários.

A combinação recomendada para o jogo real é **escala interna 2x + FXAA**. Uma execução Release de 600
quadros, incluindo o boot, levou 7,666 s (78,3 FPS) nesta máquina. A execução de 19.000 quadros passou
pelas demonstrações 3D sem fechar ou travar e gerou
`capturas/jogo-real-3d-2x-fxaa-quadro19000.png`.

As métricas 1x–4x anotadas na T10.11 não mediam a resolução ampliada real: a janela de roteiro ainda
ocultava a interface de alta resolução da janela Raylib. A correção entrou na T10.13. Por isso, elas não
devem ser usadas para estimar o custo atual. Medições válidas posteriores: 2x sem o caminho GPU
experimental, 600 quadros, cerca de 81,1 FPS; 2x + FXAA, 78,3 FPS. O caminho GPU experimental permanece
desligado por padrão porque a reprodução parcial não pode substituir com fidelidade o framebuffer
preservado do PS1 e, no estado atual, só acrescenta custo.

O limite técnico detalhado e as funções que precisam voltar à receita da Fase 9 estão em
`10_LIMITE_FASE_9.md`.
