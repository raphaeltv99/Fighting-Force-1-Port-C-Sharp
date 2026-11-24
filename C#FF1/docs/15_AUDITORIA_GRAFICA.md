# Auditoria gráfica — linha de base da Fase 15

Data: 2026-11-24. Tarefa: T15.1. Branch: `feature/fase-15-modernizacao-grafica`.

## Ambiente medido

- Windows, monitor 1920×1080; a medição 4K usou janela configurada em 3840×2160.
- GPU: NVIDIA GeForce RTX 3080.
- Driver informado pelo Windows: `32.0.16.1088`; OpenGL informou `610.88`.
- OpenGL 3.3 / GLSL 3.30, Raylib 6.0.
- Jogo nativo, dados de desenvolvimento de SLUS-00433 e renderizador GPU.
- Configuração pessoal foi copiada, substituída somente durante as medições e restaurada byte a byte
  (SHA-256 `07ADF014DE03C7D954FD098D78AF424E92237DB0742F91C37EFFEF4AA82DEFF7`).

O roteiro curto reproduzível é `roteiros/auditoria_grafica.txt`. Ele pressiona START antes da demo
automática, abre Player Game, escolhe Hawk, chega à primeira fase e pausa. Não substitui `fase1.txt` nas
regressões; serve apenas para chegar rapidamente às cenas visuais.

## Perfis usados

| Perfil | Opções |
|---|---|
| Fiel | 1x, GPU, nearest, geometria/perspectiva/widescreen/60 FPS desligados |
| Moderno 4x | 4x, GPU, geometria precisa, perspectiva e FXAA |
| Moderno 8x widescreen | 8x, GPU, geometria precisa, perspectiva, widescreen e FXAA |
| Moderno 8x/60 | perfil anterior mais interpolação de 60 FPS |

As capturas `*-fonte.png` são a textura interna antes da apresentação final. Quando o widescreen está
ligado, essa fonte ainda tem o canvas 4:3 da VRAM e é apresentada em 16:9 pela janela; por isso a captura
representativa da saída é `t15-1-jogo-moderno-4x-16por9-1080p.png`.

## Matriz de cenas reproduzíveis

| Cena | Roteiro e quadro | O que ela cobre | Capturas |
|---|---:|---|---|
| Título | sem entrada, 300 | logo, texto, fundo 2D | `t15-1-titulo-fiel-1x-4por3.png`, `t15-1-titulo-moderno-4x-4por3.png` |
| Menu principal | auditoria, 1880 | fonte, ícones de controle, transição | `t15-1-menu-fiel-1x-4por3.png` |
| Opções | fase1, 15000 | lista, barras e texto pequeno | `t15-1-opcoes-fiel-1x-4por3.png` |
| Seleção | auditoria, 2400 | quatro personagens próximos, transparência, texto | `t15-1-selecao-fiel-1x-4por3.png`, `t15-1-selecao-moderno-4x-4por3.png` |
| Primeira fase | auditoria, 4000 | HUD, personagem, chão, parede, carro, sombra e profundidade | `t15-1-jogo-fiel-1x-4por3.png`, `t15-1-jogo-moderno-4x-4por3.png` |
| Widescreen | auditoria, 4000 | Hor+, HUD em 4:3 e bordas laterais | `t15-1-jogo-moderno-4x-16por9-1080p.png` |
| Fonte 8x | auditoria, 4000 | imagem interna do widescreen antes da janela | `t15-1-jogo-moderno-8x-widescreen-fonte.png` |
| Intermediário 60 FPS | auditoria, 4000 | pareamento de vértices e fantasmas | `t15-1-jogo-moderno-8x-widescreen-60fps-fonte.png` |
| Pausa | auditoria, 4400 | HUD congelado e texto sobre 3D | `t15-1-pausa-moderno-4x-4por3.png` |
| Efeito transparente | fase1, 19000 | rastro de golpe/fogo e partículas | `jogo-real-3d-2x-fxaa-quadro19000.png` (linha de base já existente) |

Exemplo de reprodução do quadro 4000 moderno em 4:3:

```powershell
& "C#FF1\src\FF1.App\bin\Release\net8.0\FF1.App.exe" --sem-launcher --quadros 4001 `
  --entrada "C#FF1\roteiros\auditoria_grafica.txt" --capturar-interna captura.png `
  --capturar-em 4000 --escala-interna 4 --renderizador-gpu --geometria-precisa `
  --texturas-perspectiva --filtro-video fxaa --sem-limite-fps --dados "C#FF1\dados"
```

## Métricas das imagens

A imagem fiel foi ampliada por nearest até a dimensão da moderna. A métrica conta RGB; `acima de 24`
significa pelo menos um canal com diferença maior que 24/255.

| Par | Pixels diferentes | Diferença média | Máxima | Acima de 24 |
|---|---:|---:|---:|---:|
| título fiel 1x → moderno 4x | 0,00% | 0,00/255 | 0/255 | 0,00% |
| seleção fiel 1x → moderno 4x | 58,51% | 8,59/255 | 248/255 | 10,06% |
| jogo fiel 1x → moderno 4x | 56,57% | 7,03/255 | 240/255 | 9,23% |
| jogo 8x sem → com 60 FPS | 32,39% | 3,71/255 | 248/255 | 4,88% |

O zero no título é um resultado importante: resolução interna, geometria e perspectiva não melhoram
elementos 2D. Eles continuam sendo os mesmos texels ampliados. As diferenças grandes nas cenas 3D vêm de
subpixel/perspectiva, e não de detalhe novo nas texturas.

## Desempenho

Medição de parede do processo completo até 600 quadros no título, sem limite de FPS, incluindo
inicialização. É uma linha de base ponta a ponta, não um cronômetro isolado da GPU; a infraestrutura atual
não expõe tempos separados de CPU e GPU. Cada configuração foi executada uma vez, portanto os números não
servem para comparar 4x contra 8x com precisão fina.

| Janela | Escala | Tempo | Quadros/s | ms/quadro |
|---|---:|---:|---:|---:|
| 1920×1080 | 4x | 14,228 s | 42,2 | 23,71 |
| 1920×1080 | 8x | 11,762 s | 51,0 | 19,60 |
| 3840×2160 | 4x | 11,688 s | 51,3 | 19,48 |
| 3840×2160 | 8x | 11,655 s | 51,5 | 19,43 |

O portão de 60 apresentações/s não foi atingido nesta medição. O custo quase igual entre 4x/8x e
1080p/4K indica que a quantidade de pixels não é o único limitador. Em 8x reduzido para 1080p, o Raylib
registrou `Mipmaps generated automatically` repetidamente durante a execução. Isso é evidência para medir
o caminho de apresentação/mipmaps antes de atribuir o gargalo ao rasterizador ou criar filtros novos.

Medições históricas da T12.6/T12.9 chegaram a 347–391 quadros/s em 4x/8x. A diferença para esta rodada é
uma regressão ou uma diferença de metodologia que precisa ser isolada na T15.2; não tratar nenhum dos dois
valores como tempo exclusivo de GPU.

## Defeitos classificados e prioridade

### P0 — interpolação de 60 FPS

No quadro 4000, a captura com 60 FPS contém triângulos pretos longos saindo dos inimigos e do cenário.
Sem a opção, eles não existem. O defeito ocupa região visível grande, e a comparação muda 32,39% dos
pixels. Camada responsável: pareamento/redesenho do quadro intermediário, não textura nem lógica.

**Ação:** a T15.7 deve tratar esse caso como teste de regressão obrigatório. Até lá, 60 FPS não entra no
perfil moderno recomendado.

### P1 — HUD, fontes e telas 2D

Título 1x e 4x são idênticos após nearest. Menu, opções, nomes, contador e `PAUSED` continuam pixelados em
alta resolução. Os ícones pequenos perdem leitura com filtros suaves. Camada: texturas/primitivas 2D.

**Ação:** T15.3 antes de tentar iluminação ou modelos.

### P1 — texturas de cenário e personagens

4x/8x deixam contornos mais estáveis, mas paredes, asfalto, janelas, roupa, rosto e carro revelam os mesmos
texels de baixa resolução. O chão inclinado ainda mostra repetição e blocos; perspectiva corrige a forma,
não cria detalhe. Camada: catálogo e substituição HD.

**Ação:** inventário e piloto pequeno na T15.4, começando por chão, parede, carro, roupa/rosto e um efeito.

### P1 — desempenho do caminho moderno

A medição ficou entre 42,2 e 51,5 quadros/s e houve regeneração repetida de mipmaps. Camada provável:
apresentação/redução da textura, ainda a confirmar.

**Ação:** T15.2 deve tornar a medição reproduzível e separar inicialização, lógica/apresentação e espera;
o perfil moderno não vira padrão enquanto não sustentar 60 apresentações/s.

### P2 — estabilidade geométrica

No quadro 4000 em 4x, o log acumulado até a captura registrou 5.600.701 vértices precisos e 190.573 sem
correspondência: aproximadamente 96,7% de acerto. A imagem estática não prova tremor, mas há bordas finas
e junções onde uma falha temporal pode aparecer. Camada: cache GTE/associação de SXY.

**Ação:** T15.6 mede por cena e só corrige casos reproduzíveis; não inferir identidade por proximidade.

### P2 — sombras

As sombras são elipses escuras simples, com borda dura e pouca relação com a pose. Aumentar a resolução só
as deixa mais nítidas. Camada: informação de objeto/posição antes do GP0.

**Ação:** apenas investigação comprovada na T15.8. Um blur genérico não resolve contato, forma ou pose.

### P2 — pós-processamento

FXAA atua na apresentação, mas não resolve texelização, fonte ou cintilação temporal. A captura interna
acontece antes do filtro final, então ela não deve ser usada para julgar FXAA. Camada: saída da janela.

**Ação:** T15.5 usa capturas de tela, movimento e HUD; não empilhar filtros sem defeito-alvo.

### P3 — modelos e iluminação

Personagens próximos evidenciam silhuetas angulares, mãos/rostos simples e iluminação por vértice. Isso é
limite de malha, normal, material e luz, não do upscale.

**Ação:** T15.8/T15.9 continuam como estudos com portão. Não substituir malha nem inventar normal/luz no
renderizador.

## Conclusão da auditoria

A direção de maior retorno continua sendo HUD/fontes e texturas HD, mas há duas condições anteriores para
um perfil confiável: infraestrutura de medição que explique a queda abaixo de 60 apresentações/s e
exclusão temporária dos 60 FPS por causa dos triângulos pretos. Widescreen, geometria precisa e perspectiva
formam uma boa base; upscale sozinho não é uma remasterização de conteúdo.
