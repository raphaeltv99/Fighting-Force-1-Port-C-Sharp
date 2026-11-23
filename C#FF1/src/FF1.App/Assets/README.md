# Ativos do launcher

## `launcher-fundo.png`

- Gerado em 2026-11-16 com a ferramenta integrada `image_gen` (modo padrão, sem API/CLI).
- Uso: fundo 16:9 do launcher; toda interface, texto e foco são desenhados em código pela Raylib.
- Não usa imagens de referência nem copia arte oficial do jogo.

Prompt final resumido: cenário urbano industrial chuvoso de beat 'em up do fim dos anos 1990, concreto,
aço, fumaça, luzes âmbar e quatro silhuetas genéricas ao fundo; composição 16:9 com espaço negativo
escuro à esquerda para navegação; paleta carvão, vermelho profundo e laranja queimado; sem texto, logos,
marcas, armas, gore ou watermark.

## `Fontes/Barlow-Medium.ttf` e `Fontes/Barlow-Bold.ttf`

- Fonte Barlow (The Barlow Project Authors, https://github.com/jpt/barlow), obtida do repositório
  google/fonts. Licença SIL Open Font License 1.1: texto completo em `Fontes/OFL-Barlow.txt`, que
  deve acompanhar a fonte em qualquer distribuição.
- Uso: texto das telas do launcher (`TextoLauncher.cs`), no lugar da fonte bitmap padrão do Raylib,
  que fica difícil de ler em tamanhos pequenos. Medium para textos, Bold para títulos.
