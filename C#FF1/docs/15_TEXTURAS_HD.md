# Texturas HD da primeira fase — T15.4

O [inventário](15_INVENTARIO_TEXTURAS_HD.tsv) reúne as entradas que o catálogo detectou pela primeira
vez no roteiro `auditoria_grafica.txt` entre os quadros 3893 e 4000, com geometria precisa ligada.
O quadro 3893 é a transição e os primeiros registros do trecho jogável aparecem no quadro 3907.
São 234 entradas, das quais 226 estão classificadas como 3D e ocupam 16 localizações físicas na VRAM.
Das entradas 3D, 218 usam índice de 4 bits e oito usam índice de 8 bits. Entre as entradas jogáveis
2D e 3D há 225 pares de coordenadas CLUT distintos. Os eixos de classificação são profundidade,
posição da CLUT, localização da página e contexto.

Para repetir a coleta, execute o roteiro até 4001 com `--catalogar-texturas` apontando para uma pasta
temporária nova e use `--perfil-grafico fiel --escala-interna 2 --geometria-precisa`.
No `catalogo.tsv`, conserve as linhas com `primeiro_quadro` entre 3893 e 4000.

## Unidade de identificação

O SHA-256 cobre os pixels RGBA decodificados da página inteira de 256×256 com uma CLUT. No catálogo,
`texpage & 31` identifica a localização física. Por exemplo, a página 127 aparece no quadro 3907
com as CLUTs (16, 360), (784, 357) e (784, 358), produzindo três hashes diferentes. A inspeção
dessas páginas mostra vários recortes no mesmo atlas. O manifesto precisa distinguir uma entrada
do catálogo de um material. A mesma página pode ser amostrada por diferentes primitivas e o índice
atual guarda somente o primeiro quadro de cada hash e contexto.

O recorte do quadro 4000 cobre terreno, paredes, objetos e personagens. O quadro 19000 de
`fase1.txt` é a cena de referência para efeitos transparentes. O TSV até 4000 identifica páginas
e paletas, mas a atribuição exata por categoria exige vincular cada uso ao intervalo UV e à
primitiva. Um hash encontrado durante a primeira fase, por si só, não sustenta a classificação.

## Convenção de pacote

O nome reconhecido pelo catálogo é `HASH.3d.png` ou `HASH.2d.png`. Cada linha do manifesto de
um pacote deve guardar o material, o hash da página PS1, as dimensões, a autoria e a licença.
Recortes 3D são declarados em `recortes.json`, na raiz da pasta HD, como uma lista de entradas.
Exemplo para uma das sondas originais de diagnóstico:

```json
[
  {
    "hash": "4c75ec03c3c2f7669b99aec81909305dc7b9d072437ba89ae06693b2e57b5aaf",
    "texpage": 254, "clutX": 0, "clutY": 501,
    "recorte": { "u0": 96, "v0": 80, "u1": 127, "v1": 111 },
    "arquivo": "sonda-1.png", "largura": 64, "altura": 64,
    "material": "sonda de carro", "autor": "Codex", "licenca": "CC0-1.0"
  }
]
```

O PNG contém apenas o recorte. O carregador confirma a CLUT e as dimensões declaradas e
usa a textura canônica quando a primitiva cruza recortes, encontra sobreposição, usa uma
janela de textura ou falta o PNG. Para um grupo de página e CLUT que declara recortes,
esse retorno vale também quando existe um PNG de página inteira com o mesmo hash.
Use a geometria precisa para identificar primitivas 3D. Registrar junto de cada pacote
a origem dos PNGs e o quadro em que cada recorte foi verificado.

## Amostragem e portão

- Repetição. CPU e GPU repetem a página a cada 256 unidades de UV. A janela de textura PS1 é
  aplicada à amostra canônica antes de obter o bit de semitransparência. A amostra HD usa o UV
  sem a janela. Um material com janela ativa precisa de validação específica.
- Transparência. O texel canônico zero descarta o pixel. O bit 15 do texel canônico seleciona
  o passe semitransparente quando ativo. No modo `substituir`, alfa zero no PNG também descarta
  e o resto é opaco para cobertura. No modo `detalhe`, o alfa mistura apenas a cor, preservando
  a cobertura e a semitransparência da amostra canônica.
- Mipmaps. O shader lê o PNG em LOD 0 com `texelFetch`. Os mipmaps da apresentação são gerados
  da imagem composta em reduções grandes. Eles agem sobre o quadro, o que é distinto de gerar
  mipmaps por material dentro do atlas.
- Bordas. O PNG cobre toda a página, com escala uniforme do UV. A chave não representa
  margens de recorte. Filtragem entre recortes vizinhos exige prova de separação no atlas.

## Verificação de retorno ao original

Usando o roteiro da auditoria, geometria precisa, perspectiva e escala 2×, foram capturadas
três execuções GPU no quadro 4000. A primeira usou o perfil FIEL com os ajustes explícitos.
A segunda acrescentou `--texturas-hd` com uma pasta vazia. A terceira foi executada com um PNG
de três bytes para a chave `c4f7c71e…ffc2.3d.png`, que o catálogo encontra no quadro 3907.
O jogo registrou `AVISO Textura HD inválida` e as três capturas tiveram o mesmo SHA-256,
`51CB84E91691703797CC9568E350B543DA90978A406BCE33C6BA3DE063686658`.

As sondas de diagnóstico são 26 imagens RGBA de 512×512, uma para cada entrada 3D que
aparece primeiro no quadro 3907. Cada imagem usa uma cor sólida e duas diagonais. A cor
para a entrada de índice `i`, na ordem do TSV a partir de zero, é
`(64 + 71i mod 192, 64 + 97i mod 192, 64 + 127i mod 192)`.
As imagens foram produzidas para teste local. A produção do pacote visual exige materiais
próprios e um mapeamento comprovado dos recortes.

## Resultado das sondas no quadro 4000

| Comparação, capturas internas de 640×512 | Pixels diferentes | Média | Máxima | Acima de 24 |
|---|---:|---:|---:|---:|
| Original × GPU com 26 sondas | 3,52% | 3,72/255 | 248/255 | 3,52% |
| CPU × GPU com as mesmas 26 sondas | 0,17% | 0,01/255 | 208/255 | 0,01% |
| Original × GPU com uma sonda | 0,67% | 0,67/255 | 248/255 | 0,67% |

As 26 sondas realçaram o carro, os postes e recortes de objetos na rua. No teste isolado, a chave
`4c75ec03c3c2f7669b99aec81909305dc7b9d072437ba89ae06693b2e57b5aaf.3d.png` (texpage 254,
8 bits, CLUT (0, 501)) trocou partes do carro e de um objeto na margem direita da imagem no mesmo
quadro. O log confirma que somente esse PNG carregou. A chave identifica o atlas compartilhado,
mas é ampla demais para isolar um material. O [painel da sonda única](capturas/t15-4-comparacao-sonda-unica.png)
e o [painel CPU × GPU](capturas/t15-4-comparacao-gpu-cpu.png) registram os resultados.

Na RTX 3080, janela de 1920×1080 e escala 2×, a execução GPU até o quadro 4001 levou 73,211 s
sem pacote (54,7 quadros/s) e 72,118 s com as sondas (55,5 quadros/s). A execução CPU com sondas
levou 106,787 s (37,5 quadros/s), com outra captura em andamento na parte final. A estimativa de VRAM
adicional para as 26 imagens RGBA em LOD 0 é 26 MiB. Os tempos incluem inicialização, lógica e
apresentação. São medições únicas. O resultado mantém o piloto abaixo do portão de 60 apresentações/s.

O portão para o pacote de materiais permanece pendente. A captura prova compartilhamento entre objetos
e ainda falta uma chave ou uma região UV comprovada para cada um dos cinco materiais representativos.

## Isolamento por objeto

1. Registrar a página, a CLUT, a janela de textura e os vértices XY/UV de cada primitiva que usa a
   chave investigada. Começar pelo carro e pelo objeto à direita no quadro 4000.
2. Se as regiões UV forem distintas, associar um arquivo externo a cada recorte. Se dois
   objetos amostrarem os mesmos texels, permitir arquivos independentes para o mesmo recorte
   apenas depois de provar uma identidade de origem estável para cada conjunto de primitivas.
   Nesse caso, duplicar o vínculo no manifesto da apresentação, mantendo o armazenamento
   original do PS1. Quando a identidade for ambígua, usar a textura canônica.
3. Com uma sonda aplicada apenas ao carro, comparar a região do objeto à direita pixel a pixel
   com a captura de referência. Repetir após movimento de câmera e troca de framebuffer.
   Verificar CPU e GPU, bordas, transparência e igualdade da RAM e da VRAM canônica.

`Gpu.ExecutarLista` lê o endereço do pacote da ordering table e decodifica suas palavras em
`ExecutarGp0`. Os vértices ainda têm UV quando chegam a `GpuDesenharTriangulo`. A consulta
`ObterTexturaGpu` recebe a página, a CLUT e o indicador 2D/3D, sem o endereço nem as UVs.
O endereço do pacote ajuda a rastrear sua origem. Uma chave de objeto precisa continuar
identificando a mesma origem em quadros diferentes, mesmo quando a lista é remontada.

A ferramenta `ferramentas/sondar_uv.ps1` repete a coleta em uma cópia temporária do porte.
A saída contém `uv.txt`, o log e a captura. O parâmetro opcional `-PacoteHd` aceita uma pasta
com sondas sintéticas próprias, para correlacionar os registros com as áreas que mudaram na captura.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File "C#FF1\ferramentas\sondar_uv.ps1" `
  -Texpage 254 -ClutX 0 -ClutY 501 -Quadro 4000 -Margem 2
```

Para limitar a sonda a regiões UV, invoque a ferramenta no PowerShell com `-PacoteHd`
e `-RecortesUv`. Cada retângulo segue a ordem `u0,v0,u1,v1` com limites inclusivos.
Separe os retângulos por ponto e vírgula. A ferramenta aplica o PNG de teste somente
a triângulos 3D cujos três vértices estão dentro de um mesmo recorte e cuja janela
de textura está desativada. Isso vale apenas para a cópia de diagnóstico.

```powershell
& "C#FF1\ferramentas\sondar_uv.ps1" -Texpage 254 -ClutX 0 -ClutY 501 -Quadro 4000 -Margem 2 `
  -PacoteHd $pastaSonda -RecortesUv "32,72,63,103;96,80,127,111;152,72,183,103;224,72,255,103" `
  -ReferenciaPng $capturaSemSonda -RegiaoProtegida "600,140,632,165"
```

`-ReferenciaPng` é a captura interna sem pacote, no mesmo quadro. A região protegida usa
coordenadas de imagem, com limites inclusivos. O script grava `comparacao.txt` e falha
se a imagem inteira ficar igual ou se algum pixel da região protegida mudar.

### Primeira coleta

O comando de desenho registrado com `Plataforma.Quadros = 3999` precede o incremento do VBlank
e corresponde à captura solicitada no quadro 4000. Foram registrados 12 triângulos da página
254, com CLUT (0, 501) e janela de textura desativada. Confrontamos suas posições XY com o
painel da sonda única em 2×.

| Região afetada | Recortes na página canônica | Diferença na captura |
|---|---|---|
| Carro | U 32–63 / V 72–103, U 96–127 / V 80–111, U 152–183 / V 72–103, U 224–255 / V 72–103 | 2.125 pixels em X 224–379 e Y 166–214 |
| Objeto à direita | U 96–127 / V 112–143 | 72 pixels em X 610–625 e Y 149–153 |

Os recortes dos dois grupos não se sobrepõem na coleta. A faixa do carro em V 80–111 é vizinha
à faixa do outro objeto que começa em V 112. Ao testar a substituição, limitar a amostragem
do PNG aos seus próprios limites evita que a filtragem atravesse essa borda.

Entre os registros 3993 e 4007 foram observados os mesmos grupos de UV nos dois framebuffers.
O pacote do objeto à direita, por exemplo, foi `800F0ED4` no registro 3993 e `8010765C` no 3999.
O endereço serve para diagnóstico. Para esse par, a hipótese de implementação é associar
PNGs externos aos recortes comprovados do carro.

A captura da cópia instrumentada com a sonda de página inteira teve o mesmo SHA-256 da
sonda única anterior, `F10F0DBA95392BF502E25D7A242B5DCE5AF32CD1DDF4F6CA3F6DEC871EA1858E`.
A ferramenta repetiu a coleta com `-Margem 2` e a mesma sonda, produzindo a mesma captura e
36 registros, 12 em cada um dos quadros internos 3997, 3999 e 4001.
Estas observações cobrem a cena e os quadros rastreados. A identidade de outros objetos,
assim como a necessidade de distinguir dois usos do mesmo recorte, continua a ser testada.

### Sonda limitada ao carro

No quadro 4000, a sonda restrita aos quatro recortes UV do carro alterou **2.125 pixels**.
Todos ficaram na caixa X 224–379 e Y 166–214. Esses pixels têm as mesmas cores que na
sonda de página inteira. A região protegida do objeto à direita (X 600–632 e Y 140–165)
teve **zero pixels alterados** em relação à captura sem pacote. A sonda de página inteira
mudava 72 pixels naquela região. Ver [comparação lado a lado](capturas/t15-4-comparacao-carro-isolado.png).

O seletor de produção foi depois exercitado com quatro PNGs sintéticos originais de 64×64 no
quadro 4000. A diferença acima da imagem sem pacote foi de 2.124 pixels na GPU e 2.122 na CPU.
Todas as mudanças ficaram na caixa do carro. Entre as duas capturas com pacote houve 0,17% de
pixels diferentes, com média de 0,01/255 por canal. A estimativa para os quatro PNGs RGBA
é de 64 KiB de textura na placa em LOD 0.

### Pacote procedural de demonstração

O gerador cria oito PNGs próprios para cinco categorias. Use uma pasta nova fora da coleção.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File "C#FF1\ferramentas\gerar_piloto_hd.ps1" `
  -Saida "C:\Temp\FF1-piloto-HD"
```

Para localizar os candidatos, foram registradas 2.280 primitivas com
`sondar_uv.ps1 -TodasPaginas -Quadro 4000 -Margem 0`. A ferramenta
`procurar_uv_na_captura.ps1` encontra as primitivas que cobrem um ponto da captura em ordem
inversa de desenho. Ela lista candidatas geométricas, inclusive as que podem estar cobertas
por uma camada posterior ou ter um texel transparente naquele ponto.

| Material | Ponto de referência 2× | Texpage | CLUT | Região UV |
|---|---|---:|---|---|
| Terreno | (300, 449) | 140 | (0, 497) | 160,160–191,191 |
| Parede | (110, 178) | 254 | (0, 500) | 64,0–95,31 |
| Carro | (255, 178) | 254 | (0, 501) | quatro recortes da coleta inicial |
| Personagem | (320, 255) | 120 | (192, 294) | 96,32–111,47 |
| Efeito semitransparente sob o personagem | (326, 371) | 75 | (64, 257) | 192,128–223,159 |

Passe `--texturas-hd "C:\Temp\FF1-piloto-HD" --geometria-precisa` para uma execução do porte.
O catálogo usa a mesma máscara de transparência e bit 15 da VRAM em CPU e GPU. A amostragem
HD em LOD 0 é limitada a cada PNG, e a redução final pode usar os mipmaps da imagem composta.
O pacote usa `modo: "detalhe"` com alfa zero nos quatro lados dos PNGs, em vez da substituição
opaca que produziu emendas visíveis no teste inicial. As oito texturas têm 4× a resolução dos
recortes e somam 464 KiB de RGBA na placa em LOD 0. O pacote é opcional e o manifesto registra
a origem procedural, autoria e licença.

`testar_piloto_hd.ps1` captura os pares GPU, CPU e widescreen. Com `-Estado`, também compara
os hashes de RAM e o estado salvo. `validar_fase15.ps1` reúne o build, a suíte e os três
roteiros longos com FIEL explícito em pastas de saída independentes.

### Verificação do pacote

No quadro 4000 a GPU e a CPU carregaram as oito texturas. Os cinco materiais têm pixels alterados
na área esperada. A região protegida do outro objeto permaneceu idêntica. A inspeção em 4:3,
16:9 e no quadro de pausa confirmou a transição suave nas bordas dos recortes. Todos os PNGs
têm alfa zero ao longo do perímetro. O pacote procedural cobre os materiais amostrados, com
fallback canônico para o restante.

| Par | Pixels diferentes | Média por canal | Diferença máxima | Acima de 24 |
|---|---:|---:|---:|---:|
| 4:3 GPU, quadro 4000 | 5,43% | 0,47/255 | 40/255 | 0,05% |
| 16:9 GPU, quadro 4000 | 4,33% | 0,37/255 | 40/255 | 0,04% |
| GPU × CPU com pacote | 0,17% | 0,01/255 | 192/255 | 0,01% |
| Pausa GPU, quadro 4400 | 7,22% | 0,58/255 | 40/255 | 0,02% |

Pares de referência: [4:3](capturas/t15-4-piloto-4por3.png) e [16:9](capturas/t15-4-piloto-16por9.png).
Um PNG corrompido declarado no manifesto foi recusado com `Textura HD inválida` e a captura teve
o SHA-256 da imagem sem pacote. Os 4.050 hashes de RAM e o estado salvo completo, incluindo a
VRAM canônica, coincidiram na GPU com e sem o pacote.

Na RTX 3080, com saída de 1920×1080 e escala interna 2×, a medição ponta a ponta de 4.050 quadros
ficou em 55,8 quadros/s sem pacote e 53,7 com pacote. As execuções ocorreram durante outras
verificações, então esses valores caracterizam a execução e não isolam um custo de GPU.
O pacote permanece experimental e opcional.

O modo 16:9 com escala interna 8× também carregou as oito texturas e encerrou no quadro 4001.
O log registrou 3.998 gerações de mipmaps da imagem composta na redução para 1080p. A captura
confirmou que a redução usa o quadro final. Os PNGs de recorte permanecem independentes, então
os mipmaps dessa saída não amostram um recorte vizinho do atlas.

O build Release ficou limpo, a suíte aprovou 8.665 testes e o perfil FIEL coincidiu com o MIPS
em 41.400 quadros de `fase1`, 29.000 de `reset` e 20.000 de `demo`, todos sem quadros forçados.

O build Release terminou com zero avisos e zero erros. A suíte aprovou os 8.659 testes. O perfil FIEL
coincidiu com o MIPS nos 41.400 quadros de `fase1`, 29.000 de `reset` e 20.000 de `demo`, com zero
quadros forçados. A primeira tentativa de build em paralelo com as capturas e os testes encontrou DLLs
em uso (MSB3021/MSB3027). Concluídas as execuções, o build serial passou.
