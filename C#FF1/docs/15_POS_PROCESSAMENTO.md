# Pós-processamento e anti-aliasing — T15.5

O teste sintético desenha dois retângulos cinza de valores 64 e 160 dentro da área apresentada
e um retângulo magenta na página vizinha da VRAM. A cena usa primitivas opacas GP0 e área de
desenho explícita. Um primeiro controle com preenchimentos de VRAM deixou a amostra sem alfa
para alguns filtros e foi descartado.

Para reproduzir a cena de controle na janela de 1920×1080:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File "C#FF1\ferramentas\medir_filtros_fase15.ps1" -Sintetico
```

| Filtro anterior | Faixa no degrau cinza | RGB na última coluna da imagem | Colunas contaminadas |
|---|---:|---|---:|
| Nearest | 64–160 | 160, 160, 160 | 0 |
| Bilinear | 64–160 | 165, 151, 165 | 1 |
| Bicúbico | 63–161 | 163, 155, 163 | 2 |
| FXAA | 64–160 | 165, 151, 165 | 1 |

O rasterizador ampliado contém mais de uma área da VRAM na mesma textura. Os filtros recebiam
o retângulo de apresentação em `DrawTexturePro`, mas os shaders amostravam a textura inteira.
O primeiro e o último texel do retângulo agora limitam a amostragem de saída. No bicúbico,
a reconstrução fica na faixa das quatro cores centrais e conserva as transições locais.
São correções aos filtros existentes. O FXAA continua sendo espacial e a identificação de
HUD e os problemas temporais permanecem no escopo das tarefas seguintes.

No controle corrigido, os quatro filtros mantiveram a faixa 64–160 e a última coluna
em RGB (160, 160, 160), sem pixels magenta. Uma falha de compilação do FXAA simulada
na cópia diagnóstica produziu `Filtro Fxaa indisponível. Usando amostragem bilinear.`.
A saída teve o mesmo SHA-256 do bilinear direto anterior no controle.

## Captura do jogo e desempenho

No quadro 4000 de `auditoria_grafica.txt`, a comparação antes/depois foi feita na janela
de 1920×1080, escala interna 4×, na RTX 3080. A região amostrada do HUD foi
X 290–790, Y 55–155. O FXAA e o bilinear preservaram essa região pixel a pixel.
O bicúbico mudou 12.674 pixels na mesma região ao limitar os extremos da reconstrução.
No controle de dois tons, a faixa central de transição permaneceu em 64–160.

| Filtro | Pixels alterados na janela | Média por canal | Máxima | Tempo corrigido até 4001 | Quadros/s |
|---|---:|---:|---:|---:|---:|
| Bilinear | 4.909 | 0,00657/255 | 13/255 | 73,479 s | 54,5 |
| Bicúbico | 304.587 | 0,15786/255 | 32/255 | 71,958 s | 55,6 |
| FXAA | 5.605 | 0,00998/255 | 77/255 | 71,821 s | 55,7 |

O [par FXAA](capturas/t15-5-fxaa-antes-depois.png) mostra a cena com transparência e bordas
em perspectiva. Em 4K, medido em uma janela real de 3840×2160 na mesma cena, o FXAA
ficou em 74,088 s para 4001 quadros (54,0 quadros/s). Os tempos incluem inicialização e
simulação. O ensaio de nearest em 1080p teve concorrência com o controle e não foi
usado para comparar desempenho.

A [captura de pausa no quadro 4400](capturas/t15-5-fxaa-pausa.png) preservou o contorno
do HUD e o texto PAUSED, além das partículas e sombras da cena depois do movimento.
A execução até 4401 teve 35,2 quadros/s ponta a ponta em uma única rodada.

A regra 6 passou com build Release de zero erros e avisos e 8.672 testes aprovados.
Os três roteiros FIEL coincidiram com a referência MIPS nos 90.400 quadros.
