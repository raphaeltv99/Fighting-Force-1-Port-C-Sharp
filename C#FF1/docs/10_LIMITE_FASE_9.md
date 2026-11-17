# Limite da modernização visual anterior à Fase 9

## O que está pronto sem alterar a lógica do jogo

- saída em janela, tela cheia ou sem borda até a resolução do monitor;
- proporção 4:3 ou esticada, escala inteira e limite de FPS/VSync;
- filtros nearest, bilinear, bicúbico e FXAA;
- rasterização interna 1x–4x em memória paralela do PC;
- catálogo e substituição opcional de texturas externas por SHA-256;
- RAM e VRAM canônicas do PS1 preservadas para o `GAME.EXE` MIPS;
- modo 1x/fiel reversível e comparável quadro a quadro com a referência.

Essas melhorias funcionam no nível dos comandos GP0 já transformados. Elas recebem triângulos, cores,
UVs e posições de tela que o jogo original calculou e podem desenhá-los com mais amostras, aplicar uma
textura maior e filtrar a imagem final. Isso remove o limite de memória da **apresentação**, mas não muda
os dados que o jogo original produziu.

## Por que a próxima melhoria exige a Fase 9

Quando o comando GP0 chega à camada gráfica, informações importantes já foram perdidas:

- o modelo original, seus ossos e sua topologia já viraram triângulos de tela;
- a profundidade individual usada antes da projeção não acompanha os vértices do pacote PS1;
- a posição anterior e a atual de objetos, câmera e animação não estão identificadas;
- luzes, materiais, sombras e vínculos entre primitivas não têm nomes ou estruturas na interface GP0.

Por isso não é seguro deduzir esses dados no renderizador. As melhorias seguintes precisam localizar e
portar fielmente, pela receita da Fase 9, as funções do jogo que carregam modelos, transformam vértices,
montam primitivas, atualizam animação/câmera ou calculam iluminação. Só então uma camada moderna poderá
receber dados 3D explícitos sem inventar comportamento.

| Melhoria desejada | Informação necessária antes do GP0 |
|---|---|
| Mais polígonos ou modelos substitutos | malha, índices, materiais e esqueleto |
| Mapeamento de textura com perspectiva | posição/profundidade 3D por vértice |
| Interpolação acima da taxa original | estados anterior e atual de objeto, câmera e animação |
| Iluminação e sombras modernas | normais, luzes, materiais e posição no mundo |
| Remover limites da RAM do PS1 | estruturas e alocadores do jogo já portados para memória nativa |
| Remover o interpretador MIPS | T9.2–T9.5 concluídas e boot nativo validado |

## Ponto seguro de retomada

A Fase 10 pode ser considerada concluída neste limite. Para avançar, crie a branch exclusiva de porte já
combinada e escolha uma melhoria concreta. A partir dela, rastreie no C de referência as funções mínimas
necessárias e execute a receita completa da Fase 9, incluindo conferência, verificador diferencial e os
roteiros longos. Não é necessário portar as 931 funções antes de começar uma melhoria; o porte pode
continuar sob demanda, desde que cada fronteira com a lógica original seja comprovada.

## Verificação do limite atual

- build Release: 0 avisos e 0 erros;
- testes: 206 aprovados;
- `fase1.txt`: 41.400 quadros iguais ao MIPS puro;
- `reset.txt`: 29.000 quadros iguais ao MIPS puro;
- jogo real: 19.000 quadros em 2x + FXAA sem travamento;
- desempenho de referência: 600 quadros em 7,666 s, 78,3 FPS, incluindo o boot.
