# Protótipo gráfico da primeira fase

O perfil MODERNO usa a placa de vídeo a 4×, geometria precisa, perspectiva e FXAA.
O pacote experimental adiciona detalhes procedurais a recortes do cenário, da
viatura, de um personagem e de um efeito. O widescreen Hor+ é um ajuste separado
e mantém o HUD em 4:3. A interpolação de 60 FPS permanece opcional. O perfil
FIEL continua como referência e a configuração inicial permanece fiel.

## Instalação

1. Gere o pacote em uma pasta nova fora do repositório. A pasta recebe oito PNGs
   e o manifesto de recortes. Não é preciso extrair nem copiar texturas do disco.

   ```powershell
   powershell -NoProfile -ExecutionPolicy Bypass -File 'C#FF1/ferramentas/gerar_piloto_hd.ps1' -Saida 'C:\Temp\FF1-piloto-HD'
   ```
2. No launcher, abra **Vídeo**, aplique **MODERNO** e ligue **Texturas HD**. Para
   usar o caminho padrão, copie o conteúdo do pacote para
   `%LOCALAPPDATA%\FightingForce1\texturas-hd`. Também é possível usar uma
   pasta explícita pela linha de comando.

   ```powershell
   & 'C#FF1/src/FF1.App/bin/Release/net8.0/FF1.App.exe' --sem-launcher --perfil-grafico moderno --texturas-hd 'C:\Temp\FF1-piloto-HD' --disco 'C:\Discos\Fighting Force.cue'
   ```
3. Ative **Widescreen 16:9** se quiser a cena expandida. Para voltar à apresentação
   de referência, selecione **FIEL** no launcher.

Os PNGs procedurais são de autoria do Codex e o manifesto os declara CC0-1.0.
As chaves das entradas combinam hash, página, CLUT e limites UV. Os detalhes
da viatura são distribuídos em quatro recortes por material e o filtro ignora
as primitivas sem correspondência inequívoca. O [piloto local do HUD](15_HUD_HD.md)
usa páginas derivadas do disco e fica separado do pacote procedural. O catálogo
aceita páginas 2D externas com autoria e licença próprias.
[Material, recortes e origem](15_TEXTURAS_HD.md)

## Cobertura e limites

- A validação cobre título, menu, seleção, entrada na fase, rua inicial e pausa.
  O pacote intervém somente onde a chave do recorte corresponde. O restante do
  jogo mantém as texturas do disco.
- Shader de filtro indisponível cai para bilinear. Shader do renderizador GPU
  indisponível aciona o rasterizador ampliado em CPU, com limite de 4×. Widescreen
  e interpolação dependem do renderizador GPU em partidas locais.
- Pasta inexistente, caminho ocupado por arquivo, manifesto ilegível e PNG
  inválido usam as texturas do jogo. A leitura do catálogo não cria diretórios.
- A substituição de modelos, a iluminação geral e as sombras de pose exigem novas
  verificações de material e identidade. A investigação de sombra de contato
  comprovou uma primitiva que pode ser isolada em uma fase futura.
  [Sombras e iluminação](15_SOMBRAS_ILUMINACAO.md) · [Modelos](15_MODELOS_HD.md)
- A interpolação ainda pode produzir diferenças locais de contorno. A proteção
  da geometria descarta coordenadas ambíguas e a interpolação exige um par único
  por triângulo. [Geometria](15_ESTABILIDADE_GEOMETRICA.md) · [Interpolação](15_INTERPOLACAO_60.md)

## Reprodução

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File 'C#FF1/ferramentas/medir_prototipo_fase15.ps1'
powershell -NoProfile -ExecutionPolicy Bypass -File 'C#FF1/ferramentas/validar_fase15.ps1'
```

A sonda cria uma cópia temporária da aplicação, mede o tempo até o primeiro
VBlank, registra o pico do conjunto de trabalho do processo e consulta o
contador de memória dedicada da GPU do Windows. As pastas e configurações
do launcher não são alteradas.


## Galeria

Em cada comparação, os painéis mostram FIEL, MODERNO e o mapa de diferenças.
Em 16:9, o FIEL mantém a composição 4:3 na janela larga. O MODERNO usa Hor+.
A métrica do par largo inclui a nova área de cena. Os painéis do quadro
4000 estão em tamanho integral e os demais foram reduzidos para consulta.

| Cena | 4:3 | 16:9 |
| --- | --- | --- |
| Título | [300](capturas/t15-10-4por3-q300.png) | [300](capturas/t15-10-16por9-q300.png) |
| Menu | [1880](capturas/t15-10-4por3-q1880.png) | [1880](capturas/t15-10-16por9-q1880.png) |
| Seleção | [2400](capturas/t15-10-4por3-q2400.png) | [2400](capturas/t15-10-16por9-q2400.png) |
| Rua inicial | [4000](capturas/t15-10-4por3-q4000.png) | [4000](capturas/t15-10-16por9-q4000.png) |
| Pausa | [4400](capturas/t15-10-4por3-q4400.png) | [4400](capturas/t15-10-16por9-q4400.png) |

| Cena | Pixels diferentes 4:3 | Média por canal 4:3 | Pixels diferentes 16:9 | Média por canal 16:9 |
| --- | ---: | ---: | ---: | ---: |
| Título | 16,73% | 1,73/255 | 16,27% | 1,53/255 |
| Menu | 36,55% | 3,84/255 | 50,43% | 8,33/255 |
| Seleção | 70,73% | 8,52/255 | 75,86% | 15,80/255 |
| Rua inicial | 69,09% | 7,02/255 | 78,02% | 16,17/255 |
| Pausa | 69,36% | 6,32/255 | 78,20% | 15,61/255 |

No quadro 4000, a diferença máxima foi 239/255 em 4:3 e 248/255 em
16:9. A diferença ultrapassou 24/255 em 9,62% e 30,67% dos pixels,
respectivamente. Ambos os perfis modernos da galeria carregaram oito PNGs.


## Roteiro longo e referência

O perfil MODERNO 4×, sem Hor+, percorreu todos os 41.400 quadros de
`roteiros/fase1.txt` com a pasta do pacote informada. Os hashes de RAM
coincidiram com o FIEL. Esse roteiro contém reinícios e outros estados
da primeira fase, sem acionar as chaves do piloto. A aplicação real das
oito texturas foi observada pelo roteiro de auditoria na galeria.

O build Release terminou sem avisos nem erros e os 8.679 testes
passaram. FIEL e MIPS coincidiram em 41.400 quadros de fase1, 29.000
de reset e 20.000 de demo, todos sem quadros forçados.

## Testes de fallback

As quatro falhas de pacote, pasta ausente, caminho ocupado por arquivo,
manifesto inválido e PNG inválido, foram testadas até o quadro 4003.
Em cada caso, os hashes de RAM e a captura interna do quadro 4000
coincidiram com o controle sem pacote. A pasta ausente continuou ausente.

Em uma cópia de teste, os shaders do renderizador GPU e do filtro FXAA
receberam GLSL inválido. O log confirmou o rasterizador ampliado em CPU
e a amostragem bilinear. A captura interna e os 4.003 hashes de RAM
coincidiram com o controle CPU/bilinear, ambos em escala 2×. A versão
Release normal usa os shaders válidos.

## Inicialização, desempenho e memória

RTX 3080, perfil MODERNO 4× com oito PNGs carregados, FXAA e composição
4:3. Cada execução mediu 6.000 VBlanks do roteiro de auditoria, com
limites de velocidade e de apresentação desativados. O primeiro VBlank
é contado desde a entrada de Boot. O tempo total inclui o processo e
a inicialização. O Raylib confirmou o tamanho da superfície de renderização.

| Saída | Primeiro VBlank | Tempo total | VBlanks/s | Pico de RAM do processo | Pico amostrado de VRAM dedicada |
| --- | ---: | ---: | ---: | ---: | ---: |
| 1920×1080 | 1,820 s | 67,752 s | 88,56 | 441,9 MiB | 111,1 MiB |
| 3840×2160 | 1,354 s | 20,860 s | 287,64 | 449,0 MiB | 149,7 MiB |

Uma repetição anterior registrou 60,40 e 194,71 VBlanks/s, respectivamente.
A carga do sistema variou entre as execuções. Os dados registram a
capacidade observada, com o maior custo de memória dedicada em 4K.

## Decisão

A verificação técnica da T15.10 está registrada. Em 2026-11-25, o usuário
aprovou continuar a direção em uma prova mais ambiciosa, ainda restrita à
primeira fase. A nova prova deve redesenhar o que for necessário na rua
inicial, incluindo rua, calçada e seus objetos, um personagem jogável e os
três primeiros NPCs. A expansão para o restante do jogo será decidida somente
depois de avaliar visualmente esse recorte. O perfil MODERNO continua opcional
e o FIEL permanece como padrão até autorização específica.
