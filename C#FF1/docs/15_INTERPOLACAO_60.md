# Interpolação de 60 FPS na primeira fase

A auditoria registrou faixas pretas que saíam dos inimigos e do cenário no quadro 4000,
em 8× e 16:9. As faixas extensas já somem nesse quadro com a proteção de SXY da T15.6.
Com a proteção ligada e o algoritmo antigo de 60 FPS ainda em uso, a sonda contou 1.071
triângulos que poderiam ter apenas um ou dois vértices deslocados. O título também passou
pelo redesenho mesmo sem qualquer par 3D. [Captura da auditoria](capturas/t15-1-jogo-moderno-8x-widescreen-60fps-fonte.png)
· [Estabilidade geométrica](15_ESTABILIDADE_GEOMETRICA.md)

## Pareamento e fallback

Cada vértice participante precisa ter uma projeção válida, sem conflito de SXY, para fornecer
a identidade de entrada do RTPT. A assinatura da primitiva combina as três entradas
ordenadas, UVs, flags de textura, página GP0, CLUT, janela de textura e substituição HD
resolvida. Ela deve aparecer uma única vez em cada quadro. Primitivas sem par, repetidas,
semitransparentes, invertidas ou que degeneram no meio mantêm o desenho do quadro novo.
Uma assinatura identifica candidatos à interpolação e a evidência disponível continua
insuficiente para identificar globalmente uma instância de objeto.

O corte usa a média dos três deslocamentos dos pares únicos, incluindo pares distantes.
São mantidos os limiares de apresentação anteriores, 48 pixels para corte médio e 120
pixels para salto individual. Sem pares, em corte ou quando nenhum triângulo pode se
mover, segue a apresentação normal. Quando há intermediário, o quadro original vem no
VBlank seguinte. Cores, UVs, transparência e a ordem dos comandos são as do quadro novo.

A cadeia de chamadas que os save states já usam identifica o VSync do quadro jogável.
`main` entra no laço `FUN_80014a34`, que chama `FUN_80058634`. Esta última espera
`VSync(2)`, seleciona a área de exibição e envia a tabela de ordenação. A interpolação
exige que ambos os quadros sejam apresentados nessa cadeia. O código de jogo permanece
o mesmo e o modo experimental continua optativo.
[main](../referencia/GAME/80015C6C_main.c) ·
[laço da fase](../referencia/GAME/80014A34_FUN_80014a34.c) ·
[VSync e envio dos comandos](../referencia/GAME/80058634_FUN_80058634.c)

## Reprodução

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File 'C#FF1/ferramentas/medir_interpolacao_fase15.ps1' -Widescreen
powershell -NoProfile -ExecutionPolicy Bypass -File 'C#FF1/ferramentas/medir_interpolacao_fase15.ps1' -Widescreen -SemInterpolacao
powershell -NoProfile -ExecutionPolicy Bypass -File 'C#FF1/ferramentas/medir_interpolacao_fase15.ps1' -Escala 4
```

A sonda instrumenta uma cópia temporária, grava capturas consecutivas, identifica quando
a fonte é intermediária e guarda os hashes de RAM e o estado salvo com a VRAM canônica.
Antes da correção, `SONDA_PAR` lista quadro, triângulos 3D, vértices casados, triângulos
parciais e completos e corte. Depois, lista quadro, triângulos 3D, assinaturas únicas no
quadro novo, pares únicos e corte. `SONDA_MOV` informa quantos triângulos se moveram.

## Resultados

| Cena | Triângulos 3D antes | Triângulos antigos com 1–2 pares | Triângulos antigos com 3 pares | Movidos depois |
| --- | ---: | ---: | ---: | ---: |
| Título, 300 | 0 | 0 | 0 | 0 |
| Menu principal, 1880 | 118 | 0 | 118 | 0 |
| Seleção, 2400 | 2.503 | 1.101 | 1.357 | 0 |
| Primeira fase, 4000 | 2.513 | 1.071 | 1.000 | 784 |
| Pausa, 4400 | 2.629 | 1.106 | 1.337 | 0 |

Medição em 16:9 a 8×. No quadro 4000, 1.046 triângulos tinham assinatura única no quadro
novo, e 784 tinham um par único no quadro anterior e passaram nas verificações de movimento.
Em 4:3 a 4×, 760 de 2.274 triângulos se moveram. Entre 4.403 VBlanks, o número de
intermediários caiu de 2.145 para 196 em 16:9. Há 171.986 pares avaliados, 168.215 triângulos
movidos e dois quadros jogáveis rejeitados por ausência de par ou corte nessa execução.

As duas imagens originais adjacentes ao intermediário do quadro 4000 permaneceram
idênticas às originais com o pareamento anterior, tanto em 4:3 como em 16:9. No controle
16:9 com a opção desligada, elas correspondem aos quadros 4000 e 4002, respectivamente.
Título, menu, seleção e pausa também ficaram iguais a esse controle.
Os 4.403 hashes de RAM e o estado salvo, incluindo a VRAM canônica, coincidiram nas
comparações. O intermediário preserva o HUD e fica livre dos triângulos grandes do
caso observado na auditoria. Há uma pequena diferença de contorno abaixo do carro.

| Fonte do quadro 4000 | Pixels diferentes | Média por canal | Máxima | Acima de 24/255 | Antes, depois e diferença |
| --- | ---: | ---: | ---: | ---: | --- |
| 4:3, 4×, 1280×1024 | 11,56% | 2,35/255 | 248/255 | 3,69% | [Comparação](capturas/t15-7-4por3-q4000.png) |
| 16:9, 8×, 2560×2048 | 12,63% | 2,31/255 | 248/255 | 3,66% | [Comparação](capturas/t15-7-16por9-q4000.png) |

Sequência em 16:9: [original 3999](capturas/t15-7-16por9-fonte-q3999-original.png),
[intermediário 4000 no painel central](capturas/t15-7-16por9-q4000.png),
[original seguinte 4001](capturas/t15-7-16por9-fonte-q4001-original.png).

## Custo

RTX 3080, janela 1920×1080, escala 8×, widescreen e FXAA. Medição ponta a ponta do
executável Release sem sonda, em três execuções sequenciais de 4.403 VBlanks
com `--velocidade-maxima --sem-limite-fps --relogio-por-quadro`. A medição
inclui carregamento e apresentação, com os dois limitadores desativados.

| Configuração | Tempo | VBlanks/s |
| --- | ---: | ---: |
| Interpolação desligada | 16,43 s | 268,02 |
| Interpolação anterior à T15.7 | 18,78 s | 234,43 |
| Interpolação com pareamento de triângulos | 16,46 s | 267,46 |

A sonda com temporização normal, capturas e exportação de estado percorreu o mesmo
roteiro a 52,43 VBlanks/s em 4:3. A opção de 60 FPS continua desligada no perfil moderno.

Passaram os sete testes dirigidos de interpolação e os 8.677 testes da suíte.
O build Release terminou com zero avisos e erros. Os três roteiros longos compararam
90.400 quadros FIEL com o MIPS, todos iguais e sem quadros forçados.
