# Viabilidade de sombras e iluminação

## Sombra de contato da primeira fase

1. `FUN_80014a34` chama `FUN_80016c18` para carregar os recursos comuns.
   Em `0x800170C4–0x800170CC`, o MIPS passa o slot `0x35C` e base de material
   zero a `FUN_8005ff2c` para `SHADOW.MOD`. O carregador registra o ponteiro
   em `0x80081720 + 4 × 0x35C = 0x80082490`. O carregador divide as coordenadas
   dos registros de oito bytes por dois com deslocamento aritmético. As faces
   de doze bytes têm o material remapeado pela tabela do jogo.
   [Carregamento da fase](../referencia/GAME/80016C18_FUN_80016c18.c)
   · [Carregador de modelos](../referencia/GAME/8005FF2C_FUN_8005ff2c.c)
2. `FUN_800593fc` configura uma matriz para a sombra depois do desenho do corpo.
   Usa X/Z da entidade relativos à câmera, Y igual a `-DAT_8008d4a8` nesse
   caminho e rotação derivada da entidade. A primeira passagem também ajusta
   a escala a partir de campos de altura. O MIPS usa `FUN_80010f94` em
   `0x80059BA4` e lê `0x80082490` em `0x80059BB0` e `0x8005A200`,
   antes das chamadas a `FUN_80010b18` em `0x80059BB8` e `0x8005A208`.
   `FUN_80058e24` e `FUN_8005a8f4` têm o mesmo recurso por
   `FUN_80067b8c`, que encaminha a `FUN_80010b18`.
   [Montagem da primeira fase](../referencia/GAME/800593FC_FUN_800593fc.c)
   · [Escala da matriz](../referencia/GAME/80010F94_FUN_80010f94.c)
   · [Encaminhamento](../referencia/GAME/80067B8C_FUN_80067b8c.c)
3. `FUN_80010b18` lê a matriz de `DAT_8008d494`, projeta vértices com
   RTPT e monta os quadriláteros texturizados em `DAT_8008d4b0`. O comando
   e a cor de base vêm de `0x8008D4BC`. A referência do material da face
   seleciona três palavras a partir de `0x800A8768`, que fornecem UV,
   CLUT, página e flag de mistura. A profundidade projetada determina a
   posição na tabela de ordenação. `FUN_80058634` chama
   `DrawOTagEnv(DAT_8008d4b8, …)`, que envia os pacotes da tabela ao GP0.
   Ao chegar ao GP0, o número do slot do modelo já foi descartado.
   [Construção](../referencia/GAME/80010B18_FUN_80010b18.c)
   · [Envio](../referencia/GAME/80058634_FUN_80058634.c)

## Cores, normais e efeitos luminosos

No caminho do jogador, `FUN_800593fc` configura a cor antes de chamar `FUN_8001060c`.
Campos RGB por entidade modificam `0x8008D4BC`. As flags da entidade escolhem
modulação e semitransparência e podem modificar o modo em `0x8008D4C0`.
`FUN_8001060c` aplica a pose aos blocos de geometria, usa MVMVA de rotação
em `0x80010798` e RTPT em `0x80010A18`, e grava um RGB de base por
quadrilátero texturizado. A trilha observada leva cor e SXY/UV ao GPU.
Os registros de controle usados nesse caminho são os de rotação e translação.
O nome `MatrixNormal` em `0x800725AC` se refere a uma operação sobre os
eixos de uma matriz. Esse código não comprova normais de superfície no
modelo renderizado. O rótulo anterior de iluminação por vértice na auditoria
era uma leitura visual. [Montagem do corpo](../referencia/GAME/8001060C_FUN_8001060c.c)
· [MatrixNormal](../referencia/GAME/800725AC_MatrixNormal.c)

`FUN_80040aa0` carrega `LIGHT1.MOD`, `LIGHT2.MOD` e `LIGHT3.MOD` nos
slots `0x346–0x348`. `FUN_800452ac` desenha o carro e, segundo fases do
contador `0x80093DD0 & 0x1F`, escolhe um desses modelos e o projeta em
deslocamentos definidos. As chamadas MIPS `0x800453B8`, `0x80045414`
e `0x80045470` usam viés de ordenação `-256`. Esse é um efeito com modelos e
materiais. O nome do recurso não fundamenta uma fonte de luz que ilumine
outros objetos. Esse caminho foi verificado por C e desmonte, fora do recorte
instrumentado da primeira fase. [Recursos](../referencia/GAME/80040AA0_FUN_80040aa0.c)
· [Efeito do carro](../referencia/GAME/800452AC_FUN_800452ac.c)

## Proposta e limites

Um próximo piloto pode suavizar somente a borda da sombra de contato original,
mantendo seu material, posição, ordem e modo de mistura. A associação precisa
começar no slot confirmado `0x35C` e acompanhar o pacote até a apresentação,
para que um quadrilátero que reutilize a mesma página ou CLUT fique isolado.
O recorte de teste cobre a rua inicial com o jogador e inimigos no mesmo piso.
A proposta depende da decisão de expansão da T15.10.

Os dados coletados sustentam o desenho da sombra de contato no plano usado
pela rotina original. Faltam provas de emissores com direção e intensidade,
normais de superfície e receptores para sombras de pose, relevo ou iluminação
dinâmica geral. Esses efeitos permanecem no portão de investigação.

## Reprodução

```powershell
python -I 'C#FF1/ferramentas/desmontar.py' 80016C18
python -I 'C#FF1/ferramentas/desmontar.py' 800593FC
python -I 'C#FF1/ferramentas/desmontar.py' 8001060C
python -I 'C#FF1/ferramentas/desmontar.py' 800452AC
powershell -NoProfile -ExecutionPolicy Bypass -File 'C#FF1/ferramentas/rastrear_sombras_fase15.ps1'
```

A sonda coloca os observadores em uma cópia temporária, emite amostras da faixa
3998–4001 e segue os endereços registrados até o consumo pelo GP0. Ela compara
o modo nativo com MIPS puro para o jogo, usando a mesma camada PsyQ em ambos.

## Amostras da execução

Em 3999 e 4001, o slot da sombra apontou para `0x800C5C3C`, e o jogador
escolheu `0x800D7908` com pose em `0x800BA210`. Cada chamada da sombra
emitiu um quadrilátero com nove palavras GP0. Foram oito quadriláteros de
sombra e 360 quadriláteros do jogador consumidos pelo GP0 nos dois quadros,
com matrizes, ordem e endereços iguais nas duas execuções.

Por exemplo, a sombra emitida em 3999 no endereço `0x000F8FE4` foi
consumida em 4001. O comando foi `0x2F000000` (quadrilátero texturizado
sem modulação, com semitransparência), a página foi `0x4B` (4 bpp,
mistura subtrativa) e a CLUT foi `(64, 257)`. Os oito pacotes da sombra
usaram essa página e CLUT. O corpo usou o comando modulado `0x2C505050`
na amostra. O caminho da sombra e o caminho de modulação de cor ficaram
visíveis separadamente.

A sonda compara o SHA-256 de todas as palavras de cada pacote recebido.
As 388 linhas do rastro coincidiram (`74316BD5E5D73A2C1E4CF763AC79B898806291B0D5CA01A45ABC74D28B860108`).
Os 4.004 hashes de RAM também coincidiram. O build Release do repositório
terminou com zero avisos e erros. Os observadores e as amostras ficaram
nas pastas temporárias da sonda.
