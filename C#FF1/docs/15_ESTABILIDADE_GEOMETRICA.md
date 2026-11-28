# Estabilidade geométrica na primeira fase

O RTPT grava três palavras SXY de 32 bits, uma por vértice, no buffer de projeção. No C de
referência, `FUN_8001060c` lê os registradores GTE 0xC–0xE e usa os índices da face para recuperar
essas palavras. `FUN_80010b18` copia as coordenadas inteiras para os pacotes que vão à tabela de
ordenação. A palavra recebida no GP0 não identifica a emissão do RTPT que a produziu.
[Rotina de transformação](../referencia/GAME/8001060C_FUN_8001060c.c) ·
[Montagem dos pacotes](../referencia/GAME/80010B18_FUN_80010b18.c)

No VBlank 3980, a palavra `005100D4` (212, 81 inteiros) apareceu com duas projeções aceitas pelo
cache. A primeira tinha X 212,7492 e profundidade 5816,8125. A segunda tinha X 212,3507 e
profundidade 6165,5. Antes, ambas as consultas recebiam o último registro, inclusive durante o
VBlank seguinte. O teste dirigido reproduz as duas amostras completas. Depois da proteção, a
consulta ambígua usa o SXY do GP0, sem fração, profundidade da projeção ou identidade para
tentar interpolar. A indicação de que o GTE registrou aquele SXY continua disponível para a
classificação 3D do modo widescreen. Um registro único de uma nova geração pode voltar a fornecer
a posição precisa.

## Reprodução

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File 'C#FF1/ferramentas/medir_geometria_fase15.ps1' -Estado
```

A sonda altera somente uma cópia temporária das fontes. Execute-a nos dois estados de código
com as mesmas opções. A saída traz o CSV acumulado, exemplos de colisão, capturas, hashes por
quadro e o estado salvo que inclui a VRAM canônica. Use `-Widescreen` para a execução em 16:9.
As taxas usam a diferença entre as linhas inicial e final de cada janela de 20 quadros.

- **Expirados** conta chaves ausentes do cache que haviam sido registradas antes. A contagem
  não permite recuperar a origem daquela consulta específica.
- **Sem registro** conta chaves sem ocorrência observada no GTE. Inclui elementos 2D como
  os do título. **Inválidos** conta chaves presentes cuja projeção falhou no teste numérico.
- **Colisões** conta chaves com duas projeções válidas diferentes no mesmo VBlank. **Consultas
  a colisões** pode contar várias consultas da mesma chave em uma geração. A sonda acompanha
  essa geração até o descarte ou a substituição.

## Resultados

| Cena e fim da janela | Consultas | Acertos antes | Acertos depois | Expirados | Inválidos | Sem registro | Colisões | Rejeições por colisão |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Título, 300 | 60 | 0,00% | 0,00% | 0 | 0 | 60 | 0 | 0 |
| Menu, 1880 | 26.332 | 86,96% | 82,80% | 48 | 2.576 | 810 | 472 | 1.095 |
| Seleção, 2400 | 58.068 | 99,78% | 84,70% | 70 | 30 | 30 | 2.043 | 8.756 |
| Primeira fase, 4000 | 66.608 | 99,72% | 57,19% | 125 | 19 | 41 | 5.233 | 28.327 |
| Pausa, 4400 | 63.260 | 99,57% | 70,76% | 210 | 30 | 30 | 4.470 | 18.230 |

O percentual anterior inclui os resultados que escolhiam a última projeção de uma chave
ambígua. Todas as consultas à geração colidida observadas nessas janelas foram rejeitadas
depois da proteção. Nos pares abaixo, o mapa de diferenças mostra mudanças no portão, no piso
e nos contornos. O HUD permanece nas mesmas posições.

1080p, escala interna 4×, renderizador GPU com geometria e perspectiva, filtro nearest,
RTX 3080. Os painéis trazem antes, depois e diferenças.

| Cena | Pixels diferentes | Média por canal | Máxima | Acima de 24/255 | Par |
| --- | ---: | ---: | ---: | ---: | --- |
| Primeira fase em movimento, 4:3 | 3,06% | 0,56/255 | 240/255 | 0,88% | [4000](capturas/t15-6-4por3-q4000.png) |
| Pausa com câmera congelada, 4:3 | 3,39% | 0,51/255 | 232/255 | 0,76% | [4400](capturas/t15-6-4por3-q4400.png) |
| Primeira fase em movimento, 16:9 | 4,50% | 0,83/255 | 240/255 | 1,32% | [4000](capturas/t15-6-16por9-q4000.png) |

Em 4:3, os 4.401 hashes de RAM coincidem e o estado salvo após a solicitação no quadro
4000 é idêntico byte a byte, incluindo a VRAM canônica. Em 16:9, os 4.006 hashes de RAM e o
estado salvo das execuções pareadas também são idênticos.

O executável Release sem sonda percorreu 4.001 quadros em 72,5 s (55,15 quadros/s), incluindo
inicialização. A medição anterior foi feita sob carga dos comparadores MIPS (107,6 s), portanto
a diferença de duração entre essas execuções não isola o custo do cache. O build Release ficou
com zero avisos e erros. Passaram 8.673 testes, e os perfis FIEL e MIPS coincidiram em todos os
90.400 quadros de fase1, reset e demo, com zero quadros forçados.
